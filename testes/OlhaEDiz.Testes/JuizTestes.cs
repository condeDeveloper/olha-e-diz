using Conde.OlhaEDiz;

namespace Conde.OlhaEDiz.Testes;

public class JuizTestes
{
    [Fact]
    public void Por_corridas_e_por_bytes_dao_os_mesmos_comprimentos_ate_o_termo_55()
    {
        Assert.Equal(Sequencia.Comprimentos("1", 55), Corridas.Comprimentos("1", 55));
    }

    [Fact]
    public void Por_corridas_bate_em_sementes_espalhadas()
    {
        for (int s = 1; s <= 9999; s += 97)
            Assert.Equal(Sequencia.Comprimentos(s.ToString(), 22), Corridas.Comprimentos(s.ToString(), 22));
    }

    [Fact]
    public void Os_setenta_comprimentos_batem_com_a_A005341()
    {
        Assert.Equal(Oeis.Comprimentos, Medidas.De1().Comprimentos);
    }

    [Fact]
    public void Corridas_juntam_vizinhos_iguais()
    {
        // "1211" -> um 1, um 2, dois 1 = "111221": corridas 111 / 22 / 1
        var t = Corridas.Proximo(Corridas.DeTexto("1211"));
        Assert.Equal(new byte[] { 3, 2, 1 }, t.quantos);
        Assert.Equal(new byte[] { 1, 2, 1 }, t.qual);
    }
}
