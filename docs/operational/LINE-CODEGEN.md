# Line codegen (Scriban)

> **.NET-native** — `./codegen/runners/generate` + `tools/LineDocs`. Không pnpm.

## Commands

```bash
cd ~/workspace/line

./scripts/spec-split docs/features/yaml/factory/workforce/workforce.bundle.yaml
./scripts/docs-render
./scripts/docs-dev          # DocFX :8081

./codegen/runners/generate dry --spec docs/features/yaml/factory/workforce/ir/spec.yaml
./codegen/runners/generate write --spec docs/features/yaml/factory/workforce/ir/spec.yaml
dotnet test
```

Hub: [LINE-ARTIFACT-COMMANDS](./LINE-ARTIFACT-COMMANDS.md)
