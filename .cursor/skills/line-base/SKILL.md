---
name: line-base
description: /line-base — line client invariants (View → ViewModel → Services → fast).
disable-model-invocation: true
---

# /line-base

Shop-floor client — đối xứng **portal-base**.

## Layers

`View/Kiosk` → `ViewModels` → `Services` → `Line.Contracts` + `Line.Common.Http` → fast `:4000/api`

| Tầng | Không làm |
|------|-----------|
| View | `HttpClient` trực tiếp |
| ViewModel | MES/PLC/SQL |
| Services | UI state |

## Docs hub

`docs/index.md` · `LINE-CLIENT-STRUCTURE.md` · `LINE-PHASE-DIAGRAM.md` · `LINE-ARTIFACT-COMMANDS.md`

## Spec SSOT

`docs/features/yaml/.../ir/spec.yaml` — `clients.line` (không trên portal).

Contract keys: portal `entities` + [portal-contract-naming](~/workspace/portal/.cursor/rules/portal-contract-naming.mdc)
