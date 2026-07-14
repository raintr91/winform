---
name: grill-line-api
description: /grill-line-api — audit Line envelope parse vs fast response.
disable-model-invocation: true
---

# /grill-line-api

After `/line-wire` — verify Line client HTTP layer matches fast envelope.

## Checklist

- `ApiEnvelope` parses `{ success, data, message }`.
- `WorkforceCheckInRequest` / `Response` keys are snake_case JSON (`badge_id`, `checked_in`, …).
- `./scripts/contract-sync --openapi <portal>/backend/02-openapi.yaml` passes.
- `scripts/smoke-wire.sh` green against fast `:4000`.

## Guardrails

- No portal FE edits.
- Do not flatten `auth: { id }` style nested objects.
