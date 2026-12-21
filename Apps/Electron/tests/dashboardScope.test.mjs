import assert from 'node:assert/strict'
import test from 'node:test'
import {
  DASHBOARD_REFRESH_INTERVAL_CAMEL,
  DASHBOARD_REFRESH_INTERVAL_PASCAL,
  readDashboardRefreshInterval,
  withDashboardRefreshInterval
} from '../src/renderer/src/shared/settings/dashboardScope.ts'

test('readDashboardRefreshInterval supports Windows PascalCase and Linux camelCase', () => {
  assert.equal(readDashboardRefreshInterval({}), 1)
  assert.equal(readDashboardRefreshInterval({ dashboard: null }), 1)
  assert.equal(
    readDashboardRefreshInterval({ dashboard: { [DASHBOARD_REFRESH_INTERVAL_PASCAL]: 3 } }),
    3
  )
  assert.equal(
    readDashboardRefreshInterval({ dashboard: { [DASHBOARD_REFRESH_INTERVAL_CAMEL]: 5 } }),
    5
  )
  assert.equal(
    readDashboardRefreshInterval({
      dashboard: {
        [DASHBOARD_REFRESH_INTERVAL_PASCAL]: 2,
        [DASHBOARD_REFRESH_INTERVAL_CAMEL]: 5
      }
    }),
    2
  )
})

test('readDashboardRefreshInterval ignores invalid or out-of-range values', () => {
  assert.equal(
    readDashboardRefreshInterval({ dashboard: { [DASHBOARD_REFRESH_INTERVAL_CAMEL]: 0 } }),
    1
  )
  assert.equal(
    readDashboardRefreshInterval({ dashboard: { [DASHBOARD_REFRESH_INTERVAL_CAMEL]: 99 } }),
    1
  )
  assert.equal(
    readDashboardRefreshInterval({ dashboard: { [DASHBOARD_REFRESH_INTERVAL_PASCAL]: Number.NaN } }),
    1
  )
  assert.equal(
    readDashboardRefreshInterval({ dashboard: { [DASHBOARD_REFRESH_INTERVAL_PASCAL]: '2' } }),
    1
  )
})

test('withDashboardRefreshInterval preserves existing casing without duplicate keys', () => {
  const linuxScope = { showSensors: true, [DASHBOARD_REFRESH_INTERVAL_CAMEL]: 1 }
  const updatedLinux = withDashboardRefreshInterval(linuxScope, 3)
  assert.deepEqual(updatedLinux, { showSensors: true, [DASHBOARD_REFRESH_INTERVAL_CAMEL]: 3 })
  assert.equal(Object.hasOwn(updatedLinux, DASHBOARD_REFRESH_INTERVAL_PASCAL), false)

  const windowsScope = { ShowSensors: true, [DASHBOARD_REFRESH_INTERVAL_PASCAL]: 1 }
  const updatedWindows = withDashboardRefreshInterval(windowsScope, 2)
  assert.deepEqual(updatedWindows, { ShowSensors: true, [DASHBOARD_REFRESH_INTERVAL_PASCAL]: 2 })
  assert.equal(Object.hasOwn(updatedWindows, DASHBOARD_REFRESH_INTERVAL_CAMEL), false)

  assert.deepEqual(withDashboardRefreshInterval({}, 5), {
    [DASHBOARD_REFRESH_INTERVAL_PASCAL]: 5
  })
})
