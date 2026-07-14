# Line gen — HANDOFF

Spec: `/home/vutv/workspace/line/docs/features/yaml/factory/workforce/ir/spec.yaml`

Screen: **CheckIn** · profile: **kiosk** · API: `POST /workforce/check-in`

## Generated files

- `src/Line.App/Generated/CheckIn/ICheckInService.cs`
- `src/Line.App/Generated/CheckIn/CheckInService.gen.cs`
- `src/Line.App/Generated/CheckIn/CheckInViewModel.gen.cs`
- `tests/Line.App.Tests/Generated/CheckInViewModelTests.gen.cs`


## Manual follow-up

- Wire DI in `CheckInKioskHost` or WinForms shell
- `/line-wire` with `FastApi:UseMock=false`
- `/grill-line-api` audit envelope keys
