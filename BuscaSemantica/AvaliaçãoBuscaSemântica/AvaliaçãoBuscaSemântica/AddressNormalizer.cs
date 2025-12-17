
using System.Text;
using System.Text.RegularExpressions;

public class AddressNormalizer
{
    public string NormalizeLogradouroOnly(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var s = RemoveAccents(input.ToLowerInvariant());

        // Troca separadores por espaço
        s = s.Replace("-", " ").Replace("/", " ");

        // Remove pontuação residual
        s = Regex.Replace(s, @"[^\w\s]", " ");

        // Padroniza abreviações
        s = StandardizeAbbreviations(s);

        // Remove termos de cidade/UF comuns (você pode expandir conforme sua base)
        s = RemoveCityUfTokens(s);

        // Remove complementos (ap, apt, bloco, cj, sala, fundos)
        s = Regex.Replace(s, @"\b(apto?|apt|ap|bloco|bl|conjunto|cj|sala|sl|fundos|fds)\b", " ", RegexOptions.IgnoreCase);

        // Corta em primeiro token numérico (ignorar número)
        s = CutAtFirstNumberToken(s);

        // Remove números remanescentes (se houver)
        s = Regex.Replace(s, @"\b\d+[a-z]?\b", " ");

        // Colapsa espaços e trim
        s = Regex.Replace(s, @"\s+", " ").Trim();

        return s;
    }

    private static string StandardizeAbbreviations(string s)
    {
        s = Regex.Replace(s, @"\bruas?\b", "r", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\br\.?\b", "r", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bavenidas?\b", "av", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bav\.?\b", "av", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\btravessas?\b", "tv", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\btv\.?\b", "tv", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bpracas?\b", "pc", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bpc\.?\b", "pc", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\balamedas?\b", "al", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bal\.?\b", "al", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\brodovias?\b", "rod", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\brod\.?\b", "rod", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bestradas?\b", "est", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\best\.?\b", "est", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bpra(c|ç)a(s)?\b", "pc", RegexOptions.IgnoreCase);
        return s;
    }

    private static string RemoveCityUfTokens(string s)
    {
        // Remoção simples de tokens de cidade/UF recorrentes (expanda conforme necessário)
        s = Regex.Replace(s, @"\bs[ãa]o\s+paulo\b", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bsp\b", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\brio\s+de\s+janeiro\b", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\brj\b", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bminas\s+gerais\b", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bmg\b", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bparan[aá]\b", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\bpr\b", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\brio\s+grande\s+do\s+sul\b", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\brs\b", " ", RegexOptions.IgnoreCase);
        return s;
    }

    private static string CutAtFirstNumberToken(string s)
    {
        var tokens = Regex.Split(s, @"\s+");
        var kept = new List<string>();
        foreach (var t in tokens)
        {
            if (Regex.IsMatch(t, @"^\d"))
                break; // corta antes do primeiro token numérico
            kept.Add(t);
        }
        return string.Join(" ", kept);
    }

    private static string RemoveAccents(string texto)
    {
        var normalized = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(texto.Length);
        foreach (var c in normalized)
        {
            var cat = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
            if (cat != System.Globalization.UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}

