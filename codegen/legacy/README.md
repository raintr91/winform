# Legacy product-local generators

These C# engines were moved here after Codegenkit 0.4.0 cutover.

Canonical adapters now live in `raintr91/codegenkit`:

- Integration → `--type=be --adapter=dotnet-integration`
- Line → `--type=fe --adapter=dotnet-line`

Use `./codegen/runners/generate` (shim) or `codegenkit` directly.
Do not treat this tree as the executable owner.
