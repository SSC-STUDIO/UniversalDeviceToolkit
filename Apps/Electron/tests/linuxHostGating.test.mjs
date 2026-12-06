import assert from 'node:assert/strict'
import { readFileSync } from 'node:fs'
import vm from 'node:vm'
import test from 'node:test'
import ts from 'typescript'

function loadModule(sourceUrl) {
  const module = { exports: {} }
  const source = ts.transpileModule(readFileSync(sourceUrl, 'utf8'), {
    compilerOptions: {
      esModuleInterop: true,
      module: ts.ModuleKind.CommonJS,
      target: ts.ScriptTarget.ES2022
    }
  }).outputText
  vm.runInNewContext(source, { module, exports: module.exports })
  return module.exports
}

const rpcSupport = loadModule(new URL('../src/renderer/src/shared/platform/rpc-support.ts', import.meta.url))

test('Windows update channel is only polled on Windows with a supporting Host', () => {
  assert.equal(rpcSupport.supportsUpdateChecks('win32'), true)
  assert.equal(rpcSupport.supportsUpdateChecks('win32', { updates: true }), true)
  assert.equal(rpcSupport.supportsUpdateChecks('win32', { updates: false }), false)
  assert.equal(rpcSupport.supportsUpdateChecks('linux', { updates: true }), false)
  assert.equal(rpcSupport.supportsUpdateChecks('darwin'), false)
  assert.equal(rpcSupport.supportsUpdateChecks(undefined), false)
})

test('Windows-only host pollers stay off on portable platforms', () => {
  for (const platform of ['linux', 'darwin', 'web', undefined]) {
    assert.equal(rpcSupport.supportsSoftwareDisablerPolling(platform), false, `${platform} disablers`)
    assert.equal(rpcSupport.supportsDashboardHardware(platform), false, `${platform} dashboard hardware`)
    assert.equal(rpcSupport.supportsSystemAccentColor(platform), false, `${platform} system accent`)
  }
  for (const helper of [
    'supportsSoftwareDisablerPolling',
    'supportsDashboardHardware',
    'supportsSystemAccentColor'
  ]) {
    assert.equal(rpcSupport[helper]('win32'), true, `${helper} on Windows`)
  }
})
