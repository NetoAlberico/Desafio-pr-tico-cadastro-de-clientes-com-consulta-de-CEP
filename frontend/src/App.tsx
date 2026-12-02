import { useCallback, useEffect, useState } from 'react'
import { ApiError, clientesApi } from './api/clientesApi'
import type { Cliente } from './api/tipos'
import { ClienteForm } from './components/ClienteForm'
import { ClienteLista } from './components/ClienteLista'

export default function App() {
  const [clientes, setClientes] = useState<Cliente[]>([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState<string | null>(null)
  const [destaqueId, setDestaqueId] = useState<number | null>(null)

  const carregar = useCallback(async () => {
    setCarregando(true)
    setErro(null)
    try {
      setClientes(await clientesApi.listar())
    } catch (e) {
      setErro(e instanceof ApiError ? e.message : 'Não foi possível carregar os clientes.')
    } finally {
      setCarregando(false)
    }
  }, [])

  useEffect(() => {
    void carregar()
  }, [carregar])

  function aoCadastrar(cliente: Cliente) {
    setClientes((atuais) => [cliente, ...atuais.filter((c) => c.id !== cliente.id)])
    setDestaqueId(cliente.id)
  }

  return (
    <div className="pagina">
      <header className="cabecalho">
        <h1>Cadastro de clientes</h1>
        <p>Informe nome, telefone e CEP. O endereço é preenchido a partir do CEP.</p>
      </header>
      <main className="conteudo">
        <ClienteForm onCadastrado={aoCadastrar} />
        <ClienteLista
          clientes={clientes}
          carregando={carregando}
          erro={erro}
          destaqueId={destaqueId}
          onRecarregar={() => void carregar()}
        />
      </main>
    </div>
  )
}
