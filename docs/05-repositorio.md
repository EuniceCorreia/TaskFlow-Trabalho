# 05 – Repositório

Repositório público: https://github.com/EuniceCorreia/TaskFlow-Trabalho

## 1. Organização

| Item | Padrão adotado |
|---|---|
| Branch `original` | Congelada no commit `54949a7` (tag `v0-original`). Protegida contra push, exclusão e force push |
| Branch `main` | Versão refatorada. Só recebe mudanças por Pull Request |
| Branches de trabalho | `Integrante/tipo/descricao`, por exemplo `Eunice/refactor/S01-extract-method` e `Maria/refactor/S27-extract-method` |
| Commits | Conventional Commits (`refactor:`, `test:`, `docs:`, `ci:`, `chore:`, `style:`), validados pelo commitlint |
| Pull Requests | Um PR por refatoração, com o template [`.github/pull_request_template.md`](../.github/pull_request_template.md) |
| Issues | Não foram usadas: o planejamento ficou no dossiê da Entrega 01 e o acompanhamento nos próprios PRs |

## 2. Pull Requests

| PR | Título | Smell | Autora | Revisora | Comentário da revisão | Status |
|---|---|---|---|---|---|---|
| [#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1) | chore: infraestrutura de qualidade (PR 0) | — | Eunice | Maria | não bloqueante (actions `@v4` com Node.js 20) | ✅ mesclado |
| [#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2) | refactor: S01 extract transition method in TarefaAplic | S01 | Eunice | Vitoria | não bloqueante (inconsistência das notificações, S03) | ✅ mesclado |
| [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3) | refactor: S05 remove TarefaFacade middle man | S05 (e S06) | Eunice | Maria | não bloqueante (README e dossiê citam a Facade) | ✅ mesclado |
| ⏳ | refactor: S27 extract request function in api client | S27 | Maria | Vitoria | ⏳ | ⏳ pendente |
| ⏳ | refactor: S08 extract superclass for tarefa DTOs | S08 | Maria | Eunice | ⏳ | ⏳ pendente |
| ⏳ | refactor: S25 replace magic numbers with named constants | S25 | Vitoria | Maria | ⏳ | ⏳ pendente |
| ⏳ | refactor: S29 consolidate duplicated action buttons in TarefaCard | S29 | Vitoria | Eunice | ⏳ | ⏳ pendente |
| ⏳ | docs: documentação da Entrega 02 | — | Eunice | ⏳ | ⏳ | ⏳ pendente |

### Participação por integrante (ao final do plano)

| Integrante | PRs de refatoração como autora | Revisões |
|---|---|---|
| Eunice | 2 (S01 e S05) + infraestrutura + documentação | S08 e S29 ⏳ |
| Maria | 2 (S27 e S08) ⏳ | #1 ✅, #3 ✅, S25 ⏳ |
| Vitoria | 2 (S25 e S29) ⏳ | #2 ✅, S27 ⏳ |

Todas ficam com pelo menos 2 PRs de autoria e 2 revisões. Ninguém aprova o próprio PR: a regra da `main` exige aprovação de outra pessoa.

## 3. Evidências de revisão de código

Cada revisão tem pelo menos um comentário numa linha do código, classificado como bloqueante ou não bloqueante. A autora responde e resolve a conversa antes do merge.

| PR | Comentário da revisora (resumo) | Resposta e resolução |
|---|---|---|
| #1 | Maria, em `.github/workflows/quality.yml`: as actions `@v4` usam Node.js 20, descontinuado; dá para atualizar para `@v5` num PR futuro | Eunice concordou e registrou como melhoria futura em [03 – Ferramentas](03-ferramentas.md). Conversa resolvida, PR aprovado |
| #2 | Vitoria, em `AplicTarefa.cs`: o parâmetro `eventoNotificado: null` deixa claro que Retomar e Reabrir não notificam; vale registrar no S03 como inconsistência que já existia | Eunice registrou o S03 como smell remanescente em [01 – Análise de smells](01-analise-de-smells.md). Conversa resolvida, PR aprovado |
| #3 | Maria, em `TarefasController.cs`: sem a Facade, o README e o dossiê ainda citam o padrão; vale atualizar no PR de documentação | Eunice respondeu que a mudança seria registrada em [04 – Arquitetura](04-arquitetura-e-dependencias.md) e no README, sem alterar o dossiê. Conversa resolvida, PR aprovado |

## 4. CI/CD e hooks

| Item | Situação |
|---|---|
| CI | Workflow [`quality.yml`](../.github/workflows/quality.yml) com 3 jobs: Commitlint, Frontend e Backend |
| CD | Não há mais deploy automático: a pipeline DevSecOps foi removida no PR #1 (ver [03 – Ferramentas](03-ferramentas.md)) |
| Hook `pre-commit` | lint-staged: ESLint e Prettier no frontend, `dotnet format` no backend |
| Hook `commit-msg` | commitlint (Conventional Commits) |

## 5. Proteção dos branches

Configurada em 30/11/2026 com *rulesets* do GitHub, sem lista de exceções (vale para todas, inclusive a dona do repositório):

| Regra | Branch | Exige ou bloqueia |
|---|---|---|
| Protecao branch original | `original` | Bloqueia qualquer push (*restrict updates*), exclusão e force push |
| Protecao branch main | `main` | PR obrigatório; 1 aprovação; conversas resolvidas antes do merge; checks obrigatórios **Commitlint**, **Frontend (lint, formatação e testes)** e **Backend (formatação, build e testes)**; bloqueia exclusão e force push |

## 6. Histórico de commits

Saída real de `git log --oneline --graph original..main` em 01/12/2026:

```
*   53429cc Merge pull request #3 from EuniceCorreia/Eunice/refactor/S05-remove-middle-man
|\
| * 7a1084f test: exclude compiler-generated code from coverage
| * c5ad24e refactor: remove TarefaFacade middle man
| * 36b7797 test: add API integration tests for tarefas endpoints
|/
*   75e4163 Merge pull request #2 from EuniceCorreia/Eunice/refactor/S01-extract-method
|\
| * ebf02ac refactor: extract transition method in TarefaAplic
| * af0bdd1 test: add characterization tests for TarefaAplic transitions
|/
*   25c7a74 Merge pull request #1 from EuniceCorreia/Eunice/chore/pr0-infra-qualidade
|\
| * fe0f776 ci: remove devsecops pipeline, sonar and trivy
| * 16b757e chore: configure quality tools, ci and pr template
| * b82be7c style: format code with prettier and dotnet format
|/
* 0c58786 docs: converte evidencias do baseline para UTF-8
* 6d8bb46 docs: dossie, baseline e README da Entrega 01
```

Saída real de `git shortlog -sn original..main` em 01/12/2026:

```
    10	Eunice Correia
     3	EuniceCorreia
```

As duas linhas são da mesma pessoa: os 3 commits de "EuniceCorreia" são os merges feitos pelo botão do GitHub, que usa o nome de usuário. Os commits das outras integrantes vão aparecer quando os PRs delas forem mesclados.

> ⏳ **Antes da entrega:** rodar de novo os dois comandos e substituir as saídas acima pelas finais.

## 7. Contribuições das integrantes

| Integrante | Contribuições |
|---|---|
| Eunice | Dossiê da Entrega 01; configuração do repositório e das proteções; PR #1 (ferramentas e CI); PR #2 (S01); PR #3 (S05); documentação da Entrega 02; revisões do S08 e do S29 ⏳ |
| Maria | Revisões dos PRs #1 e #3; PRs do S27 e do S08 ⏳; revisão do S25 ⏳ |
| Vitoria | Revisão do PR #2; PRs do S25 e do S29 (incluindo os 16 testes do `TarefaCard`) ⏳; revisão do S27 ⏳ |

## Evidências

- Lista de PRs: https://github.com/EuniceCorreia/TaskFlow-Trabalho/pulls?q=is%3Apr
- PRs mesclados: [#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1), [#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2), [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3)
- Histórico de commits: https://github.com/EuniceCorreia/TaskFlow-Trabalho/commits/main
- Execuções do CI: https://github.com/EuniceCorreia/TaskFlow-Trabalho/actions
- Regras de proteção da `main` (visíveis para colaboradores): https://github.com/EuniceCorreia/TaskFlow-Trabalho/rules
- Template de PR: [`.github/pull_request_template.md`](../.github/pull_request_template.md)

## Roteiro de 1 minuto

"A versão original ficou congelada na branch `original` e na tag `v0-original`, protegida contra push. A `main` só aceita mudanças por PR, com uma aprovação de outra integrante, as conversas resolvidas e os três checks do CI verdes. Cada refatoração tem um PR próprio, com branch no padrão integrante/tipo/descrição e commits no padrão Conventional Commits. As revisões têm comentários reais no código, como o do Node.js 20 nas actions ou o da inconsistência das notificações, e cada comentário foi respondido e resolvido antes do merge. O histórico mostra, em cada PR, o commit de teste antes do commit de refatoração."
