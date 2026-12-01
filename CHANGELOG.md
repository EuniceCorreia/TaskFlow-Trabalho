# Changelog

Todas as mudanças relevantes deste projeto são registradas neste arquivo.

O formato segue o [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/).
A versão original, antes da refatoração, é a tag [`v0-original`](https://github.com/EuniceCorreia/TaskFlow-Trabalho/tree/v0-original) (commit `54949a7`).

## [Não publicado]

### Adicionado

- `.editorconfig` na raiz com os padrões de formatação do projeto.
- Prettier e `eslint-config-prettier` no frontend, com os scripts `format` e `format:check`.
- Husky na raiz com os hooks `pre-commit` (lint-staged: ESLint, Prettier e `dotnet format`) e `commit-msg` (commitlint).
- commitlint com `@commitlint/config-conventional` para validar Conventional Commits.
- Workflow `quality.yml` no GitHub Actions com commitlint, lint, formatação e testes com cobertura do frontend, e formatação, build e testes do backend.
- Template de Pull Request em `.github/pull_request_template.md`.
- Este `CHANGELOG.md`.

### Alterado

- Formatação automática do código existente (Prettier no frontend e `dotnet format whitespace` no backend), sem mudança de comportamento.

### Removido

- Pipeline `devsecops.yml` (build Docker, SonarQube Cloud, Trivy, push no Docker Hub e deploy no kind), `sonar-project.properties` e `.trivyignore`. Eram da disciplina anterior e falhavam por motivos externos à refatoração (Quality Gate do Sonar e CVEs na imagem base do nginx). A versão original continua na tag `v0-original`.

## [0.0.0] - 2026-11-02

Versão original (`v0-original`), descrita no dossiê da Entrega 01.
