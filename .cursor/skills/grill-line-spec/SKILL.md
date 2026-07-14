---
name: grill-line-spec
description: /grill-line-spec — audit clients.line keys vs portal + fast OpenAPI.
disable-model-invocation: true
---

# /grill-line-spec

**Extracts:** `.cursor/extracts/line-spec.md`

Audit line `ir/spec.yaml` trước `/line-prototype`.

## Checklist

- `clients.line` screens + `automationIds` convention
- API path trong spec = fast `backend/02-openapi.yaml` (fast-api-base repo)
- Request/response keys = portal `ir/spec.yaml` entities (`contract:gen`)
- `shared/line-codegen.registry.json` profile (kiosk)

## Guardrails

- SSOT line repo bundle — không sửa portal entities ở đây
- No C# edits in grill phase
