/**
 * Host RPCs that only the Windows Host implements.
 *
 * The portable Linux Host answers Windows-only RPC names with `-32099`
 * ("Not supported on this platform"), and macOS support is paused. The renderer
 * must not poll those methods on other platforms: every rejected call spams the
 * main-process log and can leave a page stuck in a host-error state instead of
 * simply hiding the Windows-only controls.
 */

export type RuntimePlatform = string | undefined

export interface HostCapabilitySubset {
  updates?: boolean
  accentColor?: boolean
}

/** Windows release assets are the only update channel; the portable Host has none. */
export function supportsUpdateChecks(
  platform: RuntimePlatform,
  capabilities?: HostCapabilitySubset | null
): boolean {
  return platform === 'win32' && capabilities?.updates !== false
}

/** Vantage / Legion Zone / Fn Keys conflict polling reads Windows process state. */
export function supportsSoftwareDisablerPolling(platform: RuntimePlatform): boolean {
  return platform === 'win32'
}

/** `dashboardHardware.*` (GPU monitoring, overclock, monitor power) is Windows-only. */
export function supportsDashboardHardware(platform: RuntimePlatform): boolean {
  return platform === 'win32'
}

/** `system.accentColor.*` reads/writes the Windows DWM accent color. */
export function supportsSystemAccentColor(platform: RuntimePlatform): boolean {
  return platform === 'win32'
}
