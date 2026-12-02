using System.Text.RegularExpressions;

namespace CadastroClientes.Application.Common;

/// <summary>
/// Regras de formato compartilhadas (as mesmas regras existem no front-end).
/// </summary>
public static partial class Formatos
{
    public static readonly IReadOnlySet<string> Ufs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA",
        "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO"
    };

    public static string SomenteDigitos(string? valor) =>
        valor is null ? string.Empty : NaoDigito().Replace(valor, string.Empty);

    /// <summary>Aceita "01310100" ou "01310-100" (com espaços nas pontas).</summary>
    public static bool CepValido(string? cep) =>
        cep is not null && CepRegex().IsMatch(cep.Trim());

    /// <summary>
    /// Telefone brasileiro com DDD: fixo com 10 dígitos (número começando em 2 a 5)
    /// ou celular com 11 dígitos (número começando em 9). Máscara é opcional.
    /// </summary>
    public static bool TelefoneValido(string? telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone) || !TelefoneCaracteresPermitidos().IsMatch(telefone))
            return false;

        var d = SomenteDigitos(telefone);
        if (d.Length is not (10 or 11)) return false;
        if (d[0] == '0' || d[1] == '0') return false; // DDD de 11 a 99

        return d.Length == 11 ? d[2] == '9' : d[2] is >= '2' and <= '5';
    }

    public static string FormatarCep(string cep)
    {
        var d = SomenteDigitos(cep);
        return d.Length == 8 ? $"{d[..5]}-{d[5..]}" : cep;
    }

    [GeneratedRegex(@"\D")]
    private static partial Regex NaoDigito();

    [GeneratedRegex(@"^\d{5}-?\d{3}$")]
    private static partial Regex CepRegex();

    [GeneratedRegex(@"^[\d\s()+\-]+$")]
    private static partial Regex TelefoneCaracteresPermitidos();
}
