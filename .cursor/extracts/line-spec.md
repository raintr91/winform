## Line spec checklist

1. Bundle `satellite-feature-bundle/v1` trong **line repo** `docs/features/yaml/`.
2. `clients.line`: screens, `automationIds`, `api.endpoints`.
3. `contractRef.portalIrSpec` — keys khớp portal entities.
4. `./scripts/spec-split` → `ir/spec.yaml`.
5. `/grill-line-spec` — fast OpenAPI path tồn tại.

Không author `clients.line` trên portal.
