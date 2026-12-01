# 06 – Documentação

## 1. Documentos do repositório

| Documento | Conteúdo |
|---|---|
| [README.md](../README.md) | Visão geral do TaskFlow, integrantes, histórico das disciplinas, como executar |
| [CHANGELOG.md](../CHANGELOG.md) | Mudanças do projeto no padrão [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) |
| [docs/README.md](README.md) | Índice desta documentação |
| [Entrega 01 – Dossiê](Entrega%2001%20Dossi%C3%AA%20e%20diagn%C3%B3stico%20inicial.md) | Diagnóstico inicial (não alterado) |
| [`.github/pull_request_template.md`](../.github/pull_request_template.md) | Template usado em todos os PRs |

## 2. Instalação

### Pré-requisitos

| Programa | Versão usada |
|---|---|
| Git | 2.x |
| Node.js | 22 no CI (testado localmente também com versões mais novas) |
| .NET SDK | 10 |

### Passos

```bash
git clone https://github.com/EuniceCorreia/TaskFlow-Trabalho.git
cd TaskFlow-Trabalho
npm install                         # ferramentas da raiz e hooks do Git
npm ci --prefix taskflow-frontend   # dependências do frontend
dotnet restore taskflow-backend/TaskFlow.sln
```

O `npm install` na raiz ativa os hooks: a partir dele, todo commit passa pelo lint, pela formatação e pela validação da mensagem.

Para guias detalhados, há os passo a passo usados pelas integrantes, fora do repositório: PowerShell no Windows, e VS Code no Windows e no Mac.

## 3. Execução

### Aplicação

```bash
# Backend (API em http://localhost:5273, Swagger em /swagger)
dotnet run --project taskflow-backend/TaskFlow.API

# Frontend (em outro terminal; abre o navegador e usa a API pelo proxy /api)
npm run dev --prefix taskflow-frontend
```

### Testes e qualidade

| O que | Comando |
|---|---|
| Testes do backend com cobertura | `dotnet test taskflow-backend/TaskFlow.sln --collect:"XPlat Code Coverage"` |
| Formatação do backend | `dotnet format whitespace taskflow-backend/TaskFlow.sln --verify-no-changes` |
| Testes do frontend com cobertura | `npm run test:coverage --prefix taskflow-frontend` |
| Lint do frontend | `npm run lint --prefix taskflow-frontend` |
| Formatação do frontend | `npm run format:check --prefix taskflow-frontend` (para corrigir: `npm run format`) |

## 4. Licença

> ⏳ **Decisão pendente da equipe.** O repositório ainda não tem arquivo `LICENSE`. A licença não foi escolhida sem aprovação das três integrantes.

**Sugestão para avaliação:** **MIT**. É curta, permite que qualquer pessoa use e adapte o código desde que mantenha o aviso de autoria, e é a mais comum em projetos acadêmicos e de portfólio. Depois da aprovação, basta criar o arquivo `LICENSE` num PR `docs:` e atualizar esta seção.

## 5. Decisões de arquitetura e de processo

Decisões tomadas na Entrega 02, com o motivo de cada uma. Não foram escritos ADRs formais (atividade bônus); cada decisão está registrada no PR correspondente.

| Decisão | Motivo | Onde |
|---|---|---|
| Meta de cobertura de 55% por stack (o dossiê previa 80%) | Acima dos cerca de 50% pedidos pelo professor, e possível dentro do escopo mínimo | [02 – Cobertura](02-cobertura-de-testes.md) |
| Fazer o mínimo de PRs que atende aos requisitos (6 refatorações) e deixar os demais smells registrados | Escopo do trabalho; não corrigir o código todo | [01 – Smells](01-analise-de-smells.md), seção 5 |
| Não refatorar S02, S03, S09 e S19 | Corrigir mudaria o comportamento externo | [01 – Smells](01-analise-de-smells.md) |
| Trocar o S13 pelo S05 | O S13 era o mais difícil de explicar e acrescentaria classes | [01 – Smells](01-analise-de-smells.md) |
| Remover a Facade (S05) | Ela só repassava chamadas; a original continua na tag `v0-original` | PR [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3) |
| Formatar todo o código uma vez, num commit `style:` separado | Evitar que os PRs de refatoração misturem mudanças de formatação | PR [#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1), commit `b82be7c` |
| Remover a pipeline DevSecOps do CI | Sonar e Trivy falhavam por motivos externos à refatoração | PR [#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1), commit `fe0f776` |
| Excluir da cobertura o código gerado pelo compilador | O arquivo não foi escrito pela equipe e distorcia a medida (54,60% → 88,21%, os dois registrados) | PR [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3), commit `7a1084f` |
| Testes de integração com `WebApplicationFactory` em vez de testar o controller com mocks | Garantir que as rotas reais não mudaram ao tirar a Facade | PR [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3) |
| Dublês escritos à mão, sem biblioteca de mocks | Mais fáceis de explicar na apresentação (KISS) | PR [#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2) |

## Evidências

- README: [../README.md](../README.md)
- CHANGELOG: [../CHANGELOG.md](../CHANGELOG.md)
- PRs com as decisões: [#1](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/1), [#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2), [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3)
- PRs de refatoração das integrantes: [#4](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/4), [#5](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5), [#6](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/6), [#7](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7)

## Roteiro de 1 minuto

"A documentação fica no README, no CHANGELOG no padrão Keep a Changelog e nesta pasta `docs`, com um documento por bloco da apresentação. Para instalar, basta clonar, rodar `npm install` na raiz, que já ativa os hooks, e `npm ci` no frontend. Os testes e o lint rodam com um comando cada. As decisões importantes, como a meta de 55% de cobertura, a remoção da Facade e a exclusão do código gerado da cobertura, estão registradas com o motivo e o PR. A licença ainda depende da aprovação da equipe."
