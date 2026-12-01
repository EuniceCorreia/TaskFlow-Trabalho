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

| Stack | Baseline (Entrega 01) | Hoje na `main` (01/12/2026) | Ao final do plano |
|---|---|---|---|
| Backend | 0 | **36** (36 aprovados, 0 reprovados) | 36 |
| Frontend | 27 | **27** (27 aprovados, 0 reprovados) | 43 (⏳ +16 do PR do S29) |

### Arquivos de teste

| Arquivo | Testes | Tipo | Origem |
|---|---|---|---|
| `TaskFlow.Testes/Aplicacao/TarefaAplicTransicoesTests.cs` | 12 | Unitário com dublês escritos à mão | PR #2 (S01) |
| `TaskFlow.Testes/Api/TarefasApiTests.cs` | 24 | Integração (API real + SQLite temporário) | PR #3 (S05) |
| `src/api/tarefas.test.js` | 21 | Unitário (`fetch` simulado) | Já existia |
| `src/components/TarefaForm.test.jsx` | 4 | Componente | Já existia |
| `src/App.test.jsx` | 2 | Componente | Já existia |
| `src/components/TarefaCard.test.jsx` | 16 | Componente | ⏳ PR do S29 |

## 4. Cobertura atual

### Backend (medido em 01/12/2026, `main` em `53429cc`)

| Escopo | Linhas | Branches |
|---|---|---|
| **Total** | **88,21%** (539/611) | **76,04%** (73/96) |
| `TaskFlow.API` | 79,8% | 100% |
| `TaskFlow.Aplicacao` | 91,0% | 67,6% |
| `TaskFlow.Dominio` | 86,5% | 72,5% |
| `TaskFlow.Repositorio` | 98,8% | 83,3% |

**Exclusão do código gerado.** A medição não conta o arquivo `OpenApiXmlCommentSupport.generated.cs`, que o pacote de OpenAPI gera na pasta `obj/` e que não foi escrito pela equipe. A configuração está em [`taskflow-backend/coverlet.runsettings`](../taskflow-backend/coverlet.runsettings), e a decisão foi tomada no PR [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3). Contando esse arquivo, o total seria **54,60%** (539/987). A comparação dos dois relatórios confirmou que nenhum outro arquivo foi excluído.

Os números acima são o resumo do coverlet, que soma as linhas por classe; as classes que o compilador cria para métodos `async` repetem algumas linhas. Contando cada linha uma vez só, o total é 89,7% (338/377).

### Frontend (medido em 01/12/2026, `main` em `53429cc`)

| Arquivo | Statements | Branches | Funções | Linhas |
|---|---|---|---|---|
| **Total** | **43,15%** | **31,9%** | **34,04%** | **41,93%** |
| `src/App.jsx` | 34,8% | 30,3% | 29,31% | 35,62% |
| `src/api/tarefas.js` | 100% | 100% | 100% | 100% |
| `src/components/TarefaForm.jsx` | 100% | 100% | 100% | 100% |
| `src/components/TarefaCard.jsx` | 8,33% | 0% | 0% | 8,88% |

A cobertura de linhas aparece menor que no baseline (45,77%) porque a formatação com Prettier (PR #1) quebrou linhas longas: o total passou de 225 para 248 linhas. A cobertura de statements continua igual (43,15%), ou seja, o código coberto é o mesmo.

### Frontend ao final do plano (⏳ projeção medida localmente)

Com os PRs do S27, do S25 e do S29 aplicados juntos no código local, a medição deu **56,37% de linhas** e 55,67% de statements. O `TarefaCard.jsx` passou para 92,85%. **Substituir pelos números reais depois dos merges.**

| Situação | Linhas |
|---|---|
| Baseline (Entrega 01) | 45,77% |
| Depois da formatação (PR #1) | 41,93% |
| Com S27 (remove linhas duplicadas cobertas) | 40,49% |
| Com S27, S25 e S29 | **56,37%** ✅ acima de 55% |

## 5. Relação entre testes e refatorações

| Refatoração | Testes que protegem | Rodaram antes e depois? |
|---|---|---|
| S01 – Extract Method (PR #2) | 12 testes de `TarefaAplicTransicoesTests` | Sim: 12/12 antes e depois |
| S05 – Remove Middle Man (PR #3) | 24 testes de `TarefasApiTests` + os 12 do S01 | Sim: 36/36 antes e depois |
| S27 – Extract Method | 21 testes de `tarefas.test.js` | ⏳ previsto: 27/27 antes e depois |
| S08 – Extract Superclass | Testes de POST e PUT de `TarefasApiTests` | ⏳ previsto: 36/36 antes e depois |
| S25 – Replace Magic Number | `App.test.jsx`; valores idênticos aos originais | ⏳ previsto: 27/27 antes e depois |
| S29 – Consolidate Duplicate Conditional Fragments | 16 testes de `TarefaCard.test.jsx`, commitados antes da refatoração | ⏳ previsto: 43/43 antes e depois |

Em todos os PRs, o primeiro commit traz os testes (`test:`) e o segundo a refatoração (`refactor:`), quando há testes novos. Assim o histórico mostra que o teste veio antes da mudança.

## 6. O que não está coberto e por quê

| Parte | Cobertura | Justificativa |
|---|---|---|
| `src/App.jsx` (arrastar e soltar, posições, `localStorage`, painel de notificações) | 35,62% | Arrastar e soltar em jsdom gera testes frágeis. O S21 (God Component) não foi refatorado, e testar tudo isso só faria sentido junto com essa refatoração |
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
- ⏳ Testes do `TarefaCard`: acrescentar o link do PR do S29

## Roteiro de 1 minuto

"No início, o backend tinha zero testes e o frontend 45,77% de cobertura de linhas. A meta da equipe foi 55% em cada stack. No backend criamos 36 testes com xUnit: 12 unitários, com dublês escritos à mão, e 24 de integração, que sobem a API de verdade. A cobertura chegou a 88%, sem contar o código que o compilador gera. No frontend, o PR do S29 acrescenta 16 testes do cartão de tarefa e leva a cobertura de 42% para cerca de 56%. Todas as refatorações foram feitas com testes rodando antes e depois, e os testes entraram num commit separado, antes da mudança."
