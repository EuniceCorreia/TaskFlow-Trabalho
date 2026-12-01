import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { render, screen, fireEvent, cleanup } from '@testing-library/react';
import TarefaCard from './TarefaCard';

// Data fixa para os testes de vencimento não dependerem do dia em que rodam.
const HOJE = new Date(2026, 11, 10, 12, 0, 0);

function criarTarefa(dados = {}) {
  return {
    id: 7,
    titulo: 'Trabalho final',
    descricao: 'Refatorar o TaskFlow',
    disciplina: 'Engenharia de Software',
    prioridade: 'Alta',
    dataEntrega: '2026-12-20T00:00:00',
    status: 'Pendente',
    ...dados,
  };
}

function renderizarCard(dadosTarefa = {}, props = {}) {
  const acoes = {
    onPointerDown: vi.fn(),
    onCorChange: vi.fn(),
    onPausar: vi.fn(),
    onRetomar: vi.fn(),
    onConcluir: vi.fn(),
    onReabrir: vi.fn(),
    onEditar: vi.fn(),
    onExcluir: vi.fn(),
  };
  const tarefa = criarTarefa(dadosTarefa);
  const { container } = render(<TarefaCard tarefa={tarefa} arrastando={false} {...acoes} {...props} />);
  return { acoes, tarefa, container };
}

// Títulos dos botões de ação, na ordem em que aparecem no cartão.
function botoesDeAcao(container) {
  return [...container.querySelectorAll('.card-acoes button')].map(botao => botao.title);
}

beforeEach(() => {
  vi.useFakeTimers({ toFake: ['Date'] });
  vi.setSystemTime(HOJE);
});

afterEach(() => {
  vi.useRealTimers();
  cleanup();
});

describe('TarefaCard', () => {
  describe('conteúdo', () => {
    it('mostra título, disciplina, prioridade e descrição', () => {
      renderizarCard();

      expect(screen.getByText('Trabalho final')).toBeTruthy();
      expect(screen.getByText(/Engenharia de Software/)).toBeTruthy();
      expect(screen.getByText(/Alta/)).toBeTruthy();
      expect(screen.getByText('Refatorar o TaskFlow')).toBeTruthy();
    });

    it('mostra a prioridade Media com acento', () => {
      renderizarCard({ prioridade: 'Media' });

      expect(screen.getByText(/Média/)).toBeTruthy();
    });

    it('não mostra a descrição quando ela está vazia', () => {
      const { container } = renderizarCard({ descricao: '' });

      expect(container.querySelector('.card-descricao')).toBeNull();
    });

    it('usa a posição e a cor do sticky note no estilo do cartão', () => {
      const { container } = renderizarCard({}, { posicao: { x: 30, y: 60 }, corSticknote: '#b4f5b4' });
      const cartao = container.querySelector('.card');

      expect(cartao.style.left).toBe('30px');
      expect(cartao.style.top).toBe('60px');
      expect(cartao.style.backgroundColor).toBe('rgb(180, 245, 180)');
    });
  });

  describe('botões de ação por status', () => {
    it('tarefa pendente mostra Pausar, Concluir, Editar e Excluir', () => {
      const { container } = renderizarCard({ status: 'Pendente' });

      expect(botoesDeAcao(container)).toEqual(['Pausar', 'Concluir', 'Editar', 'Excluir']);
    });

    it('tarefa pausada mostra Retomar, Concluir, Editar e Excluir', () => {
      const { container } = renderizarCard({ status: 'Pausada' });

      expect(botoesDeAcao(container)).toEqual(['Retomar', 'Concluir', 'Editar', 'Excluir']);
      expect(container.querySelector('.card').className).toContain('card-pausada');
    });

    it('tarefa concluída mostra só Reabrir e Excluir e risca o título', () => {
      const { container } = renderizarCard({ status: 'Concluida' });

      expect(botoesDeAcao(container)).toEqual(['Reabrir', 'Excluir']);
      expect(container.querySelector('.card').className).toContain('card-concluida');
      expect(container.querySelector('.card-titulo').className).toContain('riscado');
    });

    it('aceita o status numérico (2 = Pausada)', () => {
      const { container } = renderizarCard({ status: 2 });

      expect(botoesDeAcao(container)).toEqual(['Retomar', 'Concluir', 'Editar', 'Excluir']);
    });

    it('cada botão chama a ação certa', () => {
      const pendente = renderizarCard({ status: 'Pendente' });
      fireEvent.click(screen.getByTitle('Pausar'));
      fireEvent.click(screen.getByTitle('Concluir'));
      fireEvent.click(screen.getByTitle('Editar'));
      fireEvent.click(screen.getByTitle('Excluir'));
      expect(pendente.acoes.onPausar).toHaveBeenCalledWith(7);
      expect(pendente.acoes.onConcluir).toHaveBeenCalledWith(7);
      expect(pendente.acoes.onEditar).toHaveBeenCalledWith(pendente.tarefa);
      expect(pendente.acoes.onExcluir).toHaveBeenCalledWith(7);
      cleanup();

      const pausada = renderizarCard({ status: 'Pausada' });
      fireEvent.click(screen.getByTitle('Retomar'));
      expect(pausada.acoes.onRetomar).toHaveBeenCalledWith(7);
      cleanup();

      const concluida = renderizarCard({ status: 'Concluida' });
      fireEvent.click(screen.getByTitle('Reabrir'));
      expect(concluida.acoes.onReabrir).toHaveBeenCalledWith(7);
    });
  });

  describe('data de entrega', () => {
    it('tarefa pendente com data passada aparece como vencida', () => {
      const { container } = renderizarCard({ status: 'Pendente', dataEntrega: '2026-12-01T00:00:00' });

      expect(screen.getByText('Vencida')).toBeTruthy();
      expect(container.querySelector('.card').className).toContain('card-vencida');
      expect(container.querySelector('.card-data').dataset.aviso).toBe('A data desta tarefa ja passou.');
    });

    it('tarefa concluída com data passada não aparece como vencida', () => {
      renderizarCard({ status: 'Concluida', dataEntrega: '2026-12-01T00:00:00' });

      expect(screen.queryByText('Vencida')).toBeNull();
    });

    it('tarefa que vence hoje mostra o aviso de hoje', () => {
      const { container } = renderizarCard({ dataEntrega: '2026-12-10T00:00:00' });

      expect(container.querySelector('.card-data').dataset.aviso).toBe('Esta tarefa vence hoje.');
    });

    it('tarefa com data futura não mostra aviso', () => {
      const { container } = renderizarCard({ dataEntrega: '2026-12-20T00:00:00' });

      expect(container.querySelector('.card-data').dataset.aviso).toBeUndefined();
      expect(screen.queryByText('Vencida')).toBeNull();
    });
  });

  describe('interações', () => {
    it('avisa o mural quando o cartão começa a ser arrastado', () => {
      const { acoes, container } = renderizarCard();

      fireEvent.pointerDown(container.querySelector('.card'));

      expect(acoes.onPointerDown).toHaveBeenCalledWith(7, expect.anything());
    });

    it('abre a paleta, troca a cor e fecha a paleta', () => {
      const { acoes } = renderizarCard();

      fireEvent.click(screen.getByLabelText('Abrir paleta de cores'));
      fireEvent.click(screen.getByLabelText('Mudar cor para Verde'));

      expect(acoes.onCorChange).toHaveBeenCalledWith(7, '#b4f5b4');
      expect(screen.queryByLabelText('Mudar cor para Verde')).toBeNull();
    });

    it('fecha a paleta ao clicar fora dela', () => {
      renderizarCard();

      fireEvent.click(screen.getByLabelText('Abrir paleta de cores'));
      expect(screen.getByLabelText('Mudar cor para Azul')).toBeTruthy();

      fireEvent.pointerDown(document.body);

      expect(screen.queryByLabelText('Mudar cor para Azul')).toBeNull();
    });
  });
});
