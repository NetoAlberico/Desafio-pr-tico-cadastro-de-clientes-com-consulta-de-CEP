# Cadastro de clientes com consulta de CEP

Aplicação composta por uma **Web API em .NET 10** e uma **SPA em React** (projetos separados) para cadastrar clientes. O usuário informa nome, telefone e CEP; a API consulta o **ViaCEP** e devolve o endereço, que o front-end preenche automaticamente. Número e complemento são digitados pelo usuário. Os dados ficam em um banco **SQLite** versionado no repositório.

## Pré-requisitos

| Ferramenta | Versão | Como conferir |
|---|---|---|
| .NET SDK | **10.0** (LTS) | `dotnet --version` deve mostrar `10.0.x` |
| Node.js | **20.19+ ou 22 LTS** (npm incluso) | `node --version` e `npm --version` |
| Git | qualquer versão recente | `git --version` |
| Internet | necessária para baixar pacotes e para a API consultar o ViaCEP | |

Downloads: .NET em https://dotnet.microsoft.com/download/dotnet/10.0 e Node.js em https://nodejs.org (versão LTS).

Nenhum banco precisa ser instalado ou criado: o arquivo `clientes.db` já está no repositório com a tabela criada. Também não é preciso certificado HTTPS de desenvolvimento, pois tudo roda em HTTP local.

## Como executar

Os comandos abaixo funcionam no Windows (PowerShell ou CMD), no macOS e no Linux. São necessários **dois terminais**, um para a API e outro para o front-end, e os dois devem ficar abertos.

**0. Baixar o projeto**

```bash
git clone https://github.com/SEU_USUARIO/cadastro-clientes.git
cd cadastro-clientes
```

**1. Terminal 1: subir a API (porta 5080)**

A partir da raiz do repositório:

```bash
cd backend/src/CadastroClientes.Api
dotnet run
```

Na primeira execução o `dotnet` baixa os pacotes NuGet, o que pode levar alguns minutos. A API está pronta quando aparecer a linha `Now listening on: http://localhost:5080`.

Para conferir, abra no navegador `http://localhost:5080/api/cep/01310100`. Deve aparecer o endereço da Avenida Paulista em JSON.

**2. Terminal 2: subir o front-end (porta 5173)**

A partir da raiz do repositório:

```bash
cd frontend
npm ci
npm run dev
```

`npm ci` instala as dependências exatamente como estão no `package-lock.json` e só precisa ser executado na primeira vez. Quando aparecer `Local: http://localhost:5173/`, abra esse endereço no navegador.

**Para parar**, pressione `Ctrl+C` em cada terminal.

## Como testar

### Testes automatizados

A partir da raiz do repositório:

```bash
# Back-end (xUnit): validação, serviços e cliente do ViaCEP
cd backend
dotnet test
cd ..

# Front-end (Vitest): máscaras e validações
cd frontend
npm test
cd ..
```

### Roteiro de teste manual

Com a API e o front-end rodando, em `http://localhost:5173`:

| # | O que fazer | Resultado esperado |
|---|---|---|
| 1 | Digitar o CEP `01310-100` | Logradouro, bairro, cidade e UF são preenchidos e bloqueados; o cursor vai para Número |
| 2 | Preencher nome, telefone `(11) 98765-4321`, número e clicar em **Salvar cliente** | Mensagem de sucesso e o cliente aparece no topo da lista |
| 3 | Recarregar a página (F5) | O cliente continua na lista (foi gravado no SQLite) |
| 4 | Digitar o CEP `99999-999` | Mensagem "CEP 99999-999 não encontrado" |
| 5 | Digitar só `0131` no CEP e sair do campo | Mensagem "CEP incompleto" |
| 6 | Clicar em **Salvar cliente** com o formulário vazio | Cada campo obrigatório mostra seu erro |
| 7 | Digitar um telefone incompleto, como `(11) 1234`, ou com DDD `01` e salvar | Erro de telefone inválido |
| 8 | Digitar um CEP geral de cidade pequena, como `69945-000` (Acrelândia/AC) | Cidade e UF preenchidas; logradouro e bairro ficam liberados para digitação |
| 9 | Simular falha do ViaCEP (ver abaixo) e digitar um CEP | Mensagem de serviço indisponível, botão "Tentar de novo" e campos de endereço liberados |
| 10 | Parar a API (`Ctrl+C`) e recarregar o front-end | Mensagem informando que não foi possível conectar à API |

**Simular falha do serviço de CEP.** Pare a API e suba de novo apontando o ViaCEP para um endereço que não responde:

```bash
# macOS / Linux
ViaCep__BaseUrl=http://localhost:9/ dotnet run
```

```powershell
# Windows PowerShell
$env:ViaCep__BaseUrl="http://localhost:9/"; dotnet run
```

Depois do teste, feche esse terminal (ou rode `Remove-Item Env:ViaCep__BaseUrl` no PowerShell) e suba a API normalmente.

### Testar a API diretamente

Com a API rodando, pelo navegador, pelo arquivo `backend/src/CadastroClientes.Api/CadastroClientes.Api.http` (VS Code com a extensão REST Client, Visual Studio ou Rider) ou com `curl`:

```bash
curl -i http://localhost:5080/api/cep/01310100     # 200
curl -i http://localhost:5080/api/cep/123          # 400
curl -i http://localhost:5080/api/cep/99999999     # 404
curl -i http://localhost:5080/api/clientes         # 200 (lista)
curl -i -X POST http://localhost:5080/api/clientes -H "Content-Type: application/json" -d "{\"nome\":\"\",\"telefone\":\"123\",\"cep\":\"abc\"}"   # 400 com erros por campo
```

No PowerShell, use `curl.exe` em vez de `curl`.

### Ver e restaurar o banco

Ao iniciar, a API mostra no console a linha `Banco SQLite em uso: ...` com o caminho completo do arquivo. O banco fica em `backend/src/CadastroClientes.Api/Data/clientes.db` e pode ser aberto com o DB Browser for SQLite (https://sqlitebrowser.org) ou com `sqlite3 clientes.db "SELECT * FROM Clientes;"`.

Os cadastros feitos durante os testes alteram esse arquivo. Para voltar ao banco vazio original, com a API parada:

```bash
git checkout -- backend/src/CadastroClientes.Api/Data/clientes.db
```

## Solução de problemas

| Sintoma | Causa provável e solução |
|---|---|
| `A compatible .NET SDK was not found` ou erro sobre `net10.0` | O .NET 10 SDK não está instalado. Instale e confira com `dotnet --version`. |
| `Failed to bind to address http://localhost:5080` | A porta está em uso (outra instância da API?). Feche-a ou rode `dotnet run --urls http://localhost:5090` e ajuste `VITE_API_URL` no front-end. |
| `Port 5173 is already in use` | Outro Vite está aberto. Feche-o; a porta é fixa porque a API só libera CORS para ela. |
| Front-end mostra "Não foi possível conectar à API" | A API não está rodando ou está em outra porta. Confira o Terminal 1. |
| Erro de CORS no console do navegador | O front-end foi aberto em outra origem. Use `http://localhost:5173` ou inclua a origem em `Cors:OrigensPermitidas` no `appsettings.json`. |
| Consulta de CEP sempre indica serviço indisponível | Sem internet, proxy corporativo ou ViaCEP fora do ar. Teste `https://viacep.com.br/ws/01310100/json/` no navegador. |
| `database is locked` | O arquivo `.db` está aberto em outro programa com escrita pendente. Feche o DB Browser e tente de novo. |
| `npm ci` falha | Confira `node --version` (20.19+ ou 22). Se persistir, apague `frontend/node_modules` e rode `npm ci` de novo. |

### Portas

| Serviço | Endereço |
|---|---|
| Web API | `http://localhost:5080` (definida em `Properties/launchSettings.json`) |
| Front-end | `http://localhost:5173` (Vite com `strictPort`; a API libera CORS só para essa origem) |

Para usar outra URL da API, copie `frontend/.env.example` para `frontend/.env.local` e ajuste `VITE_API_URL`. Se mudar a porta do front-end, inclua a nova origem em `Cors:OrigensPermitidas` no `appsettings.json` da API.

## Endpoints

| Método | Rota | Respostas |
|---|---|---|
| `GET` | `/api/cep/{cep}` | `200` endereço · `400` CEP com formato inválido · `404` CEP não encontrado · `503` falha do serviço externo |
| `GET` | `/api/clientes` | `200` lista, do mais recente para o mais antigo |
| `GET` | `/api/clientes/{id}` | `200` cliente · `404` |
| `POST` | `/api/clientes` | `201` cliente criado · `400` erros por campo (`ValidationProblemDetails`) |

Erros seguem o padrão **ProblemDetails** (RFC 9457) com mensagens em português. O documento OpenAPI fica em `/openapi/v1.json` (ambiente de desenvolvimento) e há exemplos prontos em `backend/src/CadastroClientes.Api/CadastroClientes.Api.http`.

## Serviço de CEP

**ViaCEP** (`https://viacep.com.br/ws/{cep}/json/`): gratuito, sem chave e amplamente usado. Somente a API o chama; o front-end conversa apenas com a API. URL base e timeout (5 s) ficam em `appsettings.json`, seção `ViaCep`.

Como cada situação é tratada:

- **Formato inválido** (não tem 8 dígitos): a API responde `400` sem chamar o ViaCEP. O front-end já barra antes de enviar.
- **CEP inexistente**: o ViaCEP responde `200` com `{"erro": "true"}` (ou `true` em versões antigas). A API traduz para `404` com a mensagem "CEP 99999-999 não encontrado".
- **Falha do serviço** (rede, timeout, status 5xx, resposta que não é JSON): a API responde `503` e registra o erro em log. O front-end mostra a mensagem, oferece "Tentar de novo" e **libera os campos de endereço para preenchimento manual**, para que o cadastro não fique bloqueado por indisponibilidade externa.
- **API fora do ar**: o front-end informa que não conseguiu conectar à API no endereço configurado.

## Estrutura e decisões de projeto

```
backend/
  CadastroClientes.slnx
  src/
    CadastroClientes.Domain          entidade Cliente
    CadastroClientes.Application     DTOs, validação, serviços e interfaces (portas)
    CadastroClientes.Infrastructure  EF Core + SQLite, repositório, cliente HTTP do ViaCEP
    CadastroClientes.Api             controllers, configuração, CORS, Data/clientes.db
  tests/CadastroClientes.Tests       xUnit
database/schema.sql                  script que gerou o banco versionado
frontend/                            React 19 + TypeScript + Vite
```

**Camadas e dependências.** A dependência aponta para dentro: Api → Application/Infrastructure → Domain. A Application define as interfaces `IClienteRepository` e `IProvedorCep`, e a Infrastructure as implementa. Cada camada registra os próprios serviços (`AddApplication()`, `AddInfrastructure()`), e o `Program.cs` só os compõe via injeção de dependência.

**HttpClient com IHttpClientFactory.** O `ViaCepProvedor` é um *typed client* registrado com `AddHttpClient<IProvedorCep, ViaCepProvedor>()`. A fábrica gerencia o ciclo de vida dos handlers (evita esgotamento de sockets e problemas de DNS), e base URL e timeout vêm de configuração. Trocar o ViaCEP pela BrasilAPI exige apenas outra implementação de `IProvedorCep`.

**Banco versionado.** `backend/src/CadastroClientes.Api/Data/clientes.db` já contém a tabela `Clientes` (gerado a partir de `database/schema.sql`, que também traz restrições `CHECK`). Não há migrations a aplicar. Caminhos relativos do SQLite são resolvidos a partir da pasta do projeto da API, e o `.csproj` define `RunWorkingDirectory`, então o banco versionado é usado mesmo se `dotnet run --project` for chamado de outra pasta. `EnsureCreated()` existe só como rede de segurança: não altera um banco existente e recria a estrutura caso o arquivo seja apagado. O `.gitignore` exclui `bin`, `obj`, `node_modules` e os arquivos temporários do SQLite (`-wal`, `-shm`, `-journal`), mas não o `.db`.

**Validação nos dois lados, com as mesmas regras.** Back-end (`Application/Common/Formatos.cs` e `ClienteValidator.cs`) e front-end (`src/utils/formatos.ts`) aplicam:

- nome obrigatório, de 2 a 100 caracteres;
- telefone com DDD: fixo com 10 dígitos (número começando de 2 a 5) ou celular com 11 dígitos (começando com 9); máscara opcional;
- CEP com 8 dígitos, com ou sem hífen;
- logradouro, número (aceita "S/N"), cidade e UF obrigatórios; UF validada contra a lista de estados; bairro e complemento opcionais (há CEPs gerais de cidade sem bairro).

O validador próprio devolve erros por campo em camelCase, que o front-end exibe ao lado de cada campo. Por isso as propriedades do DTO de entrada são anuláveis: assim a validação implícita do ASP.NET Core (com mensagens em inglês) não interfere.

**Normalização.** Telefone e CEP são gravados apenas com dígitos, a UF em maiúsculas e campos opcionais vazios como `NULL`. A formatação com máscara é responsabilidade da interface.

**Endereço vindo do CEP fica bloqueado para edição.** Os campos preenchidos pela consulta ficam somente leitura, evitando divergência entre CEP e endereço. Ficam editáveis quando o CEP é geral da cidade (o ViaCEP não traz logradouro e bairro) ou quando o serviço de CEP falhou.

**O que a API confia no envio.** No `POST`, a API valida formato e obrigatoriedade, mas não consulta o ViaCEP de novo. Assim o cadastro continua possível com o serviço externo fora do ar (com endereço digitado). A alternativa, reconsultar o CEP no salvamento para garantir consistência, trocaria essa disponibilidade por integridade; ficou registrada como possível evolução.

**Front-end.** React com TypeScript, sem bibliotecas além do React: `fetch` encapsulado em `src/api/clientesApi.ts`, que converte respostas ProblemDetails em erros tipados. A consulta de CEP dispara ao completar os 8 dígitos, cancela requisições anteriores com `AbortController` e leva o foco ao campo número. A lista é atualizada na hora após o cadastro, sem recarregar. A interface é responsiva, acessível por teclado, com mensagens ligadas aos campos (`aria-describedby`) e suporte a modo escuro.

## Possíveis evoluções

Fallback automático para a BrasilAPI quando o ViaCEP falhar (outra implementação de `IProvedorCep` com um decorator), políticas de retry/circuit breaker com `Microsoft.Extensions.Http.Resilience`, cache das consultas de CEP, paginação da listagem e testes de integração com `WebApplicationFactory`.
