---
name: grill-line-prototype
description: /grill-line-prototype — audit mock lane before /line-wire.
disable-model-invocation: true
---

# /grill-line-prototype

After `/line-prototype`, before `/line-wire`.

**Extracts:** `.cursor/extracts/line-prototype.md`

## Checklist

- `FastApi:UseMock=true` — kiosk chạy không cần fast
- ViewModel → `MockWorkforceService` → status message
- `automationIds` trong `ir/spec.yaml` khớp convention `workforce-*`
- Generated VM/Service từ `./scripts/line-gen write` compile + xUnit stub pass
- Không gọi fast thật trong prototype lane

## Handoff

- Ready wire → `/line-wire`
- Keys lệch OpenAPI → `/grill-line-spec` + portal `contract:gen`
