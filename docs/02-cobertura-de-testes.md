# 02 – Cobertura de testes

## 1. Meta

A equipe definiu como meta **55% de cobertura de linhas em cada stack** (backend e frontend). Isso fica acima dos cerca de 50% pedidos pelo professor. O dossiê da Entrega 01 previa 80%; a meta foi revista para a Entrega 02, e o dossiê não foi alterado.

A meta vale por stack para que um lado bem coberto não esconda o outro com 0%.

## 2. Frameworks e comandos

| Stack | Framework de testes | Cobertura | Comando |
|---|---|---|---|
| Backend (.NET 10) | xUnit 2.9.3, `Microsoft.AspNetCore.Mvc.Testing` 10.0.0, `Microsoft.NET.Test.Sdk` 17.14.1 | coverlet.collector 6.0.4 (formato Cobertura) | `dotnet test taskflow-backend/TaskFlow.sln --collect:"XPlat Code Coverage"` |
| Frontend (React) | Vitest 4.1.12, Testing Library (React) 16.3.3, jsdom 29.1.1 | `@vitest/coverage-v8` 4.1.12 | `npm run test:coverage --prefix taskflow-frontend` |

Os dois comandos rodam no CI, no workflow [`quality.yml`](../.github/workflows/quality.yml): jobs **Backend (formatação, build e testes)** e **Frontend (lint, formatação e testes)**. Os relatórios ficam salvos como artefatos `cobertura-backend` e `cobertura-frontend`.

## 3. Quantidade de testes

| Stack | Baseline (Entrega 01) | Final na `main` (01/12/2026, `11e237a`) |
|---|---|---|
| Backend | 0 | **36** (36 aprovados, 0 reprovados) |
| Frontend | 27 | **43** (43 aprovados, 0 reprovados) |

### Arquivos de teste

| Arquivo | Testes | Tipo | Origem |
|---|---|---|---|
| `TaskFlow.Testes/Aplicacao/TarefaAplicTransicoesTests.cs` | 12 | Unitário com dublês escritos à mão | PR #2 (S01) |
| `TaskFlow.Testes/Api/TarefasApiTests.cs` | 24 | Integração (API real + SQLite temporário) | PR #3 (S05) |
| `src/api/tarefas.test.js` | 21 | Unitário (`fetch` simulado) | Já existia |
| `src/components/TarefaForm.test.jsx` | 4 | Componente | Já existia |
| `src/App.test.jsx` | 2 | Componente | Já existia |
| `src/components/TarefaCard.test.jsx` | 16 | Componente | PR #7 (S29) |

## 4. Cobertura final

### Backend (medido em 01/12/2026, `main` em `11e237a`)

| Escopo | Linhas | Branches |
|---|---|---|
| **Total** | **88,11%** | **76,04%** (73/96) |
| `TaskFlow.API` | 79,85% | 100% |
| `TaskFlow.Aplicacao` | 90,81% | 67,6% |
| `TaskFlow.Dominio` | 86,45% | 72,5% |
| `TaskFlow.Repositorio` | 98,8% | 83,3% |

Antes do S08 (PR #5), o total de linhas era 88,21% (539/611). A pequena queda vem da nova classe `TarefaDadosDto`, cujas propriedades contam como linhas próprias. O S08 não mexeu em nenhum ramo de decisão, então as branches continuam iguais.

**Exclusão do código gerado.** A medição não conta o arquivo `OpenApiXmlCommentSupport.generated.cs`, que o pacote de OpenAPI gera na pasta `obj/` e que não foi escrito pela equipe. A configuração está em [`taskflow-backend/coverlet.runsettings`](../taskflow-backend/coverlet.runsettings), e a decisão foi tomada no PR [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3). Medido no `53429cc`, contando esse arquivo, o total seria **54,60%** (539/987). A comparação dos dois relatórios confirmou que nenhum outro arquivo foi excluído.

Os números acima são o resumo do coverlet, que soma as linhas por classe; as classes que o compilador cria para métodos `async` repetem algumas linhas. Medido no `53429cc`, contando cada linha uma vez só, o total era 89,7% (338/377).

### Frontend (medido em 01/12/2026, `main` em `11e237a`)

| Arquivo | Statements | Branches | Funções | Linhas |
|---|---|---|---|---|
| **Total** | **55,67%** | **66%** | **53,19%** | **56,37%** ✅ |
| `src/App.jsx` | 36,21% | 30,3% | 29,31% | 37,19% |
| `src/api/tarefas.js` | 100% | 100% | 100% | 100% |
| `src/components/TarefaForm.jsx` | 100% | 100% | 100% | 100% |
| `src/components/TarefaCard.jsx` | 93,33% | 92,42% | 83,33% | 92,85% |

### Evolução da cobertura de linhas do frontend

Cada valor foi medido no commit indicado com `npx vitest run --coverage`.

| Momento | Commit | Testes | Linhas |
|---|---|---|---|
| Baseline (Entrega 01) | `54949a7` | 27 | 45,77% |
| Depois da formatação (PR #1) | `25c7a74` | 27 | 41,93% |
| Depois do S27 (PR #4) | `a59230b` | 27 | 40,49% |
| Depois do S25 (PR #6) | `18a5133` | 27 | 41,46% |
| Testes do `TarefaCard` (PR #7, 1º commit) | `470945a` | 43 | 55,69% |
| Depois do S29 (PR #7) | `e486651` | 43 | **56,37%** |

- **Formatação:** a cobertura de linhas caiu porque o Prettier quebrou linhas longas (o total passou de 225 para 248 linhas). A cobertura de statements continuou em 43,15%, ou seja, o código coberto era o mesmo.
- **S27:** caiu porque o código repetido que saiu estava todo coberto.
- **S25:** subiu um pouco porque as 4 declarações de constantes são linhas novas, executadas quando o arquivo carrega.
- **S29:** os 16 testes novos levaram o `TarefaCard.jsx` de 8,88% para 86,66%, e a remoção dos botões repetidos, para 92,85%.

**A meta de 55% foi atingida nas duas stacks:** backend com 88,11% e frontend com 56,37%.

## 5. Relação entre testes e refatorações

| Refatoração | Testes que protegem | Rodaram antes e depois? |
|---|---|---|
| S01 – Extract Method (PR #2) | 12 testes de `TarefaAplicTransicoesTests` | Sim: 12/12 antes e depois |
| S05 – Remove Middle Man (PR #3) | 24 testes de `TarefasApiTests` + os 12 do S01 | Sim: 36/36 antes e depois |
| S27 – Extract Method (PR #4) | 21 testes de `tarefas.test.js`, que já existiam | Sim: 27/27 antes e depois |
| S08 – Extract Superclass (PR #5) | Testes de POST e PUT de `TarefasApiTests` | Sim: 36/36 antes e depois |
| S25 – Replace Magic Number (PR #6) | `App.test.jsx`, que já existia. Executa as linhas do `INTERVALO_NOTIFICACOES_MS` e do `ALTURA_MINIMA_PAINEL`, mas não as do `MAX_TENTATIVAS_POSICAO` e do `MAX_NOTIFICACOES` | Sim: 27/27 antes e depois |
| S29 – Consolidate Duplicate Conditional Fragments (PR #7) | 16 testes de `TarefaCard.test.jsx`, commitados antes da refatoração | Sim: 43/43 no código original e depois |

Nos PRs com testes novos (#2, #3 e #7), o primeiro commit traz os testes (`test:`) e o seguinte a refatoração (`refactor:`). Assim o histórico mostra que o teste veio antes da mudança. Nos PRs #4, #5 e #6 não houve testes novos: as alterações já eram protegidas pelos testes existentes, com a exceção do S25 descrita acima.

## 6. O que não está coberto e por quê

| Parte | Cobertura | Justificativa |
|---|---|---|
| `src/App.jsx` (arrastar e soltar, posições, `localStorage`, painel de notificações) | 37,19% | Arrastar e soltar em jsdom gera testes frágeis. O S21 (God Component) não foi refatorado, e testar tudo isso só faria sentido junto com essa refatoração. Por isso, duas das quatro linhas alteradas pelo S25 não são executadas pelos testes |
| `TratamentoExcecoesMiddleware` (ramo de erro 500) | 18/27 linhas | O único caminho que gera 500 hoje é o defeito S09 (descrição nula), que não foi corrigido nem testado de propósito |
| `TarefasControllerStatusCodes` | 0/2 linhas | Classe de convenção usada só pelo Swagger; não tem lógica |
| Observadores (`EmailObservador`, `LogSistemaObservador` e outros) | Cobertos indiretamente | Só escrevem no log; os testes de integração passam por eles |
| Ramos de branch do backend | 76,04% | Ramos de validação de tamanho (título acima de 120 caracteres etc.) não têm teste próprio |

## Evidências

- Workflow com testes e cobertura no CI: [`.github/workflows/quality.yml`](../.github/workflows/quality.yml)
- Execuções do CI: https://github.com/EuniceCorreia/TaskFlow-Trabalho/actions/workflows/quality.yml
- Testes do S01: [PR #2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2), commit `af0bdd1`
- Testes de integração e exclusão do código gerado: [PR #3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3), commits `36b7797` e `7a1084f`
- Configuração da cobertura: [`taskflow-backend/coverlet.runsettings`](../taskflow-backend/coverlet.runsettings)
- Baseline do frontend: [`baseline/cobertura-frontend.txt`](../baseline/cobertura-frontend.txt)
- Testes do `TarefaCard`: [PR #7](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7), commit `470945a`
- Resultados de testes, lint e cobertura de cada refatoração: descrições dos PRs [#4](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/4), [#5](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5), [#6](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/6) e [#7](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7)

## Roteiro de 1 minuto

"No início, o backend tinha zero testes e o frontend 45,77% de cobertura de linhas. A meta da equipe foi 55% em cada stack. No backend criamos 36 testes com xUnit: 12 unitários, com dublês escritos à mão, e 24 de integração, que sobem a API de verdade. A cobertura chegou a 88%, sem contar o código que o compilador gera. No frontend, o PR do S29 acrescentou 16 testes do cartão de tarefa e levou a cobertura de 41% para 56,37%. Todas as refatorações foram feitas com testes rodando antes e depois, e os testes entraram num commit separado, antes da mudança."
