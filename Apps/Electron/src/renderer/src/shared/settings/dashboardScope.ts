export const DASHBOARD_REFRESH_INTERVAL_PASCAL = 'SensorsRefreshIntervalSeconds'
export const DASHBOARD_REFRESH_INTERVAL_CAMEL = 'sensorsRefreshIntervalSeconds'

function readValidInterval(raw: unknown, maxSeconds: number): number | null {
  if (typeof raw !== 'number' || !Number.isFinite(raw)) return null
  if (raw < 1 || raw > maxSeconds) return null
  return raw
}

/**
 * Reads the persisted sensor refresh interval from the dashboard settings scope.
 * Windows Host serializes PascalCase (`SensorsRefreshIntervalSeconds`) while the
 * portable Linux Host stores camelCase (`sensorsRefreshIntervalSeconds`).
 */
export function readDashboardRefreshInterval(
  scopes: Record<string, unknown>,
  maxSeconds = 60
): number {
  const dashboard =
    typeof scopes.dashboard === 'object' && scopes.dashboard !== null
      ? (scopes.dashboard as Record<string, unknown>)
      : null
  if (dashboard == null) return 1

  const pascal = readValidInterval(dashboard[DASHBOARD_REFRESH_INTERVAL_PASCAL], maxSeconds)
  if (pascal != null) return pascal

  const camel = readValidInterval(dashboard[DASHBOARD_REFRESH_INTERVAL_CAMEL], maxSeconds)
  return camel ?? 1
}

/**
 * Updates the dashboard scope refresh interval while preserving the existing
 * key casing so neither Windows nor Linux writes conflicting duplicate keys.
 */
export function withDashboardRefreshInterval(
  dashboardScope: Record<string, unknown>,
  seconds: number
): Record<string, unknown> {
  const useCamelCase =
    Object.prototype.hasOwnProperty.call(dashboardScope, DASHBOARD_REFRESH_INTERVAL_CAMEL) &&
    !Object.prototype.hasOwnProperty.call(dashboardScope, DASHBOARD_REFRESH_INTERVAL_PASCAL)
  const key = useCamelCase
    ? DASHBOARD_REFRESH_INTERVAL_CAMEL
    : DASHBOARD_REFRESH_INTERVAL_PASCAL
  return { ...dashboardScope, [key]: seconds }
}
