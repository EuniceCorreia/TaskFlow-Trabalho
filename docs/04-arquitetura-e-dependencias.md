# 04 – Arquitetura e dependências

## 1. Organização em camadas

O backend é uma solução .NET com 4 projetos de produção e, a partir da Entrega 02, 1 projeto de testes:

| Projeto | Responsabilidade | Depende de |
|---|---|---|
| `TaskFlow.API` | Controllers, middleware de erros, injeção de dependências (`Program.cs`) | Aplicacao, Dominio, Repositorio |
| `TaskFlow.Aplicacao` | Casos de uso (`TarefaAplic`), DTOs, mapper, observadores | Dominio |
| `TaskFlow.Dominio` | Entidade `Tarefa`, estados (State), filtros (Strategy e Factory), regras (`TarefaServ`), interfaces | — |
| `TaskFlow.Repositorio` | EF Core + SQLite (`TarefaRep`, `TaskFlowDbContext`) | Dominio |
| `TaskFlow.Testes` (novo) | Testes unitários e de integração | Aplicacao, API |

O frontend tem um único ponto de entrada: `main.jsx` → `App.jsx`, que usa `api/tarefas.js`, `TarefaCard.jsx` e `TarefaForm.jsx`.

## 2. Diagramas

### 2.1 Backend antes (versão original)

```mermaid
flowchart LR
    subgraph API["TaskFlow.API"]
        C[TarefasController]
        F[TarefaFacade]
        IF[ITarefaFacade]
        P[Program.cs]
    end
    subgraph APL["TaskFlow.Aplicacao"]
        A[TarefaAplic]
        IA[ITarefaAplic]
        N[GerenciadorNotificacoes]
    end
    subgraph DOM["TaskFlow.Dominio"]
        S[TarefaServ]
        T[Tarefa + Estados]
        FL[Filtros / Factories]
        IR[ITarefaRep]
    end
    subgraph REP["TaskFlow.Repositorio"]
        R[TarefaRep]
        DB[(SQLite)]
    end

    C --> IF
    IF -.implementa.- F
    F --> IA
    IA -.implementa.- A
    A --> S
    A --> N
    A --> FL
    A --> IR
    S --> T
    R -.implementa.- IR
    R --> DB
    P --> F
    P --> A
    P --> R
```

### 2.2 Backend depois (Entrega 02)

```mermaid
flowchart LR
    subgraph API["TaskFlow.API"]
        C[TarefasController]
        P[Program.cs]
    end
    subgraph APL["TaskFlow.Aplicacao"]
        A["TarefaAplic<br/>(TransicionarAsync)"]
        IA[ITarefaAplic]
        N[GerenciadorNotificacoes]
    end
    subgraph DOM["TaskFlow.Dominio"]
        S[TarefaServ]
        T[Tarefa + Estados]
        FL[Filtros / Factories]
        IR[ITarefaRep]
    end
    subgraph REP["TaskFlow.Repositorio"]
        R[TarefaRep]
        DB[(SQLite)]
    end
    subgraph TST["TaskFlow.Testes"]
        TU[Testes unitários<br/>dublês]
        TI[Testes de integração<br/>WebApplicationFactory]
    end

    C --> IA
    IA -.implementa.- A
    A --> S
    A --> N
    A --> FL
    A --> IR
    S --> T
    R -.implementa.- IR
    R --> DB
    P --> A
    P --> R
    TU --> A
    TI --> C
```

**O que mudou:**
- **S05:** a `TarefaFacade` e a `ITarefaFacade` saíram (PR #3). O controller passou a falar direto com a `ITarefaAplic`.
- **S01:** dentro da `TarefaAplic`, as 4 transições passaram a usar o método `TransicionarAsync` (PR #2).
- **Testes:** o projeto `TaskFlow.Testes` é novo.
- **S08:** os DTOs `TarefaCriarDto` e `TarefaAtualizarDto` passaram a herdar da classe abstrata `TarefaDadosDto` (PR #5). A mudança é interna à pasta `DTOs` e não altera as dependências entre projetos.

### 2.3 Frontend (estrutura igual antes e depois)

```mermaid
flowchart TD
    M[main.jsx] --> APP[App.jsx]
    APP --> API[api/tarefas.js]
    APP --> CARD[components/TarefaCard.jsx]
    APP --> FORM[components/TarefaForm.jsx]
    API -->|fetch| BACK[(API /api/tarefas)]
```

As refatorações do frontend (S27 no PR #4, S25 no PR #6 e S29 no PR #7) mudaram o código **dentro** dos arquivos, não as dependências entre eles.

## 3. Direção das dependências e dependências circulares

- As dependências apontam **de fora para dentro**: API → Aplicação → Domínio, e Repositório → Domínio. O Domínio não depende de ninguém.
- O Repositório implementa a interface `ITarefaRep`, que é do Domínio (inversão de dependência). A Aplicação não conhece o Entity Framework.
- **Não há dependências circulares.** O grafo de referências entre projetos (lido dos `.csproj`) não tem ciclos. No frontend, os imports também formam uma árvore, sem ciclos.

## 4. Métricas de acoplamento

As métricas foram medidas a partir das `ProjectReference` dos arquivos `.csproj` (projetos de produção, sem o de testes):
- **Ca (fan-in):** quantos projetos dependem deste.
- **Ce (fan-out):** de quantos projetos este depende.
- **Instabilidade:** I = Ce / (Ca + Ce). Vai de 0 (estável) a 1 (instável).

| Projeto | Ca (fan-in) | Ce (fan-out) | Instabilidade |
|---|---|---|---|
| `TaskFlow.API` | 0 | 3 | 1,00 |
| `TaskFlow.Aplicacao` | 1 | 1 | 0,50 |
| `TaskFlow.Repositorio` | 1 | 1 | 0,50 |
| `TaskFlow.Dominio` | 3 | 0 | 0,00 |

As métricas por projeto **são iguais antes e depois**, porque as refatorações não mudaram as referências entre projetos. A distribuição está de acordo com o esperado: o Domínio é o mais estável e a API, a camada mais externa, a mais instável.

A mudança aparece **dentro** da API:

| Medida (TaskFlow.API) | Antes | Depois |
|---|---|---|
| Arquivos `.cs` | 6 | 4 |
| Saltos do controller até a aplicação | 2 (`TarefasController` → `TarefaFacade` → `TarefaAplic`) | 1 (`TarefasController` → `TarefaAplic`) |
| Registros de dependência no `Program.cs` | 5 serviços de tarefa | 4 |
| Strings mágicas de transição (`"pausar"` e outras) | 4 | 0 |

## 5. Injeção de dependências e testabilidade

- As dependências são registradas no `Program.cs` (`AddScoped`) e recebidas pelo construtor. Isso permitiu testar a `TarefaAplic` com **dublês escritos à mão** (`TarefaRepFalso` e `GerenciadorNotificacoesFalso`), sem banco e sem biblioteca de mocks.
- Para os testes de integração, a API ganhou `public partial class Program { }`. Com isso, a `WebApplicationFactory` sobe a API inteira com um **banco SQLite temporário** (`TaskFlowApiFactory`), sem tocar no `taskflow.db`.
- Sem a Facade, há uma camada a menos para preparar nos testes do controller.

## 6. Mudanças estruturais e o que ficou

| Mudança | PR | Situação |
|---|---|---|
| Remoção da Facade (padrão aplicado na disciplina de Design Patterns) | #3 | ✅ Feito. A Facade original continua na tag `v0-original`; o README e o dossiê ainda citam o padrão como parte da história do projeto |
| Projeto de testes `TaskFlow.Testes` | #2 e #3 | ✅ Feito |
| Classe base dos DTOs (`TarefaDadosDto`) | #5 | ✅ Feito |
| Divisão do `App.jsx` em hooks e componentes (S21) | — | Não feito: fora do escopo mínimo |
| Validação dentro da entidade (S10) e objeto de parâmetros (S07) | — | Não feito: risco médio ou alto |

## Evidências

- Remoção da Facade: [PR #3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3), commit `c5ad24e`
- `TransicionarAsync`: [PR #2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2), commit `ebf02ac`
- Classe base dos DTOs: [PR #5](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5), commit `15c8c51`
- Facade original: https://github.com/EuniceCorreia/TaskFlow-Trabalho/tree/v0-original/taskflow-backend/TaskFlow.API/Facade
- Referências entre projetos: arquivos `taskflow-backend/*/*.csproj`
- Revisão que pediu o registro da remoção da Facade na documentação: comentário da Maria no PR #3

## Roteiro de 1 minuto

"O backend tem quatro camadas: API, Aplicação, Domínio e Repositório. As dependências apontam para o Domínio, que não depende de ninguém, e não há ciclos. Medimos o acoplamento pelos `.csproj`: o Domínio tem instabilidade 0 e a API, 1, como esperado. A principal mudança estrutural foi remover a Facade, que só repassava chamadas. O controller passou a falar direto com a aplicação, de dois saltos para um, e a API caiu de 6 para 4 arquivos. Isso também facilitou os testes de integração, que sobem a API inteira com um banco temporário."
