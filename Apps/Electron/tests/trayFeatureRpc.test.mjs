import assert from 'node:assert/strict'
import { readFileSync } from 'node:fs'
import test from 'node:test'

const traySource = readFileSync(new URL('../src/main/tray.ts', import.meta.url), 'utf8')

test('tray battery badge uses the registered sensors RPC', () => {
  assert.match(traySource, /'sensors\.getSnapshot'/)
  assert.doesNotMatch(traySource, /invokeHost\?\('sensors\.get'/)
})

test('tray power mode uses the Host feature.* RPC surface', () => {
  // The Host registers feature.getSupported / feature.getState / feature.getStates
  // / feature.setState; the tray once called a parallel features.* surface that
  // no handler ever registered, so the Power Mode section was always empty.
  for (const method of ['feature.getSupported', 'feature.getState', 'feature.getStates', 'feature.setState']) {
    assert.match(traySource, new RegExp(`'${method.replaceAll('.', '\\.')}'`), `tray must call ${method}`)
  }
  assert.doesNotMatch(traySource, /invokeHost\?\.\('features\./)
})
