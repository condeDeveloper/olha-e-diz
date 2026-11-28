using Conde.OlhaEDiz;

namespace Conde.OlhaEDiz.Testes;

public class SequenciaTestes
{
    [Fact]
    public void Os_primeiros_termos_sao_os_da_A005150()
    {
        // campo "data" da A005150, copiado por programa
        string[] oeis = { "1", "11", "21", "1211", "111221", "312211", "13112221", "1113213211", "31131211131221", "13211311123113112211" };
        var t = Sequencia.DeTexto("1");
        foreach (var esperado in oeis)
        {
            Assert.Equal(esperado, Sequencia.Texto(t));
            t = Sequencia.Proximo(t);
        }
    }

    [Fact]
    public void O_22_descreve_a_si_mesmo()
    {
        Assert.Equal("22", Sequencia.Texto(Sequencia.Proximo(Sequencia.DeTexto("22"))));
    }

    [Fact]
    public void Corrida_de_dez_iguais_e_recusada()
    {
        Assert.Throws<InvalidOperationException>(() => Sequencia.Proximo(Sequencia.DeTexto("1111111111")));
    }

    [Fact]
    public void O_ultimo_algarismo_da_semente_nunca_muda()
    {
        var t = Sequencia.DeTexto("7");
        for (int k = 0; k < 20; k++)
        {
            t = Sequencia.Proximo(t);
            Assert.Equal(7, t[^1]);
        }
    }

    [Fact]
    public void O_comprimento_do_termo_e_o_dobro_das_corridas_do_anterior()
    {
        var v = Medidas.De1();
        Assert.Equal(234_241_786, 2 * v.Corridas);   // A005341(71)
    }
}
