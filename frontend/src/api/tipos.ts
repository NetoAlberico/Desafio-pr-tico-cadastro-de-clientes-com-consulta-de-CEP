export interface Endereco {
  cep: string
  logradouro: string
  bairro: string
  cidade: string
  uf: string
}

export interface NovoCliente {
  nome: string
  telefone: string
  cep: string
  logradouro: string
  numero: string
  complemento: string
  bairro: string
  cidade: string
  uf: string
}

export interface Cliente {
  id: number
  nome: string
  telefone: string
  cep: string
  logradouro: string
  numero: string
  complemento: string | null
  bairro: string | null
  cidade: string
  uf: string
  dataCadastro: string
}

export type ErrosDeCampo = Partial<Record<keyof NovoCliente, string>>
