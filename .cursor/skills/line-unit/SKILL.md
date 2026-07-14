---
name: line-unit
description: /line-unit — xUnit VM/Service smoke (line repo).
disable-model-invocation: true
---

# /line-unit

Run scoped xUnit after `/line-prototype` or `/line-wire`.

```bash
cd ~/workspace/line
dotnet test tests/Line.App.Tests
```

## Checklist

- `CheckInViewModelTests` + generated tests green.
- Mock lane: `MockWorkforceService` returns contract keys.
- Wire lane: optional integration test with fast stub running.
