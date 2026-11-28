import { execFileSync } from 'node:child_process'
import {
  accessSync,
  cpSync,
  mkdirSync,
  mkdtempSync,
  readFileSync,
  renameSync,
  rmSync,
  writeFileSync,
} from 'node:fs'
import { tmpdir } from 'node:os'
import { join } from 'node:path'
import { fileURLToPath } from 'node:url'

const project = fileURLToPath(
  new URL('../../../src/MonkeyLang.Wasm/MonkeyLang.Wasm.csproj', import.meta.url),
)
const publicDir = fileURLToPath(new URL('../public/', import.meta.url))
const published = mkdtempSync(join(tmpdir(), 'monkey-wasm-'))

try {
  execFileSync(
    'dotnet',
    [
      'publish',
      project,
      '-c',
      'Release',
      '-o',
      published,
      '-p:RunAOTCompilation=true',
      ...process.argv.slice(2),
    ],
    { stdio: 'inherit' },
  )

  const wwwroot = join(published, 'wwwroot')
  const html = readFileSync(join(wwwroot, 'index.html'), 'utf8')
  const importMap = html.match(/<script type="importmap">\s*([\s\S]*?)<\/script>/)
  const defaultLoader = './_framework/dotnet.js'
  const loader = importMap
    ? (JSON.parse(importMap[1]).imports?.[defaultLoader] ?? defaultLoader)
    : defaultLoader
  accessSync(join(wwwroot, loader))

  mkdirSync(publicDir, { recursive: true })
  const staging = mkdtempSync(join(publicDir, '.monkey-dotnet-'))
  try {
    cpSync(join(wwwroot, '_framework'), join(staging, '_framework'), { recursive: true })
    writeFileSync(
      join(staging, 'runtime.js'),
      `export { dotnet } from ${JSON.stringify(loader)};\n`,
    )

    const destination = join(publicDir, 'monkey-dotnet')
    rmSync(destination, { recursive: true, force: true })
    renameSync(staging, destination)
  } finally {
    rmSync(staging, { recursive: true, force: true })
  }
} finally {
  rmSync(published, { recursive: true, force: true })
}
