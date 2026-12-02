import type { Cliente, Endereco, ErrosDeCampo, NovoCliente } from './tipos'

export const API_URL = (import.meta.env.VITE_API_URL ?? 'http://localhost:5080').replace(/\/+$/, '')

/** Erro de chamada à API, com status HTTP (0 = API inacessível) e erros por campo quando houver. */
export class ApiError extends Error {
  readonly status: number
  readonly erros: ErrosDeCampo

  constructor(status: number, mensagem: string, erros: ErrosDeCampo = {}) {
    super(mensagem)
    this.name = 'ApiError'
    this.status = status
    this.erros = erros
  }
}

interface ProblemDetails {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

async function requisitar<T>(caminho: string, init?: RequestInit): Promise<T> {
  let resposta: Response
  try {
    resposta = await fetch(`${API_URL}${caminho}`, {
      ...init,
      headers: { Accept: 'application/json', ...(init?.body ? { 'Content-Type': 'application/json' } : {}) },
    })
  } catch (e) {
    if (e instanceof DOMException && e.name === 'AbortError') throw e
    throw new ApiError(0, `Não foi possível conectar à API em ${API_URL}. Verifique se ela está em execução.`)
  }

  if (resposta.ok) return (await resposta.json()) as T

  let problema: ProblemDetails = {}
  try {
    problema = (await resposta.json()) as ProblemDetails
  } catch {
    // corpo vazio ou não-JSON: usa a mensagem padrão abaixo
  }

  const erros: ErrosDeCampo = {}
  for (const [campo, mensagens] of Object.entries(problema.errors ?? {})) {
    const chave = (campo.charAt(0).toLowerCase() + campo.slice(1)) as keyof NovoCliente
    erros[chave] = mensagens[0]
  }

  throw new ApiError(
    resposta.status,
    problema.detail ?? problema.title ?? `A API respondeu com erro ${resposta.status}.`,
    erros,
  )
}

export const clientesApi = {
  listar: () => requisitar<Cliente[]>('/api/clientes'),

  cadastrar: (cliente: NovoCliente) =>
    requisitar<Cliente>('/api/clientes', { method: 'POST', body: JSON.stringify(cliente) }),

  consultarCep: (cep: string, signal?: AbortSignal) =>
    requisitar<Endereco>(`/api/cep/${encodeURIComponent(cep)}`, { signal }),
}
