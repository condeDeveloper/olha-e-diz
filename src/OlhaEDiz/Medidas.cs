namespace Conde.OlhaEDiz;

/// <summary>Tudo que o README afirma sai daqui, e o MedidasTestes prende.</summary>
public static class Medidas
{
    public const int Ate = 70;

    public record Varredura(long[] Comprimentos, long[] Algarismos, int MaiorAlgarismo, int MaiorCorrida,
                            long Corridas, int[] PrimeiroTermoComCorrida3);

    static Varredura? _de1;
    static readonly object _trava = new();

    /// <summary>
    /// Os termos 1..70 a partir de 1, numa passada: os comprimentos, quantos de cada algarismo
    /// no termo 70, o maior algarismo e a maior corrida vistos em QUALQUER termo, as corridas
    /// do termo 70, e o primeiro termo em que aparece "111", "222" e "333".
    /// </summary>
    public static Varredura De1()
    {
        lock (_trava) return _de1 ??= Calcula();
    }

    static Varredura Calcula()
    {
        var alg = new long[10];
        int maiorAlg = 0, maiorCorrida = 0;
        long corridas = 0;
        var primeiro3 = new int[4];
        var c = Sequencia.Comprimentos("1", Ate, (k, t) =>
        {
            int corrida = 0;
            for (int i = 0; i < t.Length; i++)
            {
                corrida = i > 0 && t[i] == t[i - 1] ? corrida + 1 : 1;
                if (corrida > maiorCorrida) maiorCorrida = corrida;
                if (t[i] > maiorAlg) maiorAlg = t[i];
                if (corrida == 3 && t[i] <= 3 && primeiro3[t[i]] == 0) primeiro3[t[i]] = k;
                if (k == Ate)
                {
                    alg[t[i]]++;
                    if (corrida == 1) corridas++;
                }
            }
        });
        return new Varredura(c, alg, maiorAlg, maiorCorrida, corridas, primeiro3);
    }

    /// <summary>
    /// L(n)/L(n-1) em decimal com 28 casas e quantos algarismos iniciais batem com a
    /// constante de Conway (contando o 1 da frente).
    /// </summary>
    public static (string razao, int certos) Razao(int n)
    {
        var c = De1().Comprimentos;
        decimal r = (decimal)c[n] / c[n - 1];
        string s = r.ToString("0.0000000000000000000000000", System.Globalization.CultureInfo.InvariantCulture).Replace(".", "");
        int certos = 0;
        while (certos < s.Length && certos < Oeis.Conway.Length && s[certos] == Oeis.Conway[certos]) certos++;
        return (r.ToString("0.0000000000", System.Globalization.CultureInfo.InvariantCulture), certos);
    }

    public record Sementes(int Total, List<string> Paradas, string MenorEm20, long MenorComp, string MaiorEm20, long MaiorComp,
                           int ComAlgarismoAlto);

    /// <summary>
    /// Cada semente de 1 a 9999, 20 termos: as que nao mudam (termo 2 = termo 1), a de termo 20
    /// mais curto e a de mais comprido (fora as paradas), e quantas tem algarismo de 4 a 9 no termo 20.
    /// </summary>
    public static Sementes DeUmA9999()
    {
        var paradas = new List<string>();
        string menor = "", maior = "";
        long menorC = long.MaxValue, maiorC = 0;
        int altos = 0;
        for (int s = 1; s <= 9999; s++)
        {
            string sem = s.ToString();
            var t = Sequencia.DeTexto(sem);
            var t2 = Sequencia.Proximo(t);
            if (t2.AsSpan().SequenceEqual(t)) { paradas.Add(sem); continue; }
            for (int k = 3; k <= 20; k++) t2 = Sequencia.Proximo(t2);
            if (t2.Length < menorC) { menorC = t2.Length; menor = sem; }
            if (t2.Length > maiorC) { maiorC = t2.Length; maior = sem; }
            if (t2.Any(b => b >= 4)) altos++;
        }
        return new Sementes(9999, paradas, menor, menorC, maior, maiorC, altos);
    }
}
