---
name: line-prototype
description: /line-prototype — mock lane, no fast required.
disable-model-invocation: true
---

# /line-prototype

1. `FastApi:UseMock=true` in `appsettings.json`
2. `dotnet run --project src/Line.App`
3. Verify ViewModel → `MockWorkforceService` → status message

Handoff → `/line-wire` when fast stub ready.
