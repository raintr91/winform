# Line repo — docs hub

| Doc | Mục đích |
|-----|----------|
| [LINE-ARTIFACT-COMMANDS](./operational/LINE-ARTIFACT-COMMANDS.md) | `./scripts/*` · DocFX · `dotnet test` |
| [LINE-SPEC-WORKFLOW](./operational/LINE-SPEC-WORKFLOW.md) | Author `*.bundle.yaml` + `clients.line` |
| [TEAM-AI-LINE-WORKFLOW](./operational/TEAM-AI-LINE-WORKFLOW.md) | Skill order |
| [LINE-PHASE-DIAGRAM](./operational/LINE-PHASE-DIAGRAM.md) | Phase map |
| [LINE-CLIENT-STRUCTURE](./operational/LINE-CLIENT-STRUCTURE.md) | Layer invariants |
| [LINE-CODEGEN](./operational/LINE-CODEGEN.md) | `line-gen` CLI |

## Docs site (DocFX — thay VitePress)

```bash
./scripts/docs-render
./scripts/docs-dev       # http://localhost:8081
# cần: dotnet tool install -g docfx
```

Cross-repo: portal `REPO-SPLIT-MAP` · contract keys portal `ir/spec.yaml` entities.
