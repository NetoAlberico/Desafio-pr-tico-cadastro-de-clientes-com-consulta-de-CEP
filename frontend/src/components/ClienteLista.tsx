import type { Cliente } from '../api/tipos'
import { mascararCep, mascararTelefone } from '../utils/formatos'

interface Props {
  clientes: Cliente[]
  carregando: boolean
  erro: string | null
  destaqueId: number | null
  onRecarregar: () => void
}

const formatoData = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' })

function enderecoCompleto(c: Cliente) {
  const linha = [c.logradouro, c.numero].filter(Boolean).join(', ')
  return [linha, c.complemento, c.bairro].filter(Boolean).join(' – ')
}

export function ClienteLista({ clientes, carregando, erro, destaqueId, onRecarregar }: Props) {
  return (
    <section className="lista" aria-labelledby="titulo-lista" aria-busy={carregando}>
      <div className="lista__topo">
        <h2 id="titulo-lista">Clientes cadastrados</h2>
        {!carregando && !erro && <span className="lista__total">{clientes.length}</span>}
      </div>

      {carregando && <p className="lista__mensagem">Carregando clientes…</p>}

      {!carregando && erro && (
        <div className="lista__mensagem lista__mensagem--erro" role="alert">
          <p>{erro}</p>
          <button type="button" className="botao-texto" onClick={onRecarregar}>Carregar novamente</button>
        </div>
      )}

      {!carregando && !erro && clientes.length === 0 && (
        <p className="lista__mensagem">
          Nenhum cliente ainda. Os cadastros feitos ao lado aparecem aqui.
        </p>
      )}

      {!carregando && !erro && clientes.length > 0 && (
        <div className="tabela-rolagem">
          <table className="tabela">
            <thead>
              <tr>
                <th scope="col">Cliente</th>
                <th scope="col">Endereço</th>
                <th scope="col">Cidade</th>
                <th scope="col">Cadastro</th>
              </tr>
            </thead>
            <tbody>
              {clientes.map((c) => (
                <tr key={c.id} className={c.id === destaqueId ? 'tabela__nova' : undefined}>
                  <td data-rotulo="Cliente">
                    <span className="tabela__nome">{c.nome}</span>
                    <span className="tabela__sub">{mascararTelefone(c.telefone)}</span>
                  </td>
                  <td data-rotulo="Endereço">
                    {enderecoCompleto(c)}
                    <span className="tabela__sub">CEP {mascararCep(c.cep)}</span>
                  </td>
                  <td data-rotulo="Cidade">{c.cidade}/{c.uf}</td>
                  <td data-rotulo="Cadastro" className="tabela__data">
                    {formatoData.format(new Date(c.dataCadastro))}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}
