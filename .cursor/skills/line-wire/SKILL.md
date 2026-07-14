---
name: line-wire
description: /line-wire — real fast-api-base URL.
disable-model-invocation: true
---

# /line-wire

1. Start fast: `uvicorn app.main:app --port 4000` in `~/workspace/fast-api-base`
2. `FastApi:UseMock=false` · `FastApi:BaseUrl=http://127.0.0.1:4000/api`
3. `dotnet run --project src/Line.App`
4. Audit envelope + contract keys → `/grill-line-api`
