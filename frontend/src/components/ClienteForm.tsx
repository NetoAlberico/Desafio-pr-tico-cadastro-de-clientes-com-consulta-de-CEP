import { useEffect, useRef, useState, type FormEvent } from 'react'
import { ApiError, clientesApi } from '../api/clientesApi'
import type { Cliente, ErrosDeCampo, NovoCliente } from '../api/tipos'
import { cepValido, mascararCep, mascararTelefone, somenteDigitos, UFS, validarCliente } from '../utils/formatos'
import { Campo } from './Campo'

type CampoEndereco = 'logradouro' | 'bairro' | 'cidade' | 'uf'

type EstadoCep =
  | { tipo: 'vazio' }
  | { tipo: 'buscando' }
  | { tipo: 'encontrado' }
  | { tipo: 'erro'; mensagem: string; permiteManual: boolean }

const VAZIO: NovoCliente = {
  nome: '', telefone: '', cep: '', logradouro: '', numero: '',
  complemento: '', bairro: '', cidade: '', uf: '',
}

const ENDERECO_VAZIO = { logradouro: '', bairro: '', cidade: '', uf: '' }

const ORDEM_CAMPOS: (keyof NovoCliente)[] = [
  'nome', 'telefone', 'cep', 'logradouro', 'numero', 'complemento', 'bairro', 'cidade', 'uf',
]

interface Props {
  onCadastrado: (cliente: Cliente) => void
}

export function ClienteForm({ onCadastrado }: Props) {
  const [dados, setDados] = useState<NovoCliente>(VAZIO)
  const [erros, setErros] = useState<ErrosDeCampo>({})
  const [estadoCep, setEstadoCep] = useState<EstadoCep>({ tipo: 'vazio' })
  const [vindosDoCep, setVindosDoCep] = useState<Partial<Record<CampoEndereco, boolean>>>({})
  const [enviando, setEnviando] = useState(false)
  const [aviso, setAviso] = useState<{ tipo: 'sucesso' | 'erro'; texto: string } | null>(null)

  const consultaAtual = useRef<AbortController | null>(null)
  const formRef = useRef<HTMLFormElement>(null)
  const numeroRef = useRef<HTMLInputElement>(null)

  useEffect(() => () => consultaAtual.current?.abort(), [])

  function alterar<K extends keyof NovoCliente>(campo: K, valor: NovoCliente[K]) {
    setDados((d) => ({ ...d, [campo]: valor }))
    setErros((e) => (e[campo] ? { ...e, [campo]: undefined } : e))
    setAviso(null)
  }

  /**
   * Campos de endereço só ficam editáveis quando o CEP foi encontrado e o serviço
   * não trouxe aquele dado (CEPs gerais de cidade), ou quando o serviço de CEP falhou.
   */
  function editavel(campo: CampoEndereco) {
    if (estadoCep.tipo === 'encontrado') return !vindosDoCep[campo]
    return estadoCep.tipo === 'erro' && estadoCep.permiteManual
  }

  async function consultarCep(cep: string) {
    consultaAtual.current?.abort()
    const controle = new AbortController()
    consultaAtual.current = controle

    setEstadoCep({ tipo: 'buscando' })
    setErros((e) => ({ ...e, cep: undefined, logradouro: undefined, bairro: undefined, cidade: undefined, uf: undefined }))

    try {
      const endereco = await clientesApi.consultarCep(somenteDigitos(cep), controle.signal)
      setDados((d) => ({
        ...d,
        logradouro: endereco.logradouro,
        bairro: endereco.bairro,
        cidade: endereco.cidade,
        uf: endereco.uf,
      }))
      setVindosDoCep({
        logradouro: !!endereco.logradouro,
        bairro: !!endereco.bairro,
        cidade: !!endereco.cidade,
        uf: !!endereco.uf,
      })
      setEstadoCep({ tipo: 'encontrado' })
      // CEP geral de cidade vem sem logradouro: o foco vai para ele em vez do número.
      requestAnimationFrame(() =>
        endereco.logradouro
          ? numeroRef.current?.focus()
          : formRef.current?.querySelector<HTMLInputElement>('#logradouro')?.focus(),
      )
    } catch (e) {
      if (controle.signal.aborted) return
      const erro = e instanceof ApiError ? e : new ApiError(0, 'Não foi possível consultar o CEP.')
      // 400/404: o CEP é o problema. Demais casos (503, API fora do ar): libera o preenchimento manual.
      const cepComProblema = erro.status === 400 || erro.status === 404
      setDados((d) => ({ ...d, ...ENDERECO_VAZIO }))
      setVindosDoCep({})
      setEstadoCep({
        tipo: 'erro',
        mensagem: erro.status === 0 ? `${erro.message} Preencha o endereço manualmente.` : erro.message,
        permiteManual: !cepComProblema,
      })
    }
  }

  function alterarCep(valor: string) {
    const mascarado = mascararCep(valor)
    if (somenteDigitos(mascarado) === somenteDigitos(dados.cep)) {
      alterar('cep', mascarado)
      return
    }

    consultaAtual.current?.abort()
    setDados((d) => ({ ...d, cep: mascarado, ...ENDERECO_VAZIO }))
    setVindosDoCep({})
    setEstadoCep({ tipo: 'vazio' })
    setErros((e) => ({ ...e, cep: undefined }))
    setAviso(null)

    if (somenteDigitos(mascarado).length === 8) void consultarCep(mascarado)
  }

  function sairDoCep() {
    const digitos = somenteDigitos(dados.cep)
    if (digitos.length > 0 && digitos.length < 8) {
      setErros((e) => ({ ...e, cep: 'CEP incompleto. Informe os 8 dígitos.' }))
    }
  }

  function focarPrimeiroErro(e: ErrosDeCampo) {
    const primeiro = ORDEM_CAMPOS.find((c) => e[c])
    if (primeiro) formRef.current?.querySelector<HTMLInputElement>(`#${primeiro}`)?.focus()
  }

  async function salvar(ev: FormEvent) {
    ev.preventDefault()
    if (enviando || estadoCep.tipo === 'buscando') return

    const novosErros = validarCliente(dados)
    if (estadoCep.tipo === 'erro' && !estadoCep.permiteManual) novosErros.cep = estadoCep.mensagem
    else if (cepValido(dados.cep) && estadoCep.tipo === 'vazio') novosErros.cep = 'Aguarde a consulta do CEP.'

    // Campos de endereço bloqueados dependem do CEP: o erro fica só no CEP.
    for (const campo of ['logradouro', 'bairro', 'cidade', 'uf'] as const) {
      if (!editavel(campo)) delete novosErros[campo]
    }
    if (!editavel('logradouro') && !dados.logradouro && !novosErros.cep) {
      novosErros.cep = 'Consulte um CEP válido para preencher o endereço.'
    }

    if (Object.keys(novosErros).length > 0) {
      setErros(novosErros)
      setAviso({ tipo: 'erro', texto: 'Revise os campos destacados.' })
      focarPrimeiroErro(novosErros)
      return
    }

    setEnviando(true)
    setAviso(null)
    try {
      const cliente = await clientesApi.cadastrar(dados)
      onCadastrado(cliente)
      setDados(VAZIO)
      setErros({})
      setVindosDoCep({})
      setEstadoCep({ tipo: 'vazio' })
      setAviso({ tipo: 'sucesso', texto: `${cliente.nome} foi cadastrado.` })
      formRef.current?.querySelector<HTMLInputElement>('#nome')?.focus()
    } catch (e) {
      const erro = e instanceof ApiError ? e : new ApiError(0, 'Não foi possível salvar o cadastro.')
      setErros(erro.erros)
      setAviso({ tipo: 'erro', texto: erro.message })
      focarPrimeiroErro(erro.erros)
    } finally {
      setEnviando(false)
    }
  }

  const statusCep = (() => {
    switch (estadoCep.tipo) {
      case 'buscando': return { classe: 'cep__status--buscando', texto: 'Buscando endereço…' }
      case 'encontrado':
        return {
          classe: 'cep__status--ok',
          texto: vindosDoCep.logradouro
            ? 'Endereço encontrado. Informe o número e, se houver, o complemento.'
            : 'Este é um CEP geral da cidade. Informe logradouro, número e bairro.',
        }
      case 'erro': return { classe: 'cep__status--erro', texto: estadoCep.mensagem }
      default: return { classe: '', texto: 'Digite o CEP para preencher o endereço automaticamente.' }
    }
  })()

  return (
    <form ref={formRef} className="ficha" onSubmit={salvar} noValidate aria-labelledby="titulo-form">
      <h2 id="titulo-form">Novo cliente</h2>

      <fieldset className="ficha__grupo">
        <legend className="visualmente-oculto">Dados do cliente</legend>
        <Campo
          id="nome" rotulo="Nome" autoComplete="name" maxLength={100}
          value={dados.nome} erro={erros.nome}
          onChange={(e) => alterar('nome', e.target.value)}
        />
        <Campo
          id="telefone" rotulo="Telefone" type="tel" inputMode="tel" autoComplete="tel-national"
          placeholder="(11) 98765-4321"
          value={dados.telefone} erro={erros.telefone}
          onChange={(e) => alterar('telefone', mascararTelefone(e.target.value))}
        />
      </fieldset>

      <fieldset className="etiqueta" aria-busy={estadoCep.tipo === 'buscando'}>
        <legend className="etiqueta__titulo">Endereço</legend>

        <div className="cep">
          <label htmlFor="cep">CEP</label>
          <div className="cep__linha">
            <input
              id="cep" name="cep" inputMode="numeric" autoComplete="postal-code"
              placeholder="00000-000" maxLength={9}
              value={dados.cep}
              aria-invalid={erros.cep ? true : undefined}
              aria-describedby="cep-status"
              onChange={(e) => alterarCep(e.target.value)}
              onBlur={sairDoCep}
            />
            {estadoCep.tipo === 'erro' && estadoCep.permiteManual && (
              <button type="button" className="botao-texto" onClick={() => void consultarCep(dados.cep)}>
                Tentar de novo
              </button>
            )}
          </div>
          <p id="cep-status" role="status" className={`cep__status ${erros.cep ? 'cep__status--erro' : statusCep.classe}`}>
            {erros.cep ?? statusCep.texto}
          </p>
        </div>

        <div className="etiqueta__grade">
          <Campo
            id="logradouro" rotulo="Logradouro" className="span-4" maxLength={150}
            value={dados.logradouro} erro={erros.logradouro} readOnly={!editavel('logradouro')}
            onChange={(e) => alterar('logradouro', e.target.value)}
          />
          <Campo
            id="numero" rotulo="Número" className="span-2" ref={numeroRef} maxLength={10}
            value={dados.numero} erro={erros.numero}
            onChange={(e) => alterar('numero', e.target.value)}
          />
          <Campo
            id="complemento" rotulo="Complemento" opcional className="span-6" maxLength={60}
            placeholder="Apto, bloco, sala…"
            value={dados.complemento} erro={erros.complemento}
            onChange={(e) => alterar('complemento', e.target.value)}
          />
          <Campo
            id="bairro" rotulo="Bairro" className="span-6" maxLength={100}
            value={dados.bairro} erro={erros.bairro} readOnly={!editavel('bairro')}
            onChange={(e) => alterar('bairro', e.target.value)}
          />
          <Campo
            id="cidade" rotulo="Cidade" className="span-4" maxLength={100}
            value={dados.cidade} erro={erros.cidade} readOnly={!editavel('cidade')}
            onChange={(e) => alterar('cidade', e.target.value)}
          />
          {editavel('uf') ? (
            <div className={`campo span-2 ${erros.uf ? 'campo--erro' : ''}`}>
              <label htmlFor="uf">UF</label>
              <select
                id="uf" name="uf" value={dados.uf}
                aria-invalid={erros.uf ? true : undefined}
                aria-describedby={erros.uf ? 'uf-erro' : undefined}
                onChange={(e) => alterar('uf', e.target.value)}
              >
                <option value="">—</option>
                {UFS.map((uf) => <option key={uf} value={uf}>{uf}</option>)}
              </select>
              {erros.uf && <p id="uf-erro" className="campo__erro">{erros.uf}</p>}
            </div>
          ) : (
            <Campo id="uf" rotulo="UF" className="span-2" value={dados.uf} erro={erros.uf} readOnly />
          )}
        </div>
      </fieldset>

      <div className="ficha__acoes">
        <button type="submit" className="botao" disabled={enviando}>
          {enviando ? 'Salvando…' : 'Salvar cliente'}
        </button>
        {aviso && (
          <p role={aviso.tipo === 'erro' ? 'alert' : 'status'} className={`aviso aviso--${aviso.tipo}`}>
            {aviso.texto}
          </p>
        )}
      </div>
    </form>
  )
}
