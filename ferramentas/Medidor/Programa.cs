using System.Diagnostics;
using Conde.OlhaEDiz;

if (args.Length == 0)
{
    Console.WriteLine("medidor <comprimentos|conway|algarismos|sementes|juiz|tudo>");
    return 1;
}

var relogio = Stopwatch.StartNew();
bool falhou = false;
switch (args[0])
{
    case "comprimentos": Comprimentos(); break;
    case "conway": Conway(); break;
    case "algarismos": Algarismos(); break;
    case "sementes": Sementes(); break;
    case "juiz": JuizPorCorridas(); break;
    case "tudo": Comprimentos(); Conway(); Algarismos(); Sementes(); JuizPorCorridas(); break;
    default:
        Console.WriteLine($"nao conheco '{args[0]}'");
        return 1;
}
Console.WriteLine($"({relogio.Elapsed.TotalSeconds:F1} s)");
return falhou ? 1 : 0;

void Comprimentos()
{
    var c = Medidas.De1().Comprimentos;
    int batem = 0;
    for (int n = 1; n <= Medidas.Ate; n++) if (c[n] == Oeis.Comprimentos[n]) batem++;
    if (batem != Medidas.Ate) falhou = true;
    Console.WriteLine($"comprimentos dos termos 1 a {Medidas.Ate} contra a A005341: {batem} de {Medidas.Ate} batem");
    foreach (int n in new[] { 10, 20, 30, 40, 50, 60, 70 })
        Console.WriteLine($"  termo {n,2}: {c[n],13:N0} algarismos");
}

void Conway()
{
    Console.WriteLine($"L(n)/L(n-1) contra a constante de Conway (A014715: {Oeis.Conway[0]},{Oeis.Conway[1..12]}...)");
    Console.WriteLine(" n   razao          algarismos certos");
    foreach (int n in new[] { 10, 20, 30, 40, 50, 60, 65, 70 })
    {
        var (r, certos) = Medidas.Razao(n);
        Console.WriteLine($"{n,2}   {r}   {certos}");
    }
}

void Algarismos()
{
    var v = Medidas.De1();
    long tot = v.Algarismos.Sum();
    Console.WriteLine($"termo {Medidas.Ate}: {tot:N0} algarismos em {v.Corridas:N0} corridas");
    for (int d = 1; d <= 3; d++)
        Console.WriteLine($"  {d}: {v.Algarismos[d],13:N0}  ({100.0 * v.Algarismos[d] / tot:F4}%)");
    Console.WriteLine($"em todos os termos de 1 a {Medidas.Ate}: maior algarismo {v.MaiorAlgarismo}, maior corrida {v.MaiorCorrida}");
    Console.WriteLine($"primeiro termo com 111: {v.PrimeiroTermoComCorrida3[1]}, com 222: {v.PrimeiroTermoComCorrida3[2]}, com 333: {(v.PrimeiroTermoComCorrida3[3] == 0 ? "nunca" : v.PrimeiroTermoComCorrida3[3].ToString())}");
}

void Sementes()
{
    var s = Medidas.DeUmA9999();
    Console.WriteLine($"sementes de 1 a {s.Total}, 20 termos cada");
    Console.WriteLine($"  nao mudam nunca: {string.Join(", ", s.Paradas)}");
    Console.WriteLine($"  termo 20 mais curto: semente {s.MenorEm20}, {s.MenorComp:N0} algarismos");
    Console.WriteLine($"  termo 20 mais comprido: semente {s.MaiorEm20}, {s.MaiorComp:N0} algarismos");
    Console.WriteLine($"  com algarismo de 4 a 9 no termo 20: {s.ComAlgarismoAlto:N0}");
}

void JuizPorCorridas()
{
    const int n = 60;
    var a = Sequencia.Comprimentos("1", n);
    var b = Corridas.Comprimentos("1", n);
    int div = 0;
    for (int k = 1; k <= n; k++) if (a[k] != b[k]) div++;
    if (div != 0) falhou = true;
    Console.WriteLine($"por bytes contra por corridas, termos 1 a {n} partindo de 1: {div} divergencias");
    int divS = 0, sementes = 0;
    for (int s = 1; s <= 9999; s += 13)
    {
        sementes++;
        var x = Sequencia.Comprimentos(s.ToString(), 25);
        var y = Corridas.Comprimentos(s.ToString(), 25);
        if (!x.SequenceEqual(y)) divS++;
    }
    if (divS != 0) falhou = true;
    Console.WriteLine($"{sementes} sementes, 25 termos cada: {divS} divergencias");
}
