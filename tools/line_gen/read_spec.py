from __future__ import annotations

import re
from pathlib import Path

import yaml


def to_kebab(value: str) -> str:
  s = re.sub(r"([a-z])([A-Z])", r"\1-\2", str(value))
  return re.sub(r"[\s_]+", "-", s).lower()


def to_pascal(value: str) -> str:
  parts = re.split(r"[-_\s]+", str(value))
  return "".join(p[:1].upper() + p[1:] for p in parts if p)


def repo_root() -> Path:
  return Path(__file__).resolve().parents[2]


def read_portal_ir_spec(spec_path: str | Path) -> tuple[dict, Path, Path]:
  abs_path = Path(spec_path).resolve()
  spec = yaml.safe_load(abs_path.read_text(encoding="utf-8"))
  if not isinstance(spec, dict):
    raise ValueError(f"Invalid spec: {abs_path}")
  if "ir" in abs_path.parts:
    feature_dir = abs_path.parent.parent
  else:
    feature_dir = abs_path.parent
  return spec, abs_path, feature_dir


def resolve_line_context(spec: dict) -> dict:
  line = spec.get("clients", {}).get("line") or {}
  screens = line.get("screens") or []
  screen = screens[0] if screens else {"id": "screen", "automationIds": {}}
  screen_id = screen.get("id") or "screen"
  screen_pascal = to_pascal(screen_id)

  api = line.get("api", {}).get("endpoints") or {}
  check_in = api.get("checkIn") or {}
  path = check_in.get("path") or "/workforce/check-in"
  method = check_in.get("method") or "POST"

  codegen = spec.get("codegen") or {}
  entity_pascal = to_pascal(codegen.get("entity") or screen_id)
  profile = codegen.get("profile") or line.get("profile") or "kiosk"

  automation = screen.get("automationIds") or {}

  return {
    "screen_id": screen_id,
    "screen_pascal": screen_pascal,
    "entity_pascal": entity_pascal,
    "profile": profile,
    "api_path": path.lstrip("/"),
    "api_method": method,
    "automation": automation,
    "spec": spec,
  }
