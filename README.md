# line-base — Factory AI shop-floor client

WinForms/kiosk client gọi **fast-api-base** — đối xứng `portal-base` + `/wire`.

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
# Mock lane (/line-prototype)
cd ~/workspace/line
dotnet run --project src/Line.App
# Press Enter at prompt

# Wire lane (/line-wire) — fast :4000 running
FastApi__UseMock=false dotnet run --project src/Line.App
```

## Test

```bash
dotnet test
```

## AI workflow

| Command | Skill |
|---------|-------|
| `/line-base` | `.cursor/skills/line-base/SKILL.md` |
| `/line-spec` | `line-spec` |
| `/line-prototype` | `line-prototype` |
| `/line-wire` | `line-wire` |

Docs: `docs/operational/LINE-CLIENT-STRUCTURE.md` · `LINE-PHASE-DIAGRAM.md`

## Note (WinForms)

Linux dev dùng **console kiosk host** cùng ViewModel/Service. Production Windows kiosk → WinForms shell (cùng layer map).
