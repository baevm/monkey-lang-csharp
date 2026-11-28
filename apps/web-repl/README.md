# web-repl

The REPL compiles and runs Monkey code using the C# WebAssembly build.

With the .NET 11 SDK and `wasm-tools` workload installed, run these commands from `apps/web-repl`.

```sh
npm run wasm:build
npm run dev
```

Run `npm run wasm:build` again after changing the C# compiler or VM. Vite includes the generated `public/monkey-dotnet` files when you run `npm run build`.
