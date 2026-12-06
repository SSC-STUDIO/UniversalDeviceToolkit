import { useCallback, useEffect, useMemo, useRef, useState } from 'react'
import {
  Apps24Regular,
  Broom24Regular,
  PaintBrush24Regular,
  Desktop24Regular
} from '../../shared/ui/icons/fluent'
import { useTranslation } from 'react-i18next'
import type { TFunction } from 'i18next'
import { isHostUnavailableError, sanitizeBridgeError } from '../../shared/bridge/bridge'
import { featuresApi, type FeatureKey } from '../dashboard/api/features'
import { useLoadingStore } from '../../shared/state/loadingStore'
import { useSettingsStore } from '../../shared/settings/settingsStore'
import { useHostCapabilitiesStore } from '../../shared/state/hostCapabilitiesStore'
import { supportsUpdateChecks } from '../../shared/platform/rpc-support'
import CachedView from '../../shared/ui/CachedView'
import AppearanceSection from './components/AppearanceSection'
import ApplicationSection from './components/ApplicationSection'
import { PowerSection } from './components/PowerSection'
import { DisplaySection } from './components/DisplaySection'
import { SmartKeysSection } from './components/SmartKeysSection'
import { UpdateSection } from './components/UpdateSection'
import { IntegrationsSection } from './components/IntegrationsSection'
import { OsdSection } from './components/OsdSection'
import { SettingsLoadError } from './components/SettingsLoadError'
import { SettingsSectionSkeleton, type SettingsSectionKey } from './components/SettingsSkeleton'
import './components/settings.css'

type SettingsGroupKey = 'appearance' | 'application' | 'device' | 'maintenance'

interface SettingsGroupDefinition {
  key: SettingsGroupKey
  labelKey: string
  icon: React.JSX.Element
  skeleton: SettingsSectionKey
}

const LENOVO_FEATURE_KEYS: readonly FeatureKey[] = [
  'alwaysOnUsb', 'battery', 'batteryNightCharge', 'dpiScale', 'flipToStart', 'fnLock', 'hdr',
  'hybridMode', 'igpuMode', 'instantBoot', 'itsMode', 'microphone', 'oneLevelWhiteKeyboard',
  'overDrive', 'panelLogo', 'portsBacklight', 'powerMode', 'refreshRate', 'resolution',
  'touchpadLock', 'whiteKeyboard', 'winKey'
]

const GROUPS: readonly SettingsGroupDefinition[] = [
  { key: 'appearance', labelKey: 'settings.nav.appearance', icon: <PaintBrush24Regular />, skeleton: 'appearance' },
  { key: 'application', labelKey: 'settings.nav.application', icon: <Apps24Regular />, skeleton: 'application' },
  { key: 'device', labelKey: 'settings.nav.device', icon: <Desktop24Regular />, skeleton: 'display' },
  { key: 'maintenance', labelKey: 'settings.nav.maintenance', icon: <Broom24Regular />, skeleton: 'update' }
]

function renderGroup(
  group: SettingsGroupKey,
  supportsLenovoHardware: boolean,
  supportsUpdates: boolean,
  t: TFunction
): React.JSX.Element {
  switch (group) {
    case 'appearance':
      return <AppearanceSection />
    case 'application':
      return <><ApplicationSection /><OsdSection /></>
    case 'device':
      if (!supportsLenovoHardware) {
        return <div className="udt-settings-group-empty">{t('settings.notSupportedOnPlatform')}</div>
      }
      // The portable Linux/macOS Host has no Windows power plans, smart-key
      // listener or EC settings; the device group keeps the shared display,
      // notification and navigation preferences only.
      return (window.bridge?.platform ?? 'win32') === 'win32'
        ? <><DisplaySection /><PowerSection /><SmartKeysSection /></>
        : <DisplaySection />
    case 'maintenance':
      // The portable Linux/macOS Host has no update channel or release assets,
      // so the Windows update settings would only surface dead controls.
      return <>{supportsUpdates && <UpdateSection />}<IntegrationsSection /></>
  }
}

export default function SettingsPage(): React.JSX.Element {
  const { t } = useTranslation()
  const [active, setActive] = useState<SettingsGroupKey>('appearance')
  const [supportsLenovoHardware, setSupportsLenovoHardware] = useState(true)
  const [pageLoading, setPageLoading] = useState(true)
  const [loadError, setLoadError] = useState<string | null>(null)
  const [scopesReady, setScopesReady] = useState(false)
  const [reloadToken, setReloadToken] = useState(0)
  const hostCapabilities = useHostCapabilitiesStore((state) => state.capabilities)
  const supportsUpdates = supportsUpdateChecks(
    window.bridge?.platform,
    hostCapabilities?.capabilities
  )
  const contentRef = useRef<HTMLElement | null>(null)

  useEffect(() => {
    contentRef.current?.scrollTo({ top: 0 })
  }, [active])

  const retry = useCallback(() => {
    setLoadError(null)
    setScopesReady(false)
    setPageLoading(true)
    setReloadToken((value) => value + 1)
  }, [])

  useEffect(() => {
    let cancelled = false
    const loadingId = useLoadingStore.getState().start(
      t('loading.settings', { defaultValue: 'Loading settings…' }),
      { canCancel: false, silent: true }
    )

    const loadPage = async (): Promise<void> => {
      const featuresPromise = featuresApi.list().catch((reason: unknown) => {
        console.warn('Failed to query device capabilities', sanitizeBridgeError(reason))
        return null
      })
      await useSettingsStore.getState().load()
      if (cancelled) return

      let nextSupportsLenovoHardware = true
      const infos = await featuresPromise
      if (cancelled) return
      if (infos !== null) {
        nextSupportsLenovoHardware = infos.some(
          (info) => info.supported && LENOVO_FEATURE_KEYS.includes(info.key)
        )
      }

      setSupportsLenovoHardware(nextSupportsLenovoHardware)
      setScopesReady(true)
      setLoadError(null)
      setPageLoading(false)
    }

    loadPage()
      .catch((reason: unknown) => {
        if (cancelled) return
        const raw = sanitizeBridgeError(reason)
        setScopesReady(false)
        setLoadError(
          isHostUnavailableError(raw)
            ? t('home.hostUnavailable', {
                defaultValue:
                  'The backend host is not running. Wait a moment and retry, or restart the app.'
              })
            : raw || t('settings.loadFailed', { defaultValue: 'Failed to load settings' })
        )
        setPageLoading(false)
      })
      .finally(() => {
        useLoadingStore.getState().finish(loadingId)
      })
    return () => {
      cancelled = true
      useLoadingStore.getState().finish(loadingId)
    }
  }, [reloadToken, t])

  const visibleGroups = useMemo(
    () => supportsLenovoHardware ? GROUPS : GROUPS.filter((group) => group.key !== 'device'),
    [supportsLenovoHardware]
  )

  const activeGroup = visibleGroups.find((group) => group.key === active) ?? visibleGroups[0]

  return (
    <div className="udt-settings-page">
      <header className="udt-settings-page__header">
        <h1 className="udt-settings-page__title">{t('settings.title')}</h1>
        <p className="udt-settings-page__description">{t('settings.description')}</p>
      </header>
      <div className="udt-settings-page__surface udt-settings-page__surface--groups">
        <nav className="udt-settings-page__nav" aria-label={t('settings.title')}>
          <ul className="udt-settings-page__nav-list">
            {visibleGroups.map((group) => {
              const isActive = group.key === activeGroup.key
              return (
                <li key={group.key}>
                  <button
                    type="button"
                    className={`udt-settings-nav-item${isActive ? ' udt-settings-nav-item--active' : ''}`}
                    aria-current={isActive ? 'true' : undefined}
                    onClick={() => setActive(group.key)}
                  >
                    <span className="udt-settings-nav-item__accent" />
                    <span className="udt-settings-nav-item__icon">{group.icon}</span>
                    <span className="udt-settings-nav-item__label">{t(group.labelKey)}</span>
                  </button>
                </li>
              )
            })}
          </ul>
        </nav>
        <section
          ref={contentRef}
          className="udt-settings-page__content udt-settings-page__content-anim"
          aria-label={t(activeGroup.labelKey)}
        >
          <header className="udt-settings-page__section-header">
            <h2 className="udt-settings-page__section-title">{t(activeGroup.labelKey)}</h2>
          </header>
          {pageLoading ? (
            <SettingsSectionSkeleton section={activeGroup.skeleton} />
          ) : loadError != null || !scopesReady ? (
            <SettingsLoadError message={loadError} onRetry={retry} />
          ) : (
            visibleGroups.map((group) => (
              <CachedView key={group.key} active={activeGroup.key === group.key}>
                {renderGroup(group.key, supportsLenovoHardware, supportsUpdates, t)}
              </CachedView>
            ))
          )}
        </section>
      </div>
    </div>
  )
}
