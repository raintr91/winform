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

## Code lane (agents)

Skills: `/prototype` · `/grill-prototype` · `/wire` · `/unit` · `/grill-unit` · `/platform-ai` · `/business-impact-review`

Generation owner: **Codegenkit** (`dotnet-line`).
Lane bootstrap: **Platform DNA** (`--type=fe --adapter=dotnet-line`).

```bash
platform-dna init --type=fe --adapter=dotnet-line --yes
codegenkit init --type=fe --adapter=dotnet-line --yes
codegenkit gen:dry --adapter=dotnet-line -- --spec <path>
codegenkit gen --adapter=dotnet-line -- --spec <path>
# Compatibility shim:
./codegen/runners/generate dry --spec <path>
./codegen/runners/generate write --spec <path>
```

Pilot profile only: `kiosk-check-in`. Requires .NET 8 SDK.

SSOT harness: `.cursor/` at this repository (Platform DNA + Codegenkit + Processkit). Giữ `codegen/` tại repo.
