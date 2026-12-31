## [1.0.0](https://github.com/ngwes/megapowers/compare/v0.1.1...v1.0.0) (2026-12-31)

### ⚠ BREAKING CHANGES

* the skills no longer start on their own. Type /megapowers in each
  session, or start with one of the commands, and copy the new text of
  docs/agent-instructions.md into the AGENTS.md of your repos.

### Features

* start megapowers only when the developer asks for it ([657ea88](https://github.com/ngwes/megapowers/commit/657ea886b687509caf7884d8f7289941fa95c1d7))

## [0.1.1](https://github.com/ngwes/megapowers/compare/v0.1.0...v0.1.1) (2026-12-29)

### Bug Fixes

* check design and branch before any direct change ([3ef83c5](https://github.com/ngwes/megapowers/commit/3ef83c5de1e49a10688bd1fc1b8c2c3f92dd7956))
* close the gaps between the skills and the documented process ([ac00ef1](https://github.com/ngwes/megapowers/commit/ac00ef1791e3879b807b96af59cb9725f1525be3))
* decide once where a change asked for directly goes ([a1d84c6](https://github.com/ngwes/megapowers/commit/a1d84c6fcfb82503625f0a6fab18b5b9162cb832))
* keep additions on the PR in progress ([4ee7b54](https://github.com/ngwes/megapowers/commit/4ee7b5450a613a3c43f716324c7c994f26cdddc3))
* put each change in the right PR and close the work properly ([5e371bb](https://github.com/ngwes/megapowers/commit/5e371bbf4a852c1360b91070bbeaf57ae0bb5ad8))
* start the plan skill also when there is no design ([ca07770](https://github.com/ngwes/megapowers/commit/ca07770aec25e1430dc48935b35be20b77682b02))

# 0.1.0 (2026-12-29)


### Features

* first version of the plugin: twelve skills that cover design, plan, execution, review and publishing as a stack of PRs. Forked from [superpowers](https://github.com/obra/superpowers) 7.1.0
* guide, process rules and use cases in the README
* test container with Claude Code, Copilot CLI and a sample repo
