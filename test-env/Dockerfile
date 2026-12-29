# Test environment for megapowers. Build it from the root of the repo:
#   docker build -f test-env/Dockerfile -t megapowers-test .
FROM node:24-bookworm-slim AS node

FROM mcr.microsoft.com/dotnet/sdk:10.0
COPY --from=node /usr/local/bin/node /usr/local/bin/node
COPY --from=node /usr/local/lib/node_modules /usr/local/lib/node_modules
RUN ln -s ../lib/node_modules/npm/bin/npm-cli.js /usr/local/bin/npm \
 && ln -s ../lib/node_modules/npm/bin/npx-cli.js /usr/local/bin/npx \
 && apt-get update && apt-get install -y --no-install-recommends git less nano procps ripgrep \
 && rm -rf /var/lib/apt/lists/* \
 && npm install -g @github/copilot @anthropic-ai/claude-code \
 && useradd -m -s /bin/bash dev

# GitHub CLI with the extension for stacked PRs
ARG GH_VERSION=2.103.2
ARG GH_STACK_VERSION=0.3.0
RUN arch=$(dpkg --print-architecture) \
 && curl -fsSL "https://github.com/cli/cli/releases/download/v${GH_VERSION}/gh_${GH_VERSION}_linux_${arch}.tar.gz" | tar xz -C /tmp \
 && mv /tmp/gh_*/bin/gh /usr/local/bin/gh && rm -rf /tmp/gh_* \
 && d=/home/dev/.local/share/gh/extensions/gh-stack && mkdir -p "$d" \
 && curl -fsSL -o "$d/gh-stack" "https://github.com/github/gh-stack/releases/download/v${GH_STACK_VERSION}/linux-${arch}" \
 && chmod +x "$d/gh-stack" && chown -R dev:dev /home/dev/.local

USER dev
ENV CLAUDE_CONFIG_DIR=/home/dev/.claude
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
RUN git config --global user.name "Test Dev" \
 && git config --global user.email "dev@example.invalid" \
 && mkdir -p /home/dev/.copilot /home/dev/.claude /home/dev/.config/gh \
 && git config --global credential.https://github.com.helper '!gh auth git-credential' \
 && echo "alias copilot='copilot --plugin-dir /opt/megapowers'" >> /home/dev/.bashrc \
 && echo "alias claude='claude --plugin-dir /opt/megapowers --permission-mode auto'" >> /home/dev/.bashrc

COPY --chown=dev:dev test-env/sample-repo /tmp/sample/sample-repo
COPY --chown=dev:dev test-env/create-sample-repo.sh /tmp/sample/
RUN bash /tmp/sample/create-sample-repo.sh /tmp/sample/sample-repo /home/dev/sample-repo \
 && cd /home/dev/sample-repo && dotnet restore \
 && rm -rf /tmp/sample

# Last step, so that changing the plugin doesn't rebuild the rest.
COPY --chown=dev:dev plugin /opt/megapowers

WORKDIR /home/dev/sample-repo
CMD ["bash"]
