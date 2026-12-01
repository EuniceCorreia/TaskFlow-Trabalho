# 03 – Ferramentas

## 1. Ferramentas, versões e finalidade

| Ferramenta | Versão | Finalidade | Arquivos de configuração |
|---|---|---|---|
| .NET SDK | 10.0.402 (local) / 10.0.x (CI) | Build e testes do backend | `taskflow-backend/TaskFlow.sln`, `*.csproj` |
| `dotnet format` (whitespace) | incluído no SDK | Formatador do backend | [`.editorconfig`](../.editorconfig) |
| ESLint | 10.14.0 | Linter do frontend | [`taskflow-frontend/eslint.config.js`](../taskflow-frontend/eslint.config.js) |
| Prettier | 3.10.1 | Formatador do frontend | [`taskflow-frontend/.prettierrc.json`](../taskflow-frontend/.prettierrc.json), [`.prettierignore`](../taskflow-frontend/.prettierignore) |
| eslint-config-prettier | 10.1.9 | Desliga regras do ESLint que conflitam com o Prettier | `eslint.config.js` |
| xUnit | 2.9.3 | Testes do backend | [`TaskFlow.Testes.csproj`](../taskflow-backend/TaskFlow.Testes/TaskFlow.Testes.csproj) |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.0 | Testes de integração da API (`WebApplicationFactory`) | `TaskFlow.Testes.csproj` |
| coverlet.collector | 6.0.4 | Cobertura do backend | [`taskflow-backend/coverlet.runsettings`](../taskflow-backend/coverlet.runsettings) |
| Vitest | 4.1.12 | Testes do frontend | [`taskflow-frontend/vite.config.js`](../taskflow-frontend/vite.config.js) |
| @vitest/coverage-v8 | 4.1.12 | Cobertura do frontend | `vite.config.js` |
| Testing Library (React) | 16.3.3 | Testes de componentes | — |
| Husky | 9.1.7 | Hooks do Git | [`.husky/pre-commit`](../.husky/pre-commit), [`.husky/commit-msg`](../.husky/commit-msg) |
| lint-staged | 17.6.3 | Roda lint e formatação só nos arquivos do commit | [`taskflow-frontend/.lintstagedrc.json`](../taskflow-frontend/.lintstagedrc.json), [`taskflow-backend/.lintstagedrc.json`](../taskflow-backend/.lintstagedrc.json) |
| commitlint | 21.3.0 (`@commitlint/cli` e `config-conventional`) | Valida Conventional Commits | [`commitlint.config.js`](../commitlint.config.js) |
| GitHub Actions | — | CI | [`.github/workflows/quality.yml`](../.github/workflows/quality.yml) |
| GitHub CLI (`gh`) | — | Abrir PRs, acompanhar checks e fazer merge pelo terminal (guias das integrantes) | — |

## 2. Linter e formatação em duas etapas

| Etapa | Frontend | Backend |
|---|---|---|
| **1. Hook `pre-commit`** (Husky + lint-staged) | `eslint --max-warnings=0` e `prettier --check` nos `.js/.jsx`; `prettier --check` nos `.css/.html/.json` | `dotnet format whitespace --verify-no-changes` nos `.cs` |
| **2. CI** (`quality.yml`) | `npm run lint -- --max-warnings=0` e `npm run format:check` | `dotnet format whitespace --verify-no-changes` e `dotnet build` |

Os hooks **só verificam**, não reescrevem o código: quem faz o commit vê o erro e corrige (`npm run format` ou `dotnet format whitespace`).

## 3. Validação de commits (Conventional Commits)

| Etapa | Como |
|---|---|
| Hook `commit-msg` | `npx --no -- commitlint --edit "$1"` |
| CI | Job **Commitlint**: `npx commitlint --from <base do PR> --to <head do PR>` |

Teste feito no PR #1: a mensagem "arrumei umas coisas" foi recusada (2 problemas) e "chore: configure husky and commitlint" foi aceita.

## 4. CI

O workflow [`quality.yml`](../.github/workflows/quality.yml) roda em todo PR para a `main` e em todo push na `main`:

| Job | Etapas |
|---|---|
| Commitlint | Valida as mensagens dos commits do PR |
| Frontend (lint, formatação e testes) | `npm ci`, ESLint, Prettier e Vitest com cobertura |
| Backend (formatação, build e testes) | `dotnet restore`, `dotnet format`, `dotnet build` e `dotnet test` com cobertura |

Os três jobs são **checks obrigatórios** na regra de proteção da `main` (ver [05 – Repositório](05-repositorio.md)).

**Pipeline DevSecOps removida.** O `devsecops.yml`, herdado da disciplina de DevOps (build Docker, SonarQube Cloud, Trivy, push no Docker Hub e deploy no kind), foi removido no PR [#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1), commit `fe0f776`, por decisão da equipe. Ele falhava por motivos externos à refatoração:
- o Quality Gate do Sonar contava as linhas reformatadas como "código novo";
- o Trivy encontrou CVEs novas na imagem base do nginx.

A pipeline original continua na tag `v0-original`.

## 5. Uso de IA

| Ferramenta | Modelo | Quem usou | Para quê |
|---|---|---|---|
| Claude Code | Claude Opus 5.5 (Anthropic) | Eunice | Diagnóstico, configuração das ferramentas, testes e refatorações do S01 e do S05, guias passo a passo das integrantes e esta documentação |
| GitHub Copilot no VS Code | Copilot (modo Agent) | Maria e Vitoria | Aplicar nos arquivos o código das refatorações S27, S08, S25 e S29 (testado antes pela equipe) e explicar o código para a apresentação |

### Processo de revisão humana

1. A IA sugere o código. A integrante roda os testes **antes e depois** e confere o diff.
2. O código entra num PR com a seção **"Uso de IA"** preenchida: modelo, objetivo, o que foi sugerido, aplicado e descartado, e limitações.
3. **Outra integrante** revisa o PR, deixa pelo menos um comentário sobre o código (classificado como bloqueante ou não bloqueante) e aprova.
4. A autora responde e resolve a conversa. Só então o merge é liberado (regra da `main`).
5. O item "O código gerado com IA foi revisado por um integrante" do checklist só é marcado depois da aprovação.

| PR | Código com IA | Revisão humana |
|---|---|---|
| [#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1) | Configurações e workflow | Maria: aprovado |
| [#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2) | Testes e refatoração do S01 | Vitoria: aprovado |
| [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3) | Testes de integração e refatoração do S05 | Maria: aprovado |
| ⏳ S27, S08 | Refatorações aplicadas com Copilot | Pendente (Vitoria e Eunice) |
| ⏳ S25, S29 | Refatorações e testes aplicados com Copilot | Pendente (Maria e Eunice) |

## 6. Limitações encontradas

| Limitação | Situação |
|---|---|
| As actions `@v4` usam Node.js 20, que foi descontinuado (aviso no CI) | Apontado pela Maria na revisão do PR #1. **Melhoria futura:** atualizar para `@v5` |
| Analisadores .NET (`AnalysisLevel`) e `TreatWarningsAsErrors` não foram ativados | Fariam o build falhar com os 18 avisos CA do baseline. Fica como melhoria futura |
| No Windows, o Git grava quebras de linha como CRLF | Resolvido com `"endOfLine": "auto"` no Prettier |
| Código gerado pelo compilador distorcia a cobertura do backend | Excluído pelo `coverlet.runsettings` (54,60% → 88,21%), com os dois números registrados |
| SonarQube e Trivy deixaram de rodar | A análise de qualidade passou a ser ESLint, `dotnet format`, testes e revisão humana |
| Pacote `SQLitePCLRaw.lib.e_sqlite3` vulnerável (NU1903) | Já estava no baseline; atualização de dependência fora do escopo |

## Evidências

- Configuração das ferramentas: [PR #1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1), commits `16b757e` e `fe0f776`
- Formatação do código existente: commit `b82be7c`
- Execuções do CI: https://github.com/EuniceCorreia/TaskFlow-Trabalho/actions/workflows/quality.yml
- Seções "Uso de IA" de cada PR: [#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1), [#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2), [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3)
- Revisão que apontou o Node.js 20: comentário da Maria no PR #1, arquivo `.github/workflows/quality.yml`

## Roteiro de 1 minuto

"O lint e a formatação rodam em duas etapas. A primeira é o hook de pre-commit, com Husky e lint-staged, que roda o ESLint e o Prettier no frontend e o `dotnet format` no backend. A segunda é o CI no GitHub Actions. As mensagens de commit seguem Conventional Commits, validadas pelo commitlint no hook `commit-msg` e no CI. Os testes rodam no CI com cobertura: Vitest no frontend, xUnit no backend. Usamos IA, o Claude e o Copilot, sempre declarada na seção 'Uso de IA' de cada PR, e todo código passa pela revisão e aprovação de outra integrante antes do merge."
