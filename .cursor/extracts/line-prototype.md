## Line prototype checklist

1. `./scripts/line-gen write --spec …/ir/spec.yaml` (optional regen).
2. `FastApi:UseMock=true`.
3. `dotnet run --project src/Line.App`.
4. ViewModel → mock service → UI ack.
5. xUnit: `dotnet test`.

Next: `/grill-line-prototype` → `/line-wire`.
