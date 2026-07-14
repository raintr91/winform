## Line wire checklist

1. Fast `:4000` running.
2. `FastApi:UseMock=false`.
3. `dotnet run --project src/Line.App`.
4. `./scripts/smoke-wire.sh`.
5. `./scripts/contract-sync --openapi <fast-repo>/backend/02-openapi.yaml`.

Audit: `/grill-line-api` · `/line-unit`.
