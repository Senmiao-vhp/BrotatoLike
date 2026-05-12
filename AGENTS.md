# Agent 协作说明（本仓库）

远程仓库：https://github.com/Senmiao-vhp/BrotatoLike （Issue tracker 现为 GitHub；若改用 GitLab/本地 Markdown，请同步本节与 [`docs/agents/issue-tracker.md`](docs/agents/issue-tracker.md)。）

## Agent skills

### Issue tracker

Issues 与 PRD 使用本仓库 [**GitHub Issues**](https://github.com/Senmiao-vhp/BrotatoLike/issues)，通过 `gh` CLI 读写。详见 [`docs/agents/issue-tracker.md`](docs/agents/issue-tracker.md)。

### Triage labels

`triage` 等 skills 使用的五类角色与本仓库标签字符串一一映射（默认与 canonical 命名相同）。详见 [`docs/agents/triage-labels.md`](docs/agents/triage-labels.md)。

### Domain docs

单一上下文布局：约定根目录 `CONTEXT.md` 与 `docs/adr/`；若不存在则按 `domain.md` 规则静默跳过。详见 [`docs/agents/domain.md`](docs/agents/domain.md)。
