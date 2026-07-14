# Team AI — line workflow

> Skills + lệnh chạy trong **`~/workspace/line`**. Spec SSOT: `docs/features/yaml/`. Không pnpm.

| # | Skill | Output |
|---|-------|--------|
| 1 | `/line-spec` | `{function}.bundle.yaml` → `ir/spec.yaml` (`clients.line`) |
| 2 | `/grill-line-spec` | audit keys ↔ portal entities + fast OpenAPI |
| 3 | `./codegen/runners/generate write` | Generated VM/Service |
| 4 | `/line-prototype` | mock check-in green |
| 5 | `/grill-line-prototype` | AutomationId + VM audit |
| 6 | `/line-wire` | real fast envelope |
| 7 | `/grill-line-api` | contract-sync + smoke-wire |
| 8 | `/line-unit` | xUnit (`dotnet test`) |
| 9 | `/grill-line-unit` | coverage gaps |

Contract keys: portal `ir/spec.yaml` · portal `pnpm contract:gen` (FE only).

Commands: [LINE-ARTIFACT-COMMANDS](./LINE-ARTIFACT-COMMANDS.md)
