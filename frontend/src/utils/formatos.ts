import type { ErrosDeCampo, NovoCliente } from '../api/tipos'

// As mesmas regras de formato existem no back-end (Application/Common/Formatos.cs).

export const UFS = [
  'AC', 'AL', 'AP', 'AM', 'BA', 'CE', 'DF', 'ES', 'GO', 'MA', 'MT', 'MS', 'MG', 'PA',
  'PB', 'PR', 'PE', 'PI', 'RJ', 'RN', 'RS', 'RO', 'RR', 'SC', 'SP', 'SE', 'TO',
] as const

export const somenteDigitos = (valor: string) => valor.replace(/\D/g, '')

/** Aplica a máscara 00000-000 enquanto o usuário digita. */
export function mascararCep(valor: string): string {
  const d = somenteDigitos(valor).slice(0, 8)
  return d.length > 5 ? `${d.slice(0, 5)}-${d.slice(5)}` : d
}

/** Aplica a máscara (00) 0000-0000 ou (00) 00000-0000 enquanto o usuário digita. */
export function mascararTelefone(valor: string): string {
  const d = somenteDigitos(valor).slice(0, 11)
  if (d.length === 0) return ''
  if (d.length <= 2) return `(${d}`
  const ddd = d.slice(0, 2)
  const resto = d.slice(2)
  const corte = d.length === 11 ? 5 : 4
  if (resto.length <= corte) return `(${ddd}) ${resto}`
  return `(${ddd}) ${resto.slice(0, corte)}-${resto.slice(corte)}`
}

export const cepValido = (cep: string) => /^\d{5}-?\d{3}$/.test(cep.trim())

export function telefoneValido(telefone: string): boolean {
  if (!/^[\d\s()+-]+$/.test(telefone)) return false
  const d = somenteDigitos(telefone)
  if (d.length !== 10 && d.length !== 11) return false
  if (d[0] === '0' || d[1] === '0') return false
  return d.length === 11 ? d[2] === '9' : d[2] >= '2' && d[2] <= '5'
}

export function validarCliente(c: NovoCliente): ErrosDeCampo {
  const erros: ErrosDeCampo = {}
  const nome = c.nome.trim()

  if (!nome) erros.nome = 'Informe o nome.'
  else if (nome.length < 2) erros.nome = 'O nome deve ter pelo menos 2 caracteres.'
  else if (nome.length > 100) erros.nome = 'O nome deve ter no máximo 100 caracteres.'

  if (!c.telefone.trim()) erros.telefone = 'Informe o telefone.'
  else if (!telefoneValido(c.telefone))
    erros.telefone = 'Telefone inválido. Use DDD + número, por exemplo (11) 98765-4321.'

  if (!c.cep.trim()) erros.cep = 'Informe o CEP.'
  else if (!cepValido(c.cep)) erros.cep = 'CEP inválido. Informe 8 dígitos.'

  if (!c.logradouro.trim()) erros.logradouro = 'Informe o logradouro.'
  if (!c.numero.trim()) erros.numero = 'Informe o número ou S/N.'
  if (!c.cidade.trim()) erros.cidade = 'Informe a cidade.'
  if (!UFS.includes(c.uf.trim().toUpperCase() as (typeof UFS)[number])) erros.uf = 'Informe a UF.'

  return erros
}
