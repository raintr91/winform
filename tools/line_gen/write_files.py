from __future__ import annotations

import json
from datetime import datetime, timezone
from pathlib import Path

from line_gen.plan import render_template
from line_gen.read_spec import repo_root


def write_outputs(plan: dict, *, dry_run: bool = False, force: bool = False) -> tuple[list[str], list[dict]]:
  root = repo_root()
  ctx = plan["ctx"]
  written: list[str] = []
  skipped: list[dict] = []

  for item in plan["files"]:
    rel = item["relativePath"]
    dest = root / rel
    if dest.exists() and not force:
      skipped.append({"relativePath": rel, "reason": "exists"})
      continue
    content = render_template(item["template"], ctx)
    if dry_run:
      written.append(rel)
      continue
    dest.parent.mkdir(parents=True, exist_ok=True)
    dest.write_text(content, encoding="utf-8")
    written.append(rel)

  return written, skipped


def write_manifest(feature_dir: Path, plan: dict, spec_path: Path, *, dry_run: bool, written: list[str]) -> dict:
  out_dir = feature_dir / "generated"
  manifest_path = out_dir / "line.manifest.json"
  handoff_path = out_dir / "LINE-HANDOFF.md"
  ctx = plan["ctx"]

  payload = {
    "generatedAt": datetime.now(timezone.utc).isoformat(),
    "spec": str(spec_path),
    "profile": ctx["profile"],
    "screen": ctx["screen_pascal"],
    "files": written,
  }

  handoff = render_template("handoff.md.j2", {**ctx, "spec_path": str(spec_path), "files": written})

  if not dry_run:
    out_dir.mkdir(parents=True, exist_ok=True)
    manifest_path.write_text(json.dumps(payload, indent=2), encoding="utf-8")
    handoff_path.write_text(handoff, encoding="utf-8")

  return {"manifestPath": str(manifest_path), "handoffPath": str(handoff_path)}
