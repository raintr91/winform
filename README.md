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
codegenkit registry --adapter=dotnet-line
codegenkit gen:dry --adapter=dotnet-line -- --spec <path>
codegenkit gen --adapter=dotnet-line -- --spec <path>
```

Pilot profile only: `kiosk-check-in`. Requires .NET 8 SDK.

Product checkouts do **not** keep a root `codegen/` tree — the engine lives in
the Codegenkit package (`adapters/dotnet-line`). Harness SSOT: `.cursor/` from
Platform DNA + Codegenkit + Processkit init (do not hand-maintain ignore blocks).

## Scripts

| Script | Purpose |
|--------|---------|
| `scripts/smoke-wire.sh` | Manual smoke against FastAPI `:4000` check-in |
| `scripts/contract-sync` | Contract sync via `tools/contract_sync` (not Codegenkit) |
