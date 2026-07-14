from __future__ import annotations

import json
import sys
from pathlib import Path

import typer

TOOLS_DIR = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(TOOLS_DIR))

from line_gen.plan import build_file_plan, repo_root  # noqa: E402
from line_gen.read_spec import read_portal_ir_spec  # noqa: E402
from line_gen.registry import load_registry  # noqa: E402
from line_gen.write_files import write_manifest, write_outputs  # noqa: E402

app = typer.Typer(help="Line client codegen — Jinja2 + Typer (mirror portal:gen)")


@app.command("registry")
def registry_cmd() -> None:
  typer.echo(json.dumps(load_registry(repo_root()), indent=2))


@app.command("dry")
def dry_cmd(
  spec: str = typer.Option(..., "--spec", help="Path to portal ir/spec.yaml"),
  force: bool = typer.Option(False, "--force"),
) -> None:
  _run(spec, dry_run=True, force=force)


@app.command("write")
def write_cmd(
  spec: str = typer.Option(..., "--spec", help="Path to portal ir/spec.yaml"),
  force: bool = typer.Option(False, "--force"),
) -> None:
  _run(spec, dry_run=False, force=force)


def _run(spec: str, *, dry_run: bool, force: bool) -> None:
  spec_data, spec_path, feature_dir = read_portal_ir_spec(spec)
  if not spec_data.get("clients", {}).get("line"):
    raise typer.BadParameter("spec missing clients.line block")
  plan = build_file_plan(spec_data)
  ctx = plan["ctx"]
  typer.echo(f"line-gen: screen={ctx['screen_pascal']} profile={ctx['profile']}")
  typer.echo(f"  spec: {spec_path}")
  written, skipped = write_outputs(plan, dry_run=dry_run, force=force)
  meta = write_manifest(feature_dir, plan, spec_path, dry_run=dry_run, written=written)
  for path in written:
    typer.echo(f"  {'[dry]' if dry_run else 'write'}: {path}")
  for item in skipped:
    typer.echo(f"  skip: {item['relativePath']} ({item['reason']})")
  if not dry_run:
    typer.echo(f"  manifest: {meta['manifestPath']}")


if __name__ == "__main__":
  app()
