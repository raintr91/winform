# Project Instructions

## Code lane

Skills: `/prototype` · `/grill-prototype` · `/wire` · `/unit` · `/grill-unit` · `/platform-base` · `/platform-mark`

Generation owner: **Codegenkit** (`dotnet-line`).

```bash
codegenkit init --type=fe --adapter=dotnet-line --yes
codegenkit gen:dry --adapter=dotnet-line -- --spec <path>
codegenkit gen --adapter=dotnet-line -- --spec <path>
# Compatibility shim:
./codegen/runners/generate dry --spec <path>
./codegen/runners/generate write --spec <path>
```

Pilot profile only: `kiosk-check-in`. Requires .NET 8 SDK.

SSOT harness: `.cursor/` at this repository (managed subset from Codegenkit).
