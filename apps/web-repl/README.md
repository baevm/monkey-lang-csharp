# web-repl

The REPL compiles and runs Monkey code using the C# WebAssembly build.

With the .NET 11 SDK and `wasm-tools` workload installed, run these commands from `apps/web-repl`.

```sh
npm run wasm:build
npm run dev
```

Run `npm run wasm:build` again after changing the C# compiler or VM. Vite includes the generated `public/monkey-dotnet` files when you run `npm run build`.

## Deploy to Vercel

GitHub Actions builds the C# WebAssembly runtime and the Vite app and uploads the prebuilt site to Vercel on pushes to `main`.

1. Run `vercel link` from the repository root and create or select a Vercel project for this repository. Leave the Vercel project's **Root Directory** setting blank so the build can access `src` and `apps/web-repl`.
2. Add `VERCEL_ORG_ID` and `VERCEL_PROJECT_ID` as GitHub Actions repository secrets using `orgId` and `projectId` from `.vercel/project.json`. Set `VERCEL_TOKEN` to a Vercel token that can deploy the project. [Vercel's GitHub Actions setup guide](https://vercel.com/kb/guide/how-can-i-use-github-actions-with-vercel)
3. Push to `main` and check the **Vercel Production Deployment** workflow in GitHub Actions.
