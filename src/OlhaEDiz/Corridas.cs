namespace Conde.OlhaEDiz;

/// <summary>
/// O juiz: o mesmo jogo sem nunca escrever o termo por extenso. Um termo e guardado como a
/// lista das suas corridas (quantos, qual). O termo seguinte e "quantos, qual, quantos, qual...",
/// e as corridas dele saem direto dessa leitura, juntando vizinhos iguais. Nao chama
/// nada de <see cref="Sequencia"/>.
/// </summary>
public static class Corridas
{
    public static (List<byte> quantos, List<byte> qual) DeTexto(string s)
    {
        var q = new List<byte>();
        var d = new List<byte>();
        foreach (char ch in s)
        {
            byte v = (byte)(ch - '0');
            if (d.Count > 0 && d[^1] == v) q[^1]++;
            else { q.Add(1); d.Add(v); }
        }
        return (q, d);
    }

    public static (List<byte> quantos, List<byte> qual) Proximo((List<byte> quantos, List<byte> qual) t)
    {
        var q = new List<byte>(t.quantos.Count * 2);
        var d = new List<byte>(t.quantos.Count * 2);
        void Poe(byte v)
        {
            if (d.Count > 0 && d[^1] == v) q[^1]++;
            else { q.Add(1); d.Add(v); }
        }
        for (int i = 0; i < t.quantos.Count; i++)
        {
            Poe(t.quantos[i]);
            Poe(t.qual[i]);
        }
        return (q, d);
    }

    /// <summary>Comprimento do termo = 2 x numero de corridas do anterior; aqui soma-se o que se guardou.</summary>
    public static long Comprimento((List<byte> quantos, List<byte> qual) t)
    {
        long s = 0;
        foreach (var x in t.quantos) s += x;
        return s;
    }

    public static long[] Comprimentos(string semente, int n)
    {
        var c = new long[n + 1];
        var t = DeTexto(semente);
        for (int k = 1; k <= n; k++)
        {
            if (k > 1) t = Proximo(t);
            c[k] = Comprimento(t);
        }
        return c;
    }
}
