let initialization
let compile

async function initDotnet() {
  const loader = new URL(
    import.meta.env.BASE_URL + 'monkey-dotnet/runtime.js',
    self.location.origin,
  )
  const { dotnet } = await import(/* @vite-ignore */ loader.href)
  const { getAssemblyExports, getConfig } = await dotnet.create()
  const exports = await getAssemblyExports(getConfig().mainAssemblyName)
  compile = exports.Program.CompileCodeForWebRepl
}

export default function init() {
  initialization ??= initDotnet()
  return initialization
}

export function compile_code(source) {
  return JSON.parse(compile(source))
}
