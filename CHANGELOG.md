# Changelog

Todas as mudanças relevantes deste projeto são registradas neste arquivo.

O formato segue o [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/).
A versão original, antes da refatoração, é a tag [`v0-original`](https://github.com/EuniceCorreia/TaskFlow-Trabalho/tree/v0-original) (commit `54949a7`).

## [Não publicado]

### Adicionado

- `.editorconfig` na raiz com os padrões de formatação do projeto ([#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1)).
- Prettier e `eslint-config-prettier` no frontend, com os scripts `format` e `format:check` ([#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1)).
- Husky na raiz com os hooks `pre-commit` (lint-staged: ESLint, Prettier e `dotnet format`) e `commit-msg` (commitlint) ([#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1)).
- commitlint com `@commitlint/config-conventional` para validar Conventional Commits ([#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1)).
- Workflow `quality.yml` no GitHub Actions com commitlint, lint, formatação e testes com cobertura do frontend, e formatação, build e testes do backend ([#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1)).
- Template de Pull Request em `.github/pull_request_template.md` ([#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1)).
- Este `CHANGELOG.md` ([#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1)).
- Projeto de testes `TaskFlow.Testes` (xUnit) com 12 testes de caracterização das transições do `TarefaAplic` ([#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2)).
- 24 testes de integração da rota `/api/tarefas` com `WebApplicationFactory` e SQLite temporário ([#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3)).
- `taskflow-backend/coverlet.runsettings`, que exclui da cobertura o código gerado pelo compilador na pasta `obj/` ([#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3)).
- Classe abstrata `TarefaDadosDto`, base de `TarefaCriarDto` e `TarefaAtualizarDto` ([#5](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5)).
- 16 testes de caracterização do componente `TarefaCard` ([#7](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7)).
- Documentação da Entrega 02 em `docs/`: índice e os documentos 01 a 06.

### Alterado

- Formatação automática do código existente (Prettier no frontend e `dotnet format whitespace` no backend), sem mudança de comportamento ([#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1)).
- **S01 (Extract Method):** `PausarAsync`, `RetomarAsync`, `ConcluirAsync` e `ReabrirAsync` do `TarefaAplic` passam a usar o método privado `TransicionarAsync`, sem mudança de comportamento ([#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2)).
- **S05 (Remove Middle Man):** o `TarefasController` passa a depender direto de `ITarefaAplic`, sem as strings de transição (o que elimina também o S06), sem mudança nas rotas, nos códigos HTTP e nas respostas ([#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3)).
- `Program.cs` ganha `public partial class Program { }` para os testes de integração ([#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3)).
- **S27 (Extract Method):** as funções de `src/api/tarefas.js` passam a usar `requisitar`, `opcoesJson` e `transicionar`, sem mudança nas chamadas ao `fetch` nem nas mensagens de erro ([#4](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/4)).
- **S08 (Extract Superclass):** `TarefaCriarDto` e `TarefaAtualizarDto` herdam os 5 campos de `TarefaDadosDto`, sem mudança no JSON aceito pela API ([#5](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5)).
- **S25 (Replace Magic Number with Symbolic Constant):** os números `500`, `8000`, `6` e `420` do `App.jsx` passam a ser as constantes `MAX_TENTATIVAS_POSICAO`, `INTERVALO_NOTIFICACOES_MS`, `MAX_NOTIFICACOES` e `ALTURA_MINIMA_PAINEL`, com os mesmos valores ([#6](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/6)).
- **S29 (Consolidate Duplicate Conditional Fragments):** os botões de Pendente e Pausada do `TarefaCard` ficam num bloco só, e só o primeiro botão muda (Pausar ou Retomar) ([#7](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7)).
- README atualizado com a Entrega 02.

### Removido

- Pipeline `devsecops.yml` (build Docker, SonarQube Cloud, Trivy, push no Docker Hub e deploy no kind), `sonar-project.properties` e `.trivyignore`. Eram da disciplina anterior e falhavam por motivos externos à refatoração (Quality Gate do Sonar e CVEs na imagem base do nginx). A versão original continua na tag `v0-original` ([#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1)).
- `TarefaFacade` e `ITarefaFacade`, que só repassavam chamadas (S05) ([#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3)).

## [0.0.0] - 2026-11-02

Versão original (`v0-original`), descrita no dossiê da Entrega 01.
