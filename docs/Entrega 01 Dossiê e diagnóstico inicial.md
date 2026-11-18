# Entrega 01 — Dossiê e Diagnóstico Inicial

**Projeto:** TaskFlow — gerenciador de tarefas acadêmicas
**Repositório público:** https://github.com/EuniceCorreia/TaskFlow-Trabalho
**Data do diagnóstico:** 17/11/2026

---

## 1. Integrantes

- Eunice Correia
- Maria Laura
- Vitoria Viana

---

## 2. Descrição do software

### 2.1 Domínio
Organização de tarefas acadêmicas. O estudante cadastra tarefas (título, descrição, disciplina, prioridade e data de entrega), acompanha o ciclo de vida delas e recebe avisos sobre prazos. O quadro funciona como um mural de *sticky notes* que podem ser arrastados e coloridos.

### 2.2 Principais funcionalidades
- CRUD de tarefas (`GET/POST/PUT/DELETE /api/tarefas`).
- Ciclo de vida com máquina de estados **Pendente → Pausada → Concluída** e reabertura (`PATCH /{id}/pausar|retomar|concluir|reabrir`), implementado com o padrão **State**.
- Filtro por status e ordenação/filtragem por data, prioridade, título, apenas atrasadas e apenas concluídas (**Strategy** + **Factory Method**).
- Regras de negócio: título único por disciplina, limites de tamanho, prioridade válida, data obrigatória.
- Notificações de eventos (criada, pausada, concluída, próxima do vencimento, atrasada) para log, "tela" e e-mail simulado (**Observer**).
- Camada **Facade** entre o controller e a aplicação.
- Frontend com mural arrastável, paleta de cores por cartão (persistidas em `localStorage`), contadores e painel de notificações.
- Pipeline DevSecOps (build, ESLint, Vitest, SonarQube Cloud, Trivy, push no Docker Hub e deploy em kind).

### 2.3 Stack

| Camada | Tecnologias |
|---|---|
| Backend | C# / .NET 10, ASP.NET Core Web API, Entity Framework Core 10 + SQLite, Swashbuckle (Swagger) |
| Arquitetura backend | 4 projetos: `TaskFlow.API`, `TaskFlow.Aplicacao`, `TaskFlow.Dominio`, `TaskFlow.Repositorio` |
| Frontend | React 19, Vite 8, JavaScript (JSX), CSS puro |
| Qualidade (já existente) | ESLint 10 (react-hooks, react-refresh), Vitest 4 + Testing Library + coverage-v8, SonarQube Cloud (somente frontend) |
| Infra / DevOps | Docker multi-stage, nginx, Kubernetes (kind), GitHub Actions, Trivy, Docker Hub |

---

## 3. Contagem de linhas (cloc)

Comando (conta apenas os arquivos versionados no git, sem `node_modules`, `.vs`, `bin`, `obj` ou `coverage`):

```bash
cloc --vcs=git --not-match-f=package-lock.json
```

Saída (cloc v2.10, commit `54949a7`):

```
github.com/AlDanial/cloc v 2.10  T=1.06 s (73.5 files/s, 4486.3 lines/s)
------------------------------------------------------------------------------------
Language                          files          blank        comment           code
------------------------------------------------------------------------------------
C#                                   42            232              1           1150
JSX                                   6             97              2            693
Markdown                              3            253              0            640
CSS                                   1             81             10            560
YAML                                  7             36             17            403
JavaScript                            4             32              1            209
Visual Studio Solution                1              1              1             87
JSON                                  4              0              0             79
MSBuild script                        4             14              0             49
Dockerfile                            2             16              9             35
SVG                                   2              0              0             25
HTML                                  1              0              0             13
Properties                            1              2              2             12
------------------------------------------------------------------------------------
SUM:                                 78            764             43           3955
------------------------------------------------------------------------------------
```

Recorte por módulo:

| Módulo | Linguagens | Código |
|---|---|---|
| Backend | C# (42 arquivos), solução, `.csproj` e JSON de configuração | 1.331 |
| Frontend | JSX, JavaScript, CSS, HTML, SVG, `package.json` | 1.534 |
| Infra / DevOps | YAML (CI e k8s), Dockerfiles, Sonar | 450 |
| Documentação | Markdown | 640 |
| **Total** | | **3.955** |

Código de aplicação (C# + JSX + JavaScript + CSS): **2.612 linhas**. A saída original está em `baseline/cloc.txt`.

---

## 4. Baseline medido

### 4.1 Testes e cobertura

**Frontend:** `npm run test:coverage` (Vitest 4.1.12, coverage v8). Os **27 testes passaram** em 3 arquivos (21 em `api/tarefas.test.js`, 4 em `components/TarefaForm.test.jsx` e 2 em `App.test.jsx`).

```
File             | % Stmts | % Branch | % Funcs | % Lines | Uncovered Line #s
-----------------|---------|----------|---------|---------|---------------------
All files        |   43.15 |     31.9 |   34.04 |   45.77 |
 src             |    34.8 |     30.3 |   29.31 |      40 |
  App.jsx        |    34.8 |     30.3 |   29.31 |      40 | ...,330-338,350-398
 src/api         |     100 |      100 |     100 |     100 |
  tarefas.js     |     100 |      100 |     100 |     100 |
 src/components  |   26.66 |    10.95 |   22.22 |   26.92 |
  TarefaCard.jsx |    8.33 |        0 |       0 |    9.52 | 39-167
  TarefaForm.jsx |     100 |      100 |     100 |     100 |
```

**Backend:** não existe projeto de testes, então são **0 testes e 0% de cobertura**.

| Resumo | Backend | Frontend |
|---|---|---|
| Casos de teste | 0 | 27 (todos passando) |
| Cobertura de linhas | 0% | **45,77%** |
| Cobertura de branches | 0% | **31,9%** |
| Pior arquivo | todos | `TarefaCard.jsx`: 9,52% de linhas e 0% de branches |

Evidência: `baseline/cobertura-frontend.txt`.

### 4.2 Avisos do linter / compilador

| Ferramenta | Resultado no baseline |
|---|---|
| ESLint (frontend, config atual) | **0 erros e 0 avisos** (`npm run lint`; evidência em `baseline/eslint.txt`) |
| Compilador C# (`dotnet build`, SDK 10.0.402) | **10 avisos e 0 erros**, sendo: **6 × CS8618** (propriedades `Titulo`, `Descricao` e `Disciplina` não anuláveis e não inicializadas em `TarefaCriarDto.cs:7-9` e `TarefaAtualizarDto.cs:7-9`) e **4 × NU1903**, que são 2 avisos únicos repetidos no restore e no build (pacote `SQLitePCLRaw.lib.e_sqlite3` 2.1.11 com vulnerabilidade **alta**, GHSA-2m69-gcr7-jv3q, trazido pelo EF Core Sqlite em `TaskFlow.Repositorio` e `TaskFlow.API`). Evidência em `baseline/build-backend.txt` |
| Analisadores .NET (`AnalysisLevel=latest-recommended`, `EnforceCodeStyleInBuild=true`, sem alterar arquivos) | **28 avisos e 0 erros**: os 10 do build normal mais **18 novos de qualidade de código**, detalhados na tabela abaixo. Evidência em `baseline/analisadores-backend.txt` |
| Configuração de estilo | Não há `.editorconfig`, `AnalysisLevel` nem `TreatWarningsAsErrors` no repositório |
| `npm audit` (dependências do frontend) | **10 vulnerabilidades: 3 moderadas e 7 altas** (`minimatch` via ESLint; `picomatch` via Vite/Vitest/tinyglobby). Todas em dependências de desenvolvimento/build, que não vão para a imagem final do nginx. Evidência em `baseline/npm-audit.txt` |
| SonarQube Cloud | Analisa **apenas o frontend** (projeto `EuniceCorreia_TaskFlow-Trabalho`). O backend C# fica fora do Quality Gate |

**Detalhe dos 18 avisos novos dos analisadores .NET:**

| Regra | Qtd. | Onde | Relação com o catálogo |
|---|---|---|---|
| CA1304 (`ToUpper()` sem cultura) | 4 | `RepTarefa.cs:59,60,64,65` | S15 |
| CA1311 (especificar cultura) | 4 | `RepTarefa.cs:59,60,64,65` | S15 |
| CA1862 (usar `StringComparison` em vez de `ToUpper`) | 2 | `RepTarefa.cs:64,65` | S15 |
| CA1848 (usar `LoggerMessage`) | 4 | `LogSistemaObservador.cs:18`, `EmailObservador.cs:28`, `NotificacaoTelaObservador.cs:28`, `TratamentoExcecoesMiddleware.cs:32` | desempenho de log |
| CA1873 (argumento de log caro) | 3 | `LogSistemaObservador.cs:18`, `EmailObservador.cs:28`, `NotificacaoTelaObservador.cs:28` | desempenho de log |
| CA1822 (membro pode ser `static`) | 1 | `ServTarefa.cs:41` (`ValidarDados`) | S10 |
| **Total** | **18** | | |

| Resumo dos avisos do backend | Qtd. |
|---|---|
| CS8618 (nulidade nos DTOs) | 6 |
| NU1903 (pacote vulnerável, 2 únicos × restore/build) | 4 |
| Analisadores de qualidade (CA) | 18 |
| **Total com analisadores** | **28** |

### 4.3 Complexidade

**Frontend:** complexidade ciclomática de cada função, medida com a regra `complexity` do ESLint (`npx eslint src --rule "complexity: [warn, 0]"`). O limite 0 faz o ESLint listar todas as funções, então os 129 *warnings* desse comando não são avisos reais de lint. Evidência em `baseline/complexidade-frontend.txt`.

| Arquivo (sem testes) | Funções | Soma | Máxima | Média |
|---|---|---|---|---|
| `src/App.jsx` | 58 | 102 | 6 (`App`) | 1,76 |
| `src/components/TarefaCard.jsx` | 21 | 56 | **32 (`TarefaCard`)** | 2,67 |
| `src/api/tarefas.js` | 9 | 22 | 5 (`listar`) | 2,44 |
| `src/components/TarefaForm.jsx` | 6 | 10 | 3 (`TarefaForm`) | 1,67 |
| **Total** | **94** | **190** | **32** | **2,02** |

Destaques:
- **`TarefaCard`, com complexidade 32**, é a única função acima de 10 (limite usual). Isso vem dos ternários de classe, dos blocos condicionais por status e da lógica de datas dentro do JSX (S29, S31, S33).
- `App` aparece com só 6 porque a complexidade está espalhada em **58 funções internas** (handlers, efeitos, callbacks), com soma 102. É o *God Component* do S21: o problema é o tamanho e a quantidade de responsabilidades, não um único método complexo.
- As funções com valor ≥ 5 são `calcularPosicaoLivre` (5), o efeito de posicionamento em `App.jsx:142` (5) e `listar` (5).

**Backend:** não há ferramenta de complexidade configurada. A medição será feita no PR 0 com `SonarAnalyzer.CSharp` (*Cognitive Complexity*) ou com `Microsoft.CodeAnalysis.Metrics`. Pela leitura do código, os pontos de maior complexidade são `TarefaAplic` (`AplicTarefa.cs`), `TarefaRep.ListarAsync` e `TarefaServ.ValidarDados` (7 `if` em sequência).

---

## 5. Versão original

| Item | Valor |
|---|---|
| Branch de desenvolvimento | `main` |
| Commit original | `54949a74a1224457b7df670c20888f5e17b420fb` (`54949a7`, 02/11/2026) |
| Mensagem | "Corrige gates da pipeline: testes dos componentes e atualizacao de pacotes da imagem" |
| Tag | **`v0-original`** (criada e publicada) |
| Branch original | **`original`** (criada e publicada, aponta para `54949a7`) |

- Tag: https://github.com/EuniceCorreia/TaskFlow-Trabalho/tree/v0-original
- Branch: https://github.com/EuniceCorreia/TaskFlow-Trabalho/tree/original

Comandos usados:

```bash
git tag -a v0-original 54949a7 -m "Versao original antes da refatoracao"
git branch original 54949a7
git push origin v0-original original
```

Toda refatoração parte de `main` e chega por PR. A branch `original` nunca recebe commits.

---

## 6. Catálogo inicial de smells

Impacto: **A** = alto (afeta correção, manutenção ou testabilidade de forma relevante), **M** = médio, **B** = baixo.
Caminhos do backend relativos a `taskflow-backend/`; do frontend, a `taskflow-frontend/`.

### 6.1 Backend (.NET)

| ID | Smell | Categoria | Arquivo:linha | Impacto |
|---|---|---|---|---|
| S01 | **Duplicated Code**: `PausarAsync`, `RetomarAsync`, `ConcluirAsync` e `ReabrirAsync` repetem obter → checar null → transicionar → salvar → notificar | Dispensables | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:106-168` | A |
| S02 | **Side effect em consulta** (viola CQS): `ListarAsync` dispara notificações de vencimento a cada GET, e o frontend chama a listagem várias vezes | Change Preventers / Couplers | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:42-45` | A |
| S03 | **Notificação inconsistente**: Retomar, Reabrir, Atualizar e Excluir não notificam, enquanto Pausar e Concluir notificam | Change Preventers (Shotgun Surgery) | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:118,150` | M |
| S04 | **Magic Number**: janela de "próxima do vencimento" fixa em `2` dias | Dispensables | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:177` | B |
| S05 | **Middle Man**: a Facade só repassa chamadas para `ITarefaAplic` | Couplers | `TaskFlow.API/Facade/TarefaFacade.cs:16-39` | M |
| S06 | **Primitive Obsession**: transições passadas como `string` mágica (`"pausar"`, …) e resolvidas por `switch` que lança `ArgumentException` (vira HTTP 500) | Object-Orientation Abusers | `TaskFlow.API/Facade/TarefaFacade.cs:41-51`; `TaskFlow.API/Controllers/TarefasController.cs:67,74,81,88` | M |
| S07 | **Long Parameter List / Data Clumps**: (titulo, descricao, disciplina, prioridade, dataEntrega) repetidos em serviço, entidade e validação | Bloaters | `TaskFlow.Dominio/Tarefa/ServTarefa.cs:17,29,41`; `TaskFlow.Dominio/Tarefa/Tarefa.cs:24,35` | A |
| S08 | **Duplicated Code (DTOs)**: `TarefaCriarDto` e `TarefaAtualizarDto` são idênticos | Dispensables | `TaskFlow.Aplicacao/DTOs/TarefaCriarDto.cs:5-12`; `TaskFlow.Aplicacao/DTOs/TarefaAtualizarDto.cs:5-12` | B |
| S09 | **Bug latente / Null handling**: `descricao.Trim()` sem checagem de null. Um JSON sem `descricao` gera `NullReferenceException` (HTTP 500); os DTOs geram avisos CS8618 | Bloaters (validação) | `TaskFlow.Dominio/Tarefa/ServTarefa.cs:53`; `TaskFlow.Dominio/Tarefa/Tarefa.cs:27` | A |
| S10 | **Feature Envy / Anemic validation**: a validação de invariantes da `Tarefa` fica no serviço (`ValidarDados`, público), e a entidade pode ser criada inválida | Couplers | `TaskFlow.Dominio/Tarefa/ServTarefa.cs:41-77` | M |
| S11 | **Lazy Class**: `TarefaServ.Pausar/Retomar/Concluir/Reabrir` só delegam para a entidade | Dispensables | `TaskFlow.Dominio/Tarefa/ServTarefa.cs:79-85` | B |
| S12 | **State pattern incompleto**: o estado é recriado por `switch` sobre o enum a cada chamada, e as 4 transições repetem o mesmo corpo | Object-Orientation Abusers (Switch Statements) | `TaskFlow.Dominio/Tarefa/Tarefa.cs:45-78` | M |
| S13 | **Switch Statements / Parallel switches**: três `switch` sobre `EnumOrdenacaoTarefa` (factory estática e duas factories concretas) para escolher uma strategy | Object-Orientation Abusers | `TaskFlow.Dominio/Filtros/FiltroTarefaFactory.cs:11-19`; `OrdenacaoFactory.cs:16-22`; `FiltragemFactory.cs:16-21` | M |
| S14 | **Duplicated Code**: `switch` com um braço por status em vez de `Where(t => t.Status == status)` | Dispensables | `TaskFlow.Repositorio/Rep/RepTarefa.cs:26-32` | B |
| S15 | **Comparação com `ToUpper()`** em consulta (sensível à cultura e impede uso de índice) | Bloaters / desempenho | `TaskFlow.Repositorio/Rep/RepTarefa.cs:59-66` | B |
| S16 | **Speculative Generality**: `Registrar`/`Remover` do gerenciador nunca são chamados | Dispensables | `TaskFlow.Aplicacao/Observadores/GerenciadorNotificacoes.cs:15-17` | B |
| S17 | **Hardcoded value**: destinatário de e-mail fixo | Dispensables | `TaskFlow.Aplicacao/Observadores/EmailObservador.cs:28` | B |
| S18 | **Inconsistent Names**: arquivo ≠ classe (`AplicTarefa.cs`→`TarefaAplic`, `IAplicTarefa.cs`→`ITarefaAplic`, `RepTarefa.cs`→`TarefaRep`, `ServTarefa.cs`→`TarefaServ`); namespace `Dominio.Classe` na pasta `Tarefa`; mistura de namespace em bloco e *file-scoped* | Naming / Organização | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:10-12`; `TaskFlow.Dominio/Tarefa/Tarefa.cs:3`; `TaskFlow.Dominio/Tarefa/ServTarefa.cs:6` | M |
| S19 | **Configuração no `Program.cs`**: CORS `AllowAnyOrigin`, `EnsureCreated` em vez de migrations, `UseHttpsRedirection` em container só HTTP | Configuração / Segurança | `TaskFlow.API/Program.cs:47-56,68,72-76` | M |
| S20 | **Artefato versionado**: banco `taskflow.db` commitado | Higiene do repositório | `TaskFlow.API/taskflow.db` | B |

### 6.2 Frontend (React)

| ID | Smell | Categoria | Arquivo:linha | Impacto |
|---|---|---|---|---|
| S21 | **God Component / Large Class**: `App` concentra 11 estados, 4 refs, CRUD, layout, drag-and-drop, persistência e notificações | Bloaters | `src/App.jsx:94-405` (estados em `95-109`) | A |
| S22 | **Duplicated Code**: 4 handlers de transição de uma linha idênticos | Dispensables | `src/App.jsx:226-240` | M |
| S23 | **Duplicated Code**: leitura/gravação de `localStorage` duplicada para posições e cores | Dispensables | `src/App.jsx:35-57` | B |
| S24 | **Duplicated Code**: cálculo de colunas repetido | Dispensables | `src/App.jsx:60,78` | B |
| S25 | **Magic Numbers**: `500` tentativas, polling de `8000` ms, limite de `6` notificações, `420` px | Dispensables | `src/App.jsx:81,131,138,288` | B |
| S26 | **Dead Code / Feature quebrada**: polling de `/api/notificacoes`, endpoint que **não existe** no backend (gera 404 a cada 8 s, e o painel nunca exibe nada) | Dispensables | `src/api/tarefas.js:13-21`; `src/App.jsx:125-140` | A |
| S27 | **Duplicated Code**: padrão `fetch` + `if (!res.ok) throw` repetido 8 vezes | Dispensables | `src/api/tarefas.js:23-70` | M |
| S28 | **Long Parameter List**: `TarefaCard` recebe 12 props, 6 delas callbacks de ação | Bloaters | `src/components/TarefaCard.jsx:25-38`; `src/App.jsx:365-379` | M |
| S29 | **Duplicated Code**: blocos de botões de Pendente e Pausada quase idênticos | Dispensables | `src/components/TarefaCard.jsx:130-161` | M |
| S30 | **Dead Code**: `STATUS_MAP` numérico, sendo que a API serializa enums como string (`JsonStringEnumConverter`) | Dispensables | `src/components/TarefaCard.jsx:23,61` | B |
| S31 | **Duplicated Code / Lógica de domínio na view**: regra de vencimento recalculada no componente (já existe no backend); conversão `'Media'→'Média'` repetida | Couplers / Dispensables | `src/components/TarefaCard.jsx:55-64,85`; `src/components/TarefaForm.jsx:76` | M |
| S32 | **Inconsistência front/back**: opção `ApenasConcluidas` existe na API e não aparece no seletor | Change Preventers | `src/App.jsx:19-25` | B |
| S33 | **Long expression**: `className` montado com 4 ternários em template string | Bloaters | `src/components/TarefaCard.jsx:68,123` | B |
| S34 | **Estado obsoleto**: `setForm({...form, ...})` sem *functional update* | Boas práticas React | `src/components/TarefaForm.jsx:28` | B |
| S35 | **Inline styles / `confirm()` bloqueante** | Boas práticas de UI | `src/App.jsx:243,358,360` | B |

**Resumo:** 35 smells (20 no backend e 15 no frontend). Alto impacto: S01, S02, S07, S09, S21, S26.

---

## 7. Plano de refatoração

### 7.1 Princípios
1. **Testes antes da refatoração**: nenhum trecho é alterado sem um teste de caracterização que fixe o comportamento atual.
2. **Passos pequenos**: um tipo de técnica por PR, cada PR verde no CI.
3. **Sem mudança de contrato HTTP**: rotas, payloads e códigos de status continuam iguais, exceto onde a correção de bug for documentada (S09, S26).

### 7.2 Ordem de execução e PRs previstos

| PR | Título | Smells | Técnicas do catálogo (Fowler) | Pré-requisito |
|---|---|---|---|---|
| **PR 0** | Infra de qualidade: `.editorconfig`, analisadores .NET, Prettier, Husky, job de backend no CI, baseline oficial | — | — | — |
| **PR 1** | Testes de caracterização do backend (xUnit): estados, strategies, `TarefaServ`, `TarefaAplic` com dublês, API com `WebApplicationFactory` | — | — | PR 0 |
| **PR 2** | Testes de `TarefaCard` e ampliação de `App` | — | — | PR 0 |
| **PR 3** | Nomes e organização do backend | S18, S20 | *Rename Class/File*, *Move Class*, *Change Namespace* | PR 1 |
| **PR 4** | Objeto de parâmetros e DTO único | S07, S08 | *Introduce Parameter Object*, *Preserve Whole Object*, *Remove Duplicate Class* | PR 3 |
| **PR 5** | Invariantes na entidade e tratamento de null | S09, S10, S11 | *Move Function*, *Encapsulate Record*, *Inline Function*, *Introduce Assertion* | PR 4 |
| **PR 6** | Transições sem duplicação | S01, S03, S06, S12 | *Extract Function*, *Parameterize Function*, *Replace Primitive with Object* (enum de ação), *Replace Conditional with Polymorphism* | PR 5 |
| **PR 7** | Remover o Middle Man e separar consulta de efeito colateral | S02, S04, S05 | *Remove Middle Man*, *Separate Query from Modifier*, *Replace Magic Literal* | PR 6 |
| **PR 8** | Strategies, repositório e observadores | S13, S14, S15, S16, S17 | *Replace Conditional with Polymorphism*/dicionário de strategies, *Consolidate Conditional Expression*, *Remove Dead Code*, *Extract Variable* (config) | PR 6 |
| **PR 9** | Cliente HTTP do frontend | S26, S27, S30 | *Extract Function* (`request`), *Remove Dead Code* | PR 2 |
| **PR 10** | Quebra do `App.jsx` | S21, S22, S23, S24, S25 | *Extract Function* → hooks `useTarefas`, `useMuralLayout`, `useLocalStorage`; *Extract Component*; *Replace Magic Literal* | PR 9 |
| **PR 11** | `TarefaCard` e formulário | S28, S29, S31, S33, S34, S32 | *Introduce Parameter Object* (objeto `acoes`), *Extract Component* (`AcoesTarefa`), *Consolidate Duplicate Conditional Fragments*, *Extract Function* (`formatarPrioridade`) | PR 10 |
| **PR 12** | Configuração e fechamento | S19, S35 | *Extract Function*/métodos de extensão de DI, *Replace Magic Literal* (origens CORS); relatório final com métricas antes × depois | todos |

Os PRs 3 a 8 (backend) e 9 a 11 (frontend) podem andar em paralelo depois dos PRs 1 e 2.

### 7.3 Critério de aceite de cada PR
- CI verde (lint, build, testes, Quality Gate).
- Cobertura não diminui (gate no Sonar de *new code* ≥ 80%).
- Descrição do PR com: smells tratados (IDs), técnica aplicada, métricas antes/depois do arquivo e uso de IA (seção 8).

### 7.4 Metas ao final

| Métrica | Baseline | Meta |
|---|---|---|
| Cobertura backend | 0% | ≥ 80% em Domínio e Aplicação |
| Cobertura frontend (linhas) | 45,77% | ≥ 80% global |
| Avisos de compilador .NET | 10 (6 CS8618 + 4 NU1903) | 0 |
| Avisos dos analisadores .NET (CA) | 18 | 0 |
| Erros/avisos ESLint (com as novas regras de `complexity`, `max-lines`, `max-params`) | 0 / 0 na config atual | 0 / 0 com as novas regras |
| Vulnerabilidades `npm audit` | 10 (3 moderadas, 7 altas) | 0 altas |
| Maior arquivo do frontend | 405 LOC (`App.jsx`) | < 150 LOC |
| Complexidade máxima de função (frontend) | 32 (`TarefaCard`) | ≤ 10 |
| Smells de impacto alto abertos | 6 | 0 |

---

## 8. Ferramentas

| Finalidade | Backend (.NET) | Frontend (React) |
|---|---|---|
| **Linter / análise estática** | Roslyn analyzers (`AnalysisLevel=latest-recommended`, `EnforceCodeStyleInBuild`), `SonarAnalyzer.CSharp` | ESLint 10 (config atual + regras `complexity`, `max-lines`, `max-params`) |
| **Formatador** | `dotnet format` + `.editorconfig` | Prettier + `eslint-config-prettier` |
| **Framework de testes** | xUnit, NSubstitute (dublês), `Microsoft.AspNetCore.Mvc.Testing` + SQLite em memória | Vitest 4 + Testing Library + jsdom (já existentes) |
| **Cobertura** | coverlet (`XPlat Code Coverage`) + ReportGenerator | `@vitest/coverage-v8` (lcov) |
| **Qualidade contínua** | SonarQube Cloud, estendido ao backend | SonarQube Cloud (já existente) |
| **CI** | GitHub Actions: novo job `backend-quality` (`dotnet format --verify-no-changes`, build com warnings como erro, `dotnet test` com cobertura) somado à pipeline `devsecops.yml` existente | GitHub Actions (job `sonar` existente) |
| **Hooks** | Husky + lint-staged na raiz: `pre-commit` roda `dotnet format` nos `.cs` alterados e `eslint --fix`/`prettier` nos `.js/.jsx`; `commit-msg` com Conventional Commits (commitlint) | idem |
| **Proteção de branch** | `main` protegida: PR obrigatório, 1 aprovação, checks obrigatórios | idem |
| **Modelos de IA** | Claude (Anthropic, Opus 5.5): sugestão de smells, rascunho de testes de caracterização e revisão de PRs | idem |

**Política de uso de IA:** toda sugestão é revisada por um integrante antes do commit. Nenhum código gerado entra sem teste. Cada PR informa em uma seção "Uso de IA" o que foi sugerido, o que foi aceito e o que foi descartado.

---

## 9. Riscos, limitações e fora de escopo

### 9.1 Riscos

| Risco | Prob. | Impacto | Mitigação |
|---|---|---|---|
| Backend sem nenhum teste: refatorar pode quebrar comportamento sem ninguém perceber | Alta | Alto | PR 1 obrigatório antes de qualquer refatoração no backend |
| Lógica dependente de `DateTime.UtcNow` (vencimento, atrasadas) é difícil de testar | Alta | Médio | Introduzir `TimeProvider` (.NET 8+) via injeção, sem mudar o comportamento |
| Drag-and-drop e `localStorage` têm testes frágeis em jsdom | Média | Médio | Extrair a lógica pura (posições, colisão) para funções testáveis e testar a interação só de forma superficial |
| Conflitos de merge em `App.jsx` com vários integrantes | Média | Médio | PR 10 feito por uma pessoa só; demais PRs de frontend depois dele |
| Mudanças quebrarem a pipeline DevSecOps (Trivy, deploy kind) | Baixa | Alto | Não alterar Dockerfiles e manifests; o job de deploy continua igual |
| Corrigir S02/S26 muda o comportamento observável (notificações) | Média | Baixo | Documentar como correção de bug no PR, com teste antes/depois |

### 9.2 Limitações
- Banco SQLite com 1 réplica: não há como testar concorrência real.
- Notificações são apenas log, sem e-mail ou push real.
- Não há autenticação nem multiusuário. As tarefas são globais.
- O deploy depende de um *self-hosted runner* Windows de um integrante.

### 9.3 O que **não** será refatorado
- **Infraestrutura DevSecOps** (`.github/workflows/devsecops.yml`, Dockerfiles, `k8s/`, `kind-config.yaml`, `nginx.conf`): produto de outra disciplina e já validado. Só será **adicionado** o job de qualidade do backend.
- **`src/index.css`** (560 linhas): estilo visual fora do foco de code smells; apenas formatação automática.
- **Troca de tecnologia** (outro banco, TypeScript, gerenciador de estado, biblioteca de drag-and-drop): fora do escopo de refatoração.
- **Novas funcionalidades**: o endpoint de notificações (S26) será resolvido removendo o código morto do frontend, não criando a feature, a menos que o professor oriente o contrário.
- **Atualização de dependências vulneráveis** (`SQLitePCLRaw.lib.e_sqlite3`, NU1903; as 10 do `npm audit`): é manutenção de segurança, não refatoração. Fica registrado no baseline e é tratado à parte, num PR separado e identificado como tal, se o grupo decidir.
- **Migrations do EF Core** (S19, `EnsureCreated`): só registrado como dívida, porque a mudança afeta o volume persistente do cluster.

---

## 10. Adequação do escopo (para aprovação)

| Critério | Situação |
|---|---|
| Repositório público | ✅ https://github.com/EuniceCorreia/TaskFlow-Trabalho |
| Tamanho | 2.612 linhas de código de aplicação (1.150 C# + 902 JS/JSX + 560 CSS), 3.955 no total (cloc) |
| Diversidade | Duas linguagens e duas stacks (C#/.NET e JavaScript/React), arquitetura em camadas |
| Smells reais e rastreáveis | 35 catalogados com arquivo:linha, 6 de impacto alto |
| Base de testes e CI | CI já existente (GitHub Actions + Sonar); frontend com 27 testes e 45,77% de cobertura de linhas; backend sem testes (lacuna que o trabalho vai cobrir) |
| Versão original identificável | commit `54949a7` → tag `v0-original` |
