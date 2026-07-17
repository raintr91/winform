# line-base — shop-floor client

WinForms/kiosk client — đối xứng portal + `/wire`.

## Stack

| Layer | Project |
|-------|---------|
| View (kiosk console pilot) | `Line.App` |
| ViewModel | `Line.App/ViewModels` |
| Services | `Line.App/Services` |
| Contracts | `Line.Contracts` |
| HTTP envelope | `Line.Common.Http` |

**Pilot:** workforce check-in · `POST /api/workforce/check-in`

## Quick start

```bash
cd ~/workspace/line
dotnet run --project src/Line.App
# Press Enter at prompt

# Wire — API :4000 running
FastApi__UseMock=false dotnet run --project src/Line.App
```

## Test

```bash
dotnet test
```

## AI harness (code lane)

Skills: `.cursor/skills/` · rules/extracts: `.cursor/`.  
SSOT harness = `.cursor/` tại repo này. Giữ `codegen/` tại repo.
