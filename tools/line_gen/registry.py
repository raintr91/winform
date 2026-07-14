from __future__ import annotations

import json
from pathlib import Path

from line_gen.read_spec import repo_root


def load_registry(root: Path | None = None) -> dict:
  base = root or repo_root()
  path = base / "shared" / "line-codegen.registry.json"
  return json.loads(path.read_text(encoding="utf-8"))
