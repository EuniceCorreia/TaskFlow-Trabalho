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
| [#4](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/4) | refactor: S27 extract request function in api client | S27 | Maria | Vitoria | não bloqueante (`...argumentosFetch` esconde a assinatura do `fetch`) | ✅ mesclado |
| [#5](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5) | refactor: S08 extract superclass for tarefa DTOs | S08 | Maria | Eunice | não bloqueante (avisos `CS8618` na classe base) | ✅ mesclado |
| [#6](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/6) | refactor: S25 replace magic numbers with named constants | S25 | Vitoria | Maria | não bloqueante (constantes com os mesmos valores) | ✅ mesclado |
| [#7](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7) | refactor: S29 consolidate duplicated action buttons in TarefaCard | S29 | Vitoria | Eunice | não bloqueante (o `else` do ternário depende da condição de fora) | ✅ mesclado |
| PR de documentação | docs: documentação da Entrega 02 | — | Eunice | Maria ou Vitoria | — | aberto por último, depois deste documento |

### Participação por integrante

| Integrante | PRs como autora | Revisões de PRs de colegas |
|---|---|---|
| Eunice | #2 (S01) e #3 (S05), mais #1 (infraestrutura) e o PR de documentação | #5 e #7 |
| Maria | #4 (S27) e #5 (S08) | #1, #3 e #6 |
| Vitoria | #6 (S25) e #7 (S29) | #2 e #4 |

Todas têm pelo menos 2 PRs de autoria e 2 revisões. Ninguém aprovou o próprio PR: a regra da `main` exige aprovação de outra pessoa, e o GitHub não deixa a autora aprovar.

**Aprovações sem comentário.** Nos PRs #5 e #6 há uma aprovação da Eunice só com o texto ".", e no #7 a primeira aprovação dela tinha um texto geral, sem comentário no código (depois apagado). Essas aprovações foram feitas antes de a revisão ser refeita no padrão pedido (ver [03 – Ferramentas](03-ferramentas.md), "IA nas revisões de código"). O GitHub não permite apagar uma aprovação, por isso elas continuam no histórico. As revisões que valem são as da tabela acima, cada uma com um comentário numa linha do código. No #6, a revisora é a Maria.

## 3. Evidências de revisão de código

Cada revisão tem pelo menos um comentário numa linha do código, classificado como bloqueante ou não bloqueante. A autora responde e resolve a conversa antes do merge.

| PR | Comentário da revisora (resumo) | Resposta e resolução |
|---|---|---|
| #1 | Maria, em `.github/workflows/quality.yml`: as actions `@v4` usam Node.js 20, descontinuado; dá para atualizar para `@v5` num PR futuro | Eunice concordou e registrou como melhoria futura em [03 – Ferramentas](03-ferramentas.md). Conversa resolvida, PR aprovado |
| #2 | Vitoria, em `AplicTarefa.cs`: o parâmetro `eventoNotificado: null` deixa claro que Retomar e Reabrir não notificam; vale registrar no S03 como inconsistência que já existia | Eunice registrou o S03 como smell remanescente em [01 – Análise de smells](01-analise-de-smells.md). Conversa resolvida, PR aprovado |
| #3 | Maria, em `TarefasController.cs`: sem a Facade, o README e o dossiê ainda citam o padrão; vale atualizar no PR de documentação | Eunice respondeu que a mudança seria registrada em [04 – Arquitetura](04-arquitetura-e-dependencias.md) e no README, sem alterar o dossiê. Conversa resolvida, PR aprovado |
| #4 | Vitoria, em `src/api/tarefas.js`, linha 5: receber `...argumentosFetch` esconde a assinatura do `fetch`; talvez fosse mais legível receber `(url, opcoes)` explícitos | Maria manteve, porque o `listar` chama o `fetch` só com a URL e os testes conferem exatamente essa chamada; a sugestão ficou para uma próxima evolução. Conversa resolvida, PR aprovado |
| #5 | Eunice, em `TarefaDadosDto.cs`, linha 8: os campos `string` continuam sem valor inicial e geram o aviso `CS8618`, agora 3 numa classe só em vez de 6; corrigir mudaria o que a API aceita | Maria explicou que manteve assim para não mudar o comportamento e registrou como melhoria futura. Conversa resolvida, PR aprovado |
| #6 | Maria, em `App.jsx`, linha 13: as 4 constantes eliminaram os números mágicos e deixaram a intenção de cada limite explícita, com os mesmos valores originais | Vitoria concordou. Conversa resolvida, PR aprovado. O comentário confirma a preservação dos valores, mas não aponta nenhuma melhoria |
| #7 | Eunice, em `TarefaCard.jsx`, linha 137: o ternário considera que, se o status não é Pendente, é Pausada; isso depende da condição de fora | Vitoria explicou que manteve assim para não mudar o comportamento e que os testes do `TarefaCard` acusariam a diferença. Conversa resolvida, PR aprovado |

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

Saída real de `git log --oneline --graph original..main` em 01/12/2026, com os 7 PRs mesclados (`main` em `11e237a`, antes do PR de documentação):

```
*   11e237a Merge pull request #7 from EuniceCorreia/Vitoria/refactor/S29-consolidate-buttons
|\
| * e486651 refactor: consolidate duplicated action buttons in TarefaCard
| * 470945a test: add characterization tests for TarefaCard
* |   099ca55 Merge pull request #5 from EuniceCorreia/Maria/refactor/S08-extract-superclass
|\ \
| |/
|/|
| * 15c8c51 refactor: extract superclass for tarefa DTOs
* |   18a5133 Merge pull request #6 from EuniceCorreia/Vitoria/refactor/S25-magic-numbers
|\ \
| |/
|/|
| * b74d5e6 refactor: replace magic numbers with named constants in App
|/
*   a59230b Merge pull request #4 from EuniceCorreia/Maria/refactor/S27-extract-method
|\
| * 812d100 refactor: extract request function in api client
|/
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
     5	Vitória do Amaral Viana
     4	Maria Laura Jeronimo
     3	EuniceCorreia
```

- **Eunice:** "Eunice Correia" e "EuniceCorreia" são a mesma pessoa. Os 3 commits de "EuniceCorreia" são os merges dos PRs #1 a #3, feitos pelo botão do GitHub, que usa o nome de usuário. Os 10 commits incluem os 2 da Entrega 01 (`6d8bb46` e `0c58786`), que foram para a `main` direto, antes de a proteção existir (30/11/2026). Depois da proteção, nenhum commit entrou na `main` sem PR.
- **Vitoria:** 3 commits nos PRs #6 e #7, mais os 2 merges.
- **Maria:** 2 commits nos PRs #4 e #5, mais os 2 merges.

O commit do PR de documentação ainda não aparece aqui, porque esta saída foi gerada antes de ele existir.

## 7. Contribuições das integrantes

| Integrante | Contribuições |
|---|---|
| Eunice | Dossiê da Entrega 01; configuração do repositório e das proteções; PR #1 (ferramentas e CI); PR #2 (S01); PR #3 (S05); documentação da Entrega 02; revisões dos PRs #5 (S08) e #7 (S29) |
| Maria | PRs #4 (S27) e #5 (S08); revisões dos PRs #1, #3 e #6 (S25) |
| Vitoria | PRs #6 (S25) e #7 (S29, incluindo os 16 testes do `TarefaCard`); revisões dos PRs #2 e #4 (S27) |

## Evidências

- Lista de PRs: https://github.com/EuniceCorreia/TaskFlow-Trabalho/pulls?q=is%3Apr
- PRs mesclados: [#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1), [#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2), [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3), [#4](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/4), [#5](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5), [#6](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/6), [#7](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7)
- Histórico de commits: https://github.com/EuniceCorreia/TaskFlow-Trabalho/commits/main
- Execuções do CI: https://github.com/EuniceCorreia/TaskFlow-Trabalho/actions
- Regras de proteção da `main` (visíveis para colaboradores): https://github.com/EuniceCorreia/TaskFlow-Trabalho/rules
- Template de PR: [`.github/pull_request_template.md`](../.github/pull_request_template.md)

## Roteiro de 1 minuto

"A versão original ficou congelada na branch `original` e na tag `v0-original`, protegida contra push. A `main` só aceita mudanças por PR, com uma aprovação de outra integrante, as conversas resolvidas e os três checks do CI verdes. Cada refatoração tem um PR próprio, com branch no padrão integrante/tipo/descrição e commits no padrão Conventional Commits. As revisões têm comentários reais no código, como o do Node.js 20 nas actions ou o da inconsistência das notificações, e cada comentário foi respondido e resolvido antes do merge. Nos PRs com testes novos, o histórico mostra o commit de teste antes do commit de refatoração. Cada integrante foi autora de dois PRs de refatoração e revisou pelo menos dois PRs das colegas."
