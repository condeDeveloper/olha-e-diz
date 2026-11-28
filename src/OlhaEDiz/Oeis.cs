namespace Conde.OlhaEDiz;

/// <summary>Gabaritos da OEIS, copiados por programa dos registros publicados.</summary>
public static class Oeis
{
    /// <summary>A005341: comprimento do termo n, n = 1..70, partindo de 1.</summary>
    public static readonly long[] Comprimentos =
    {
        0, // posicao 0 nao usada
        1, 2, 2, 4, 6, 6, 8, 10, 14, 20, 26, 34, 46, 62, 78, 102, 134, 176, 226, 302, 408, 528,
        678, 904, 1182, 1540, 2012, 2606, 3410, 4462, 5808, 7586, 9898, 12884, 16774, 21890,
        28528, 37158, 48410, 63138, 82350, 107312, 139984, 182376, 237746, 310036, 403966,
        526646, 686646, 894810, 1166642, 1520986, 1982710, 2584304, 3369156, 4391702, 5724486,
        7462860, 9727930, 12680852, 16530884, 21549544, 28091184, 36619162, 47736936, 62226614,
        81117366, 105745224, 137842560, 179691598,
    };

    /// <summary>A014715: os primeiros 40 algarismos da constante de Conway, 1,3035772690...</summary>
    public const string Conway = "1303577269034296391257099112152551890730";
}
