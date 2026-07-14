#!/usr/bin/env bash
# L20 — manual smoke: fast health + workforce check-in envelope (prereq: fast :4000)
set -euo pipefail

FAST_URL="${FAST_URL:-http://127.0.0.1:4000/api}"
BADGE_ID="${BADGE_ID:-SMOKE-001}"
STATION_ID="${STATION_ID:-ST-1}"

echo "==> fast health $FAST_URL/health"
curl -sf "$FAST_URL/health" | grep -q '"success"'

echo "==> POST $FAST_URL/workforce/check-in"
body="$(curl -sf -X POST "$FAST_URL/workforce/check-in" \
  -H "Content-Type: application/json" \
  -d "{\"badge_id\":\"$BADGE_ID\",\"station_id\":\"$STATION_ID\"}")"

echo "$body" | grep -q '"success":true'
echo "$body" | grep -q '"checked_in":true'
echo "smoke-wire: OK"
