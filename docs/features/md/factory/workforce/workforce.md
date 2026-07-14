# Workforce Check-In

- **Testcase:** _None_

Kiosk check-in — POST /workforce/check-in

## clients.line

```yaml
profile: kiosk
screens:
- id: check-in
  route: workforce/check-in
  automationIds:
    page: workforce-check-in-page
    badge-input: workforce-badge-input
    submit-btn: workforce-check-in-btn
    status: workforce-check-in-status
    employee: workforce-check-in-employee
devices:
- badgeReader
api:
  endpoints:
    checkIn:
      method: POST
      path: /workforce/check-in
```

## Design intent

**Shell:** #shell: KioskCheckIn
