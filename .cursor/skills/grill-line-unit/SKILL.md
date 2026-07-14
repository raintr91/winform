---
name: grill-line-unit
description: /grill-line-unit — audit xUnit coverage after /line-unit.
disable-model-invocation: true
---

# /grill-line-unit

After `/line-unit` — coverage + mock gaps.

**Extracts:** `.cursor/extracts/verify-gate.md`

## Input

- `docs/features/.../generated/line.manifest.json`
- `dotnet test tests/Line.App.Tests --collect:"XPlat Code Coverage"` (optional)

## Checklist

- Hand-written + generated ViewModel tests green
- Mock lane: `MockWorkforceService` asserts contract keys
- Generated tests không fake pass (`Skip` undocumented)
- Thiếu file test → quay `/line-unit` hoặc `./scripts/line-gen write` — không tự gen hàng loạt ở grill

## Out of scope

- Playwright / kiosk UI driver (phase sau)
- Portal E2E
