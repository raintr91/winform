from __future__ import annotations

from pathlib import Path

from jinja2 import Environment, FileSystemLoader, select_autoescape

from line_gen.read_spec import resolve_line_context, repo_root


def render_template(name: str, ctx: dict) -> str:
  base = Path(__file__).parent / "templates"
  env = Environment(
    loader=FileSystemLoader(str(base)),
    autoescape=select_autoescape(enabled_extensions=()),
    trim_blocks=True,
    lstrip_blocks=True,
  )
  return env.get_template(name).render(**ctx)


def build_file_plan(spec: dict) -> dict:
  ctx = resolve_line_context(spec)
  screen = ctx["screen_pascal"]
  base = f"src/Line.App/Generated/{screen}"
  files = [
    {"relativePath": f"{base}/I{screen}Service.cs", "template": "service_interface.cs.j2"},
    {"relativePath": f"{base}/{screen}Service.gen.cs", "template": "service.cs.j2"},
    {"relativePath": f"{base}/{screen}ViewModel.gen.cs", "template": "view_model.cs.j2"},
    {"relativePath": f"tests/Line.App.Tests/Generated/{screen}ViewModelTests.gen.cs", "template": "view_model_test.cs.j2"},
  ]
  return {"ctx": ctx, "files": files}
