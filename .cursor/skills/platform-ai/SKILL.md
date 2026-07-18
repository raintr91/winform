---
name: platform-ai
description: /platform-ai — maintain code-lane harness (.cursor) on this repo.
disable-model-invocation: true
---

# /platform-ai — harness (code repo)

Only when **editing** skills / rules / extracts on **this code repository** — do not implement product features here.

## SSOT

| | |
|--|--|
| Harness | `.cursor/` in the open repository |
| Gen / registry | **Codegenkit** (`dotnet-line`) |
| Handbook / architecture | **base-docs** |

## Skills (keep)

FE/client: `/prototype` · `/grill-prototype` · `/wire` · `/unit` · `/grill-unit` · `/platform-ai`

Package owners install/sync their own skills via `platform-dna` / `codegenkit init`. Do not copy Nuxt/Laravel/portal skill text into this repo.

## Done

- [ ] Code-lane harness only; no docs-authoring skills
- [ ] Minimal alwaysApply (`platform-ai.mdc` from Platform DNA)
