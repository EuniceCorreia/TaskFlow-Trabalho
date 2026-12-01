const BASE = '/api/tarefas';

// Faz a chamada com fetch e lança um erro com a mensagem informada se a API falhar.
// Recebe os mesmos argumentos do fetch (url e, quando houver, as opções).
async function requisitar(mensagemErro, ...argumentosFetch) {
  const res = await fetch(...argumentosFetch);
  if (!res.ok) throw new Error(mensagemErro);
  return res;
}

// Opções de envio de uma tarefa em JSON (usadas no POST e no PUT).
function opcoesJson(method, dto) {
  return {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(dto),
  };
}

// Transições de status: PATCH em /api/tarefas/{id}/{acao}.
async function transicionar(id, acao, mensagemErro) {
  const res = await requisitar(mensagemErro, `${BASE}/${id}/${acao}`, { method: 'PATCH' });
  return res.json();
}

export async function listar(status, ordenacao) {
  const params = new URLSearchParams();
  if (status) params.append('status', status);
  if (ordenacao) params.append('ordenacao', ordenacao);
  const qs = params.toString();
  const res = await requisitar('Erro ao buscar tarefas', qs ? `${BASE}?${qs}` : BASE);
  return res.json();
}

export async function buscarNotificacoes() {
  try {
    const res = await fetch('/api/notificacoes');
    if (!res.ok) return [];
    return res.json();
  } catch {
    return [];
  }
}

export async function criar(dto) {
  const res = await requisitar('Erro ao criar tarefa', BASE, opcoesJson('POST', dto));
  return res.json();
}

export async function atualizar(id, dto) {
  const res = await requisitar('Erro ao atualizar tarefa', `${BASE}/${id}`, opcoesJson('PUT', dto));
  return res.json();
}

export async function excluir(id) {
  await requisitar('Erro ao excluir tarefa', `${BASE}/${id}`, { method: 'DELETE' });
}

export function concluir(id) {
  return transicionar(id, 'concluir', 'Erro ao concluir tarefa');
}

export function reabrir(id) {
  return transicionar(id, 'reabrir', 'Erro ao reabrir tarefa');
}

export function pausar(id) {
  return transicionar(id, 'pausar', 'Erro ao pausar tarefa');
}

export function retomar(id) {
  return transicionar(id, 'retomar', 'Erro ao retomar tarefa');
}
