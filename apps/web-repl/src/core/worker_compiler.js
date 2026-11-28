import init, { compile_code } from './wasm_compiler/dotnet.js'

let isInitialized = false

init().then(() => {
  isInitialized = true
  self.postMessage({ type: 'ready' })
})

self.onmessage = event => {
  const { code } = event.data

  if (!isInitialized) {
    self.postMessage({ type: 'error', error: 'WASM not initialized' })
    return
  }

  try {
    const startTime = performance.now()

    const wasmResult = compile_code(code)

    const result = {
      ...wasmResult,
      durationMs: performance.now() - startTime,
    }

    self.postMessage({ type: 'result', result })
  } catch (error) {
    self.postMessage({
      type: 'error',
      error: error instanceof Error ? error.message : String(error),
    })
  }
}
