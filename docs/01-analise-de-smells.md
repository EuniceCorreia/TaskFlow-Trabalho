# 01 – Análise de smells

Este documento parte do catálogo de 35 smells da [Entrega 01](Entrega%2001%20Dossi%C3%AA%20e%20diagn%C3%B3stico%20inicial.md) e registra quais foram refatorados, com qual técnica, em qual PR e qual teste protege cada mudança.

- Os números de linha se referem à **versão original** (tag [`v0-original`](https://github.com/EuniceCorreia/TaskFlow-Trabalho/tree/v0-original)), a mesma do dossiê.
- Caminhos do backend são relativos a `taskflow-backend/`; os do frontend, a `taskflow-frontend/`.

## 1. Classificação nas categorias do Tópico 10

O dossiê usou alguns rótulos que não são categorias do Tópico 10 (por exemplo, "Naming", "Configuração" ou "Boas práticas React"). **O dossiê não foi alterado**; aqui cada item recebe a categoria do Tópico 10 correspondente ou fica marcado como **fora do catálogo**, quando não é um code smell do catálogo de Fowler (por exemplo, um defeito de tratamento de null ou uma configuração).

| Categoria (Tópico 10) | Smells | Quantidade |
|---|---|---|
| Bloaters | S07, S21, S28, S33 | 4 |
| Object-Orientation Abusers | S06, S12, S13 | 3 |
| Change Preventers | S02, S03, S32 | 3 |
| Dispensables | S01, S04, S08, S11, S14, S16, S22, S23, S24, S25, S26, S27, S29, S30, S31 | 15 |
| Couplers | S05, S10 | 2 |
| Fora do catálogo | S09, S15, S17, S18, S19, S20, S34, S35 | 8 |
| **Total** | | **35** |

As **cinco categorias** do Tópico 10 têm ocorrências reais no código.

## 2. Tabela de todos os smells

Situação em 01/12/2026, com os 6 PRs de refatoração mesclados:
- ✅ **eliminado**: o PR foi mesclado na `main`;
- **remanescente**: fica para depois do trabalho, com justificativa na seção 5.

| ID | Smell | Categoria (Tópico 10) | Arquivo:linha (original) | Impacto | Situação |
|---|---|---|---|---|---|
| S01 | Duplicate Code: 4 transições repetem buscar → checar null → transicionar → salvar → notificar | Dispensables | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:106-168` | Alto | ✅ PR [#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2) |
| S02 | Efeito colateral em consulta: `ListarAsync` dispara notificações a cada GET | Change Preventers | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:42-45` | Alto | Remanescente |
| S03 | Shotgun Surgery: só Pausar e Concluir notificam | Change Preventers | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:118,150` | Médio | Remanescente |
| S04 | Magic Number: janela de vencimento fixa em 2 dias | Dispensables | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:177` | Baixo | Remanescente |
| S05 | Middle Man: a Facade só repassa chamadas | Couplers | `TaskFlow.API/Facade/TarefaFacade.cs:16-39` | Médio | ✅ PR [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3) |
| S06 | Primitive Obsession + Switch: transições como `string` mágica resolvidas por `switch` | Object-Orientation Abusers | `TaskFlow.API/Facade/TarefaFacade.cs:41-51` | Médio | ✅ PR [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3) (eliminado junto com o S05) |
| S07 | Long Parameter List / Data Clumps | Bloaters | `TaskFlow.Dominio/Tarefa/ServTarefa.cs:17,29,41` | Alto | Remanescente |
| S08 | Duplicate Code: `TarefaCriarDto` e `TarefaAtualizarDto` idênticos | Dispensables | `TaskFlow.Aplicacao/DTOs/TarefaCriarDto.cs:5-12` | Baixo | ✅ PR [#5](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5) |
| S09 | `descricao.Trim()` sem checagem de null (HTTP 500) | Fora do catálogo (defeito) | `TaskFlow.Dominio/Tarefa/ServTarefa.cs:53` | Alto | Remanescente |
| S10 | Feature Envy: validação da entidade no serviço | Couplers | `TaskFlow.Dominio/Tarefa/ServTarefa.cs:41-77` | Médio | Remanescente |
| S11 | Lazy Class: `Pausar/Retomar/Concluir/Reabrir` do serviço só delegam | Dispensables | `TaskFlow.Dominio/Tarefa/ServTarefa.cs:79-85` | Baixo | Remanescente |
| S12 | Switch Statements: estado recriado por `switch` | Object-Orientation Abusers | `TaskFlow.Dominio/Tarefa/Tarefa.cs:45-78` | Médio | Remanescente |
| S13 | Switch Statements: três `switch` paralelos nas factories | Object-Orientation Abusers | `TaskFlow.Dominio/Filtros/FiltroTarefaFactory.cs:11-19` | Médio | Remanescente |
| S14 | Duplicate Code: um braço de `switch` por status | Dispensables | `TaskFlow.Repositorio/Rep/RepTarefa.cs:26-32` | Baixo | Remanescente |
| S15 | `ToUpper()` em consulta | Fora do catálogo (desempenho) | `TaskFlow.Repositorio/Rep/RepTarefa.cs:59-66` | Baixo | Remanescente |
| S16 | Speculative Generality: `Registrar`/`Remover` nunca usados | Dispensables | `TaskFlow.Aplicacao/Observadores/GerenciadorNotificacoes.cs:15-17` | Baixo | Remanescente |
| S17 | Destinatário de e-mail fixo no código | Fora do catálogo (configuração) | `TaskFlow.Aplicacao/Observadores/EmailObservador.cs:28` | Baixo | Remanescente |
| S18 | Nome do arquivo diferente do nome da classe | Fora do catálogo (nomenclatura) | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs:10-12` | Médio | Remanescente |
| S19 | Configuração do `Program.cs` (CORS, `EnsureCreated`, HTTPS) | Fora do catálogo (configuração) | `TaskFlow.API/Program.cs:47-56,68,72-76` | Médio | Remanescente |
| S20 | Banco `taskflow.db` versionado | Fora do catálogo (higiene do repositório) | `TaskFlow.API/taskflow.db` | Baixo | Remanescente |
| S21 | Large Class / God Component | Bloaters | `src/App.jsx:94-405` | Alto | Remanescente |
| S22 | Duplicate Code: 4 handlers de transição | Dispensables | `src/App.jsx:226-240` | Médio | Remanescente |
| S23 | Duplicate Code: leitura e gravação de `localStorage` | Dispensables | `src/App.jsx:35-57` | Baixo | Remanescente |
| S24 | Duplicate Code: cálculo de colunas | Dispensables | `src/App.jsx:60,78` | Baixo | Remanescente |
| S25 | Magic Numbers: `500`, `8000`, `6`, `420` | Dispensables | `src/App.jsx:81,131,138,288` | Baixo | ✅ PR [#6](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/6) |
| S26 | Dead Code: polling de `/api/notificacoes` inexistente | Dispensables | `src/api/tarefas.js:13-21` | Alto | Remanescente |
| S27 | Duplicate Code: `fetch` + `if (!res.ok) throw` repetido 8 vezes | Dispensables | `src/api/tarefas.js:23-70` | Médio | ✅ PR [#4](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/4) |
| S28 | Long Parameter List: `TarefaCard` com 12 props | Bloaters | `src/components/TarefaCard.jsx:25-38` | Médio | Remanescente |
| S29 | Duplicate Code: botões de Pendente e Pausada | Dispensables | `src/components/TarefaCard.jsx:130-161` | Médio | ✅ PR [#7](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7) |
| S30 | Dead Code: `STATUS_MAP` numérico | Dispensables | `src/components/TarefaCard.jsx:23,61` | Baixo | Remanescente |
| S31 | Duplicate Code: regra de vencimento recalculada na view | Dispensables | `src/components/TarefaCard.jsx:55-64,85` | Médio | Remanescente |
| S32 | Opção `ApenasConcluidas` ausente no seletor | Change Preventers | `src/App.jsx:19-25` | Baixo | Remanescente |
| S33 | Long expression: `className` com 4 ternários | Bloaters | `src/components/TarefaCard.jsx:68,123` | Baixo | Remanescente |
| S34 | `setForm({...form})` sem functional update | Fora do catálogo (boas práticas React) | `src/components/TarefaForm.jsx:28` | Baixo | Remanescente |
| S35 | Inline styles e `confirm()` bloqueante | Fora do catálogo (boas práticas de UI) | `src/App.jsx:243,358,360` | Baixo | Remanescente |

### Quantidade

| Situação | Quantidade (01/12/2026) |
|---|---|
| Eliminados | **7**: S01, S05, S06, S08, S25, S27 e S29 |
| Remanescentes | **28** |

Por categoria, os 7 eliminados ficam em **Dispensables** (S01, S08, S25, S27, S29), **Couplers** (S05) e **Object-Orientation Abusers** (S06). Nenhum smell de **Bloaters** ou de **Change Preventers** foi refatorado: os de Change Preventers (S02, S03) mudariam o comportamento e os de Bloaters (S07, S21, S28) são refatorações maiores (seção 5). As cinco categorias aparecem na **identificação**, como pede o trabalho.

## 3. Técnicas de refatoração usadas (Tópico 11)

| Grupo do Tópico 11 | Técnica | Smell | Situação |
|---|---|---|---|
| Composing Methods | Extract Method | S01 | ✅ PR #2 |
| Composing Methods | Extract Method | S27 | ✅ PR #4 |
| Moving Features Between Objects | Remove Middle Man | S05 (e S06) | ✅ PR #3 |
| Organizing Data | Replace Magic Number with Symbolic Constant | S25 | ✅ PR #6 |
| Simplifying Conditional Expressions | Consolidate Duplicate Conditional Fragments | S29 | ✅ PR #7 |
| Dealing with Generalization | Extract Superclass | S08 | ✅ PR #5 |

Foram usados **5 dos 6 grupos** são usados (o mínimo exigido é 4). Só *Simplifying Method Calls* não é usado.

## 4. Os smells refatorados: antes e depois

### 4.1 S01 – Duplicate Code nas transições (✅ PR #2)

| Item | Valor |
|---|---|
| Categoria | Dispensables |
| Técnica | Extract Method (Composing Methods) |
| Arquivo | `TaskFlow.Aplicacao/Tarefa/AplicTarefa.cs` (182 → 160 linhas) |
| PR | [#2](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2), autora Eunice, revisora Vitoria |
| Testes que protegem | `TaskFlow.Testes/Aplicacao/TarefaAplicTransicoesTests.cs` (12 testes) |

**Antes** (o mesmo padrão repetido em `PausarAsync`, `RetomarAsync`, `ConcluirAsync` e `ReabrirAsync`):

```csharp
public async Task<TarefaDto?> PausarAsync(int id, CancellationToken cancellationToken = default)
{
    var tarefa = await _tarefaRep.ObterPorIdAsync(id, cancellationToken);
    if (tarefa is null)
    {
        return null;
    }

    _tarefaServ.Pausar(tarefa);
    _tarefaRep.Atualizar(tarefa);
    await _tarefaRep.SalvarAlteracoesAsync(cancellationToken);

    _gerenciadorNotificacoes.Notificar(tarefa, EventoTarefa.Pausada);

    return _mapperTarefa.Mapear(tarefa);
}
```

**Depois:**

```csharp
public Task<TarefaDto?> PausarAsync(int id, CancellationToken cancellationToken = default)
{
    return TransicionarAsync(id, _tarefaServ.Pausar, EventoTarefa.Pausada, cancellationToken);
}

public Task<TarefaDto?> RetomarAsync(int id, CancellationToken cancellationToken = default)
{
    return TransicionarAsync(id, _tarefaServ.Retomar, eventoNotificado: null, cancellationToken);
}

// Passos comuns às quatro transições de status. Só Pausar e Concluir
// notificam (comportamento original); por isso o evento é opcional.
private async Task<TarefaDto?> TransicionarAsync(int id, Action<Tarefa> aplicarTransicao, EventoTarefa? eventoNotificado, CancellationToken cancellationToken)
{
    var tarefa = await _tarefaRep.ObterPorIdAsync(id, cancellationToken);
    if (tarefa is null)
    {
        return null;
    }

    aplicarTransicao(tarefa);
    _tarefaRep.Atualizar(tarefa);
    await _tarefaRep.SalvarAlteracoesAsync(cancellationToken);

    if (eventoNotificado is not null)
    {
        _gerenciadorNotificacoes.Notificar(tarefa, eventoNotificado.Value);
    }

    return _mapperTarefa.Mapear(tarefa);
}
```

O comportamento foi preservado: os 12 testes passaram antes e depois. Eles verificam o status final, se salva, quais transições notificam, tarefa inexistente e transições inválidas.

### 4.2 S05 – Middle Man na Facade, e S06 junto (✅ PR #3)

| Item | Valor |
|---|---|
| Categoria | Couplers (S05); Object-Orientation Abusers (S06) |
| Técnica | Remove Middle Man (Moving Features Between Objects) |
| Arquivos | `TarefaFacade.cs` e `ITarefaFacade.cs` apagados; `TarefasController.cs` e `Program.cs` alterados (81 linhas removidas, 13 adicionadas) |
| PR | [#3](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3), autora Eunice, revisora Maria |
| Testes que protegem | `TaskFlow.Testes/Api/TarefasApiTests.cs` (24 testes de integração) |

**Antes:**

```csharp
// TarefasController
var tarefa = await _facade.TransicionarAsync(id, "pausar", cancellationToken);

// TarefaFacade
return acao switch
{
    "pausar"   => await _tarefaAplic.PausarAsync(id, cancellationToken),
    "retomar"  => await _tarefaAplic.RetomarAsync(id, cancellationToken),
    "concluir" => await _tarefaAplic.ConcluirAsync(id, cancellationToken),
    "reabrir"  => await _tarefaAplic.ReabrirAsync(id, cancellationToken),
    _ => throw new ArgumentException($"Acao de transicao desconhecida: {acao}")
};
```

**Depois** (o controller depende direto da aplicação):

```csharp
public TarefasController(ITarefaAplic tarefaAplic)
{
    _tarefaAplic = tarefaAplic;
}

var tarefa = await _tarefaAplic.PausarAsync(id, cancellationToken);
```

Ao remover a Facade, também saíram as strings `"pausar"`, `"retomar"` e as outras, junto com o `switch` que lançava `ArgumentException`. Isso elimina o **S06**. O comportamento foi preservado: os 24 testes chamam a API de verdade (rotas, códigos 200, 201, 204, 400 e 404, e o JSON das respostas) e passaram antes e depois.

### 4.3 S27 – Duplicate Code no cliente HTTP (✅ PR #4)

| Item | Valor |
|---|---|
| Categoria | Dispensables |
| Técnica | Extract Method (Composing Methods) |
| Arquivo | `src/api/tarefas.js` (commit `812d100`) |
| PR | [#4](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/4), autora Maria, revisora Vitoria |
| Testes que protegem | `src/api/tarefas.test.js` (21 testes que conferem os argumentos de cada `fetch`) |

**Antes** (padrão repetido nas 8 funções):

```js
export async function concluir(id) {
  const res = await fetch(`${BASE}/${id}/concluir`, { method: 'PATCH' });
  if (!res.ok) throw new Error('Erro ao concluir tarefa');
  return res.json();
}
```

**Depois:**

```js
async function requisitar(mensagemErro, ...argumentosFetch) {
  const res = await fetch(...argumentosFetch);
  if (!res.ok) throw new Error(mensagemErro);
  return res;
}

async function transicionar(id, acao, mensagemErro) {
  const res = await requisitar(mensagemErro, `${BASE}/${id}/${acao}`, { method: 'PATCH' });
  return res.json();
}

export function concluir(id) {
  return transicionar(id, 'concluir', 'Erro ao concluir tarefa');
}
```

O comportamento foi preservado: os 27 testes do frontend passaram antes (`53429cc`) e depois (`812d100`). Os 21 testes de `tarefas.test.js` conferem a URL, o método, os headers e o corpo de cada `fetch`, e as mensagens de erro. O `tarefas.js` continua com 100% de cobertura. A cobertura do frontend caiu de 41,93% para 40,49% porque o código repetido que saiu estava todo coberto.

### 4.4 S08 – DTOs idênticos (✅ PR #5)

| Item | Valor |
|---|---|
| Categoria | Dispensables |
| Técnica | Extract Superclass (Dealing with Generalization) |
| Arquivos | `TaskFlow.Aplicacao/DTOs/` (`TarefaDadosDto.cs` novo, `TarefaCriarDto.cs`, `TarefaAtualizarDto.cs`; commit `15c8c51`) |
| PR | [#5](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5), autora Maria, revisora Eunice |
| Testes que protegem | `TaskFlow.Testes/Api/TarefasApiTests.cs` (POST e PUT pela API) |

**Antes:** `TarefaCriarDto` e `TarefaAtualizarDto` declaravam os mesmos 5 campos (`Titulo`, `Descricao`, `Disciplina`, `Prioridade` e `DataEntrega`).

**Depois:**

```csharp
public abstract class TarefaDadosDto
{
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public string Disciplina { get; set; }
    public EnumPrioridadeTarefa Prioridade { get; set; }
    public DateTime DataEntrega { get; set; }
}

public class TarefaCriarDto : TarefaDadosDto { }

public class TarefaAtualizarDto : TarefaDadosDto { }
```

O comportamento foi preservado: os 36 testes do backend passaram antes e depois, incluindo os testes de integração que criam (POST) e atualizam (PUT) tarefas pela API. Os avisos do build caíram de 12 para 9, porque os 3 avisos `CS8618` que se repetiam nos dois DTOs agora aparecem uma vez só, na classe base. Esses avisos são o S09 e ficam como melhoria futura, como registrado na revisão do PR.

### 4.5 S29 – Botões duplicados no TarefaCard (✅ PR #7)

| Item | Valor |
|---|---|
| Categoria | Dispensables |
| Técnica | Consolidate Duplicate Conditional Fragments (Simplifying Conditional Expressions) |
| Arquivo | `src/components/TarefaCard.jsx` (commits `470945a` testes e `e486651` refatoração) |
| PR | [#7](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7), autora Vitoria, revisora Eunice |
| Testes que protegem | `src/components/TarefaCard.test.jsx` (16 testes novos, commitados antes da refatoração e aprovados no código original) |

**Antes:** dois blocos, `status === 'Pendente'` e `status === 'Pausada'`, cada um com 4 botões. Concluir, Editar e Excluir eram repetidos nos dois.

**Depois:**

```jsx
{(status === 'Pendente' || status === 'Pausada') && (
  <>
    {status === 'Pendente' ? (
      <button className="btn-acao btn-pausar" ...>Pausar</button>
    ) : (
      <button className="btn-acao btn-retomar" ...>Retomar</button>
    )}
    <button className="btn-acao btn-concluir" ...>Concluir</button>
    <button className="btn-acao btn-editar" ...>Editar</button>
    <button className="btn-acao btn-excluir" ...>Excluir</button>
  </>
)}
```

O comportamento foi preservado: os 16 testes novos passaram no código original (commit `470945a`, 43/43) e depois da refatoração (`e486651`, 43/43). A cobertura de linhas do `TarefaCard.jsx` foi de 8,88% para 92,85%.

### 4.6 S25 – Magic Numbers no App (✅ PR #6)

| Item | Valor |
|---|---|
| Categoria | Dispensables |
| Técnica | Replace Magic Number with Symbolic Constant (Organizing Data) |
| Arquivo | `src/App.jsx` (commit `b74d5e6`) |
| PR | [#6](https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/6), autora Vitoria, revisora Maria |
| Testes que protegem | `src/App.test.jsx`, que já existia. Ele executa as linhas do `INTERVALO_NOTIFICACOES_MS` e do `ALTURA_MINIMA_PAINEL`. As linhas do `MAX_TENTATIVAS_POSICAO` e do `MAX_NOTIFICACOES` **não são executadas** pelos testes; nelas, a garantia é o diff, que troca o número pelo nome com o mesmo valor |

**Antes:** `tentativa < 500`, `.slice(0, 6)`, `setInterval(atualizarNotificacoes, 8000)` e `Math.max(420, ...)`.

**Depois:** as constantes `MAX_TENTATIVAS_POSICAO = 500`, `INTERVALO_NOTIFICACOES_MS = 8000`, `MAX_NOTIFICACOES = 6` e `ALTURA_MINIMA_PAINEL = 420`, cada uma com um comentário explicando o valor, usadas no lugar dos números.

Os 27 testes do frontend passaram antes (`a59230b`) e depois (`b74d5e6`). O ESLint e o Prettier ficaram sem avisos.

## 5. Smells remanescentes e por que ficaram

| Smells | Motivo |
|---|---|
| S02, S03 | Corrigir **muda o comportamento** (quando e quais notificações são disparadas). A regra 3 do trabalho proíbe sem autorização. A inconsistência do S03 foi apontada na revisão do PR #2 |
| S09 | É um **defeito**, não um smell: corrigir muda a resposta de 500 para 400. Fica registrado como defeito preexistente |
| S19 | Mudar CORS, HTTPS ou trocar `EnsureCreated` por migrations altera o comportamento e o deploy |
| S07, S10, S12, S13, S21 | Refatorações maiores, de risco médio ou alto. O S13 foi descartado por ser difícil de explicar e por acrescentar classes (KISS) |
| S26 | Remover o polling elimina requisições de rede observáveis; precisa de decisão da equipe |
| Demais | Impacto baixo; fora do mínimo combinado para o trabalho |

## Evidências

- PR #2 (S01): https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/2, commits `af0bdd1` (testes) e `ebf02ac` (refatoração)
- PR #3 (S05 e S06): https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/3, commits `36b7797` (testes), `c5ad24e` (refatoração) e `7a1084f` (cobertura)
- Código original: https://github.com/EuniceCorreia/TaskFlow-Trabalho/tree/v0-original
- Catálogo original: [Entrega 01](Entrega%2001%20Dossi%C3%AA%20e%20diagn%C3%B3stico%20inicial.md), seção 6
- PR #4 (S27): https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/4, commit `812d100`
- PR #5 (S08): https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/5, commit `15c8c51`
- PR #6 (S25): https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/6, commit `b74d5e6`
- PR #7 (S29): https://github.com/EuniceCorreia/TaskFlow-Trabalho/pull/7, commits `470945a` (testes) e `e486651` (refatoração)

## Roteiro de 1 minuto

"Catalogamos 35 smells na Entrega 01. Encaixando nas categorias do Tópico 10, há ocorrências reais nas cinco: Bloaters, Object-Orientation Abusers, Change Preventers, Dispensables e Couplers. Refatoramos sete: S01 com Extract Method, S05 com Remove Middle Man, que também eliminou o S06, S27 com Extract Method, S08 com Extract Superclass, S29 com Consolidate Duplicate Conditional Fragments e S25 com Replace Magic Number. São cinco dos seis grupos de técnicas. Cada um tem um PR e um conjunto de testes que passou antes e depois. Os 28 que ficaram estão justificados: ou mudariam o comportamento, ou são maiores do que o escopo."
