# Line spec workflow

> Đối xứng portal `/spec` — nhưng SSOT nằm **trong repo line**. **Không pnpm.**

## 1. Author bundle

Template: `docs/templates/line-client.bundle.yaml` — **`portal-feature-bundle/v1`**.

```text
docs/features/yaml/{domain}/{function}/
  {function}.bundle.yaml
  ir/spec.yaml · legacy.yaml · design.yaml
  generated/
docs/features/md/…            # ./scripts/docs-render
```

`contractRef.portalIrSpec` — audit keys vs portal entities.

## 2. Split + render

```bash
./scripts/spec-split docs/features/yaml/factory/workforce/workforce.bundle.yaml
./scripts/spec-split --check docs/features/yaml/factory/workforce/workforce.bundle.yaml
./scripts/docs-render
./scripts/docs-dev            # DocFX :8081
```

## 3. Grill + codegen (Scriban)

| Step | Command |
|------|---------|
| Audit keys ↔ fast OpenAPI | `/grill-line-spec` |
| Scaffold screen | `./codegen/runners/generate write --spec …/ir/spec.yaml` |
| Mock lane | `/line-prototype` |
| Wire fast | `/line-wire` |
| xUnit | `/line-unit` → `dotnet test` |

## 4. Không làm trên portal

- Không author `clients.line` trong portal `ir/spec.yaml`
- Không đặt `line.manifest.json` trên portal

Hub: [LINE-ARTIFACT-COMMANDS](./LINE-ARTIFACT-COMMANDS.md)
