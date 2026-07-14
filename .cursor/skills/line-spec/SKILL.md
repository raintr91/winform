---
name: line-spec
description: /line-spec — author line bundle + clients.line (this repo).
disable-model-invocation: true
---

# /line-spec — Line client spec

**Extracts:** `.cursor/extracts/line-spec.md`

**In:** `docs/features/yaml/.../{function}.bundle.yaml` · `./scripts/spec-split`

**Out:** `ir/spec.yaml` với `clients.line` — không author trên portal.

## Workflow

1. Draft từ `docs/templates/line-client.bundle.yaml`
2. `contractRef.portalIrSpec` → portal entities (audit keys)
3. `./scripts/spec-split <bundle.yaml>`
4. `./scripts/spec-split --check <bundle.yaml>`
5. Handoff → `/grill-line-spec` → `/line-prototype`

Detail: `docs/operational/LINE-SPEC-WORKFLOW.md` · `LINE-ARTIFACT-COMMANDS.md`
