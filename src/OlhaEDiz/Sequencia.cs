namespace Conde.OlhaEDiz;

/// <summary>
/// Olha e diz (look-and-say): cada termo descreve o anterior em voz alta.
/// 1 -> "um 1" = 11 -> "dois 1" = 21 -> "um 2, um 1" = 1211 -> 111221 -> 312211 -> ...
/// Os termos sao vetores de bytes (um algarismo por byte), porque o termo 70 tem 180 milhoes.
/// </summary>
public static class Sequencia
{
    /// <summary>O termo seguinte. Corrida de mais de 9 iguais nao cabe num algarismo e e recusada.</summary>
    public static byte[] Proximo(byte[] termo)
    {
        // primeira passada: o tamanho (2 por corrida), para alocar uma vez so
        int corridas = 0;
        for (int i = 0; i < termo.Length; i++)
            if (i == 0 || termo[i] != termo[i - 1]) corridas++;
        var saida = new byte[2 * corridas];
        int o = 0;
        for (int i = 0; i < termo.Length;)
        {
            int j = i;
            while (j < termo.Length && termo[j] == termo[i]) j++;
            if (j - i > 9) throw new InvalidOperationException($"corrida de {j - i} iguais");
            saida[o++] = (byte)(j - i);
            saida[o++] = termo[i];
            i = j;
        }
        return saida;
    }

    public static byte[] DeTexto(string s) => s.Select(c => (byte)(c - '0')).ToArray();

    public static string Texto(byte[] t) => string.Concat(t.Select(b => (char)('0' + b)));

    /// <summary>Os comprimentos dos termos 1..n, a partir da semente (o termo 1).</summary>
    public static long[] Comprimentos(string semente, int n, Action<int, byte[]>? cadaTermo = null)
    {
        var c = new long[n + 1];
        var t = DeTexto(semente);
        for (int k = 1; k <= n; k++)
        {
            if (k > 1) t = Proximo(t);
            c[k] = t.Length;
            cadaTermo?.Invoke(k, t);
        }
        return c;
    }
}
