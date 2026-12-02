import { describe, expect, it } from 'vitest'
import { cepValido, mascararCep, mascararTelefone, telefoneValido, validarCliente } from './formatos'

describe('máscaras', () => {
  it('formata CEP', () => {
    expect(mascararCep('01310100')).toBe('01310-100')
    expect(mascararCep('0131')).toBe('0131')
    expect(mascararCep('01310-1009999')).toBe('01310-100')
  })

  it('formata telefone fixo e celular', () => {
    expect(mascararTelefone('1134567890')).toBe('(11) 3456-7890')
    expect(mascararTelefone('11987654321')).toBe('(11) 98765-4321')
    expect(mascararTelefone('119')).toBe('(11) 9')
  })
})

describe('validação', () => {
  it('valida CEP', () => {
    expect(cepValido('01310-100')).toBe(true)
    expect(cepValido('01310100')).toBe(true)
    expect(cepValido('0131010')).toBe(false)
    expect(cepValido('abcde-fgh')).toBe(false)
  })

  it('valida telefone com DDD', () => {
    expect(telefoneValido('(11) 98765-4321')).toBe(true)
    expect(telefoneValido('(21) 3456-7890')).toBe(true)
    expect(telefoneValido('98765-4321')).toBe(false)
    expect(telefoneValido('(11) 88765-4321')).toBe(false)
    expect(telefoneValido('(01) 98765-4321')).toBe(false)
  })

  it('aponta campos obrigatórios', () => {
    const erros = validarCliente({
      nome: '', telefone: '', cep: '', logradouro: '', numero: '',
      complemento: '', bairro: '', cidade: '', uf: '',
    })
    expect(Object.keys(erros).sort()).toEqual(['cep', 'cidade', 'logradouro', 'nome', 'numero', 'telefone', 'uf'])
  })
})
