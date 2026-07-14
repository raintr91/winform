"""Validate Line.Contracts JsonPropertyName keys against portal OpenAPI export."""

from __future__ import annotations

import re
from pathlib import Path

import typer
import yaml

app = typer.Typer(help="Sync Line.Contracts with fast OpenAPI (portal export).")


def _csharp_json_keys(contracts_dir: Path) -> dict[str, set[str]]:
    pattern = re.compile(r'\[JsonPropertyName\("([^"]+)"\)\]')
    result: dict[str, set[str]] = {}
    for path in contracts_dir.rglob("*.cs"):
        text = path.read_text(encoding="utf-8")
        keys = set(pattern.findall(text))
        if keys:
            result[str(path.relative_to(contracts_dir))] = keys
    return result


def _openapi_schema_keys(openapi_path: Path, schema_name: str) -> set[str]:
    doc = yaml.safe_load(openapi_path.read_text(encoding="utf-8"))
    schema = doc.get("components", {}).get("schemas", {}).get(schema_name, {})
    props = schema.get("properties", {})
    return set(props.keys())


@app.command()
def check(
    openapi: Path = typer.Option(
        ...,
        help="Portal path: docs/features/.../backend/02-openapi.yaml",
    ),
    contracts_dir: Path = typer.Option(
        Path("src/Line.Contracts"),
        help="Line.Contracts root",
    ),
    request_schema: str = typer.Option("WorkforceCheckInRequest"),
    response_keys: str = typer.Option(
        "checked_in,employee_name,shift_id,message",
        help="Expected response JSON keys (fast envelope data payload)",
    ),
) -> None:
    """Compare hand-written contracts with OpenAPI schema property names."""
    if not openapi.is_file():
        typer.echo(f"missing openapi: {openapi}", err=True)
        raise typer.Exit(1)

    csharp = _csharp_json_keys(contracts_dir)
    req_keys = _openapi_schema_keys(openapi, request_schema)
    res_keys = {k.strip() for k in response_keys.split(",") if k.strip()}

    typer.echo(f"OpenAPI request  ({request_schema}): {sorted(req_keys)}")
    typer.echo(f"Expected response keys: {sorted(res_keys)}")

    workforce = csharp.get("Workforce/WorkforceContracts.cs", set())
    missing_req = req_keys - workforce
    missing_res = res_keys - workforce
    if missing_req or missing_res:
        typer.echo("MISMATCH — update Line.Contracts or re-export OpenAPI", err=True)
        if missing_req:
            typer.echo(f"  request keys missing in C#: {sorted(missing_req)}")
        if missing_res:
            typer.echo(f"  response keys missing in C#: {sorted(missing_res)}")
        raise typer.Exit(1)

    typer.echo("contract-sync: OK — keys aligned")


if __name__ == "__main__":
    app()
