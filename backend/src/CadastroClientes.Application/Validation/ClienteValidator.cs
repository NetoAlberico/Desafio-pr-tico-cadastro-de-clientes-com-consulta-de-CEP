using CadastroClientes.Application.Common;
using CadastroClientes.Application.Dtos;

namespace CadastroClientes.Application.Validation;

/// <summary>
/// Valida o cadastro de cliente. As chaves dos erros seguem o nome dos campos
/// em camelCase para o front-end associar cada mensagem ao campo certo.
/// </summary>
public static class ClienteValidator
{
    public const int NomeMax = 100;
    public const int LogradouroMax = 150;
    public const int NumeroMax = 10;
    public const int ComplementoMax = 60;
    public const int BairroMax = 100;
    public const int CidadeMax = 100;

    public static IDictionary<string, string[]> Validar(CriarClienteRequest r)
    {
        var erros = new Dictionary<string, List<string>>();
        void Erro(string campo, string msg)
        {
            if (!erros.TryGetValue(campo, out var lista)) erros[campo] = lista = [];
            lista.Add(msg);
        }

        var nome = r.Nome?.Trim();
        if (string.IsNullOrEmpty(nome)) Erro("nome", "Informe o nome.");
        else if (nome.Length < 2) Erro("nome", "O nome deve ter pelo menos 2 caracteres.");
        else if (nome.Length > NomeMax) Erro("nome", $"O nome deve ter no máximo {NomeMax} caracteres.");

        if (string.IsNullOrWhiteSpace(r.Telefone)) Erro("telefone", "Informe o telefone.");
        else if (!Formatos.TelefoneValido(r.Telefone))
            Erro("telefone", "Telefone inválido. Use DDD + número, por exemplo (11) 98765-4321 ou (11) 3456-7890.");

        if (string.IsNullOrWhiteSpace(r.Cep)) Erro("cep", "Informe o CEP.");
        else if (!Formatos.CepValido(r.Cep)) Erro("cep", "CEP inválido. Informe 8 dígitos, por exemplo 01310-100.");

        Obrigatorio(r.Logradouro, "logradouro", "Informe o logradouro.", LogradouroMax);
        Obrigatorio(r.Numero, "numero", "Informe o número ou S/N.", NumeroMax);
        Obrigatorio(r.Cidade, "cidade", "Informe a cidade.", CidadeMax);
        Opcional(r.Complemento, "complemento", ComplementoMax);
        Opcional(r.Bairro, "bairro", BairroMax);

        if (string.IsNullOrWhiteSpace(r.Uf)) Erro("uf", "Informe a UF.");
        else if (!Formatos.Ufs.Contains(r.Uf.Trim())) Erro("uf", "UF inválida.");

        return erros.ToDictionary(e => e.Key, e => e.Value.ToArray());

        void Obrigatorio(string? valor, string campo, string msgVazio, int max)
        {
            if (string.IsNullOrWhiteSpace(valor)) Erro(campo, msgVazio);
            else Opcional(valor, campo, max);
        }

        void Opcional(string? valor, string campo, int max)
        {
            if (valor is not null && valor.Trim().Length > max)
                Erro(campo, $"Máximo de {max} caracteres.");
        }
    }
}
