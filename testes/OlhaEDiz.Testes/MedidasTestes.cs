using Conde.OlhaEDiz;

namespace Conde.OlhaEDiz.Testes;

/// <summary>Todo numero do README esta preso aqui. Os valores sairam do medidor.</summary>
public class MedidasTestes
{
    [Theory]
    [InlineData(10, "1.4285714286", 1)]
    [InlineData(20, "1.3362831858", 2)]
    [InlineData(30, "1.3085043988", 3)]
    [InlineData(40, "1.3042346623", 3)]
    [InlineData(50, "1.3031605806", 4)]
    [InlineData(60, "1.3035509096", 5)]
    [InlineData(65, "1.3036053638", 4)]
    [InlineData(70, "1.3036002669", 4)]
    public void A_razao_contra_a_constante_de_Conway(int n, string razao, int certos)
    {
        Assert.Equal((razao, certos), Medidas.Razao(n));
    }

    [Fact]
    public void Os_algarismos_do_termo_70()
    {
        var v = Medidas.De1();
        Assert.Equal(179_691_598, v.Algarismos.Sum());
        Assert.Equal(88_959_717, v.Algarismos[1]);
        Assert.Equal(57_571_828, v.Algarismos[2]);
        Assert.Equal(33_160_053, v.Algarismos[3]);
        Assert.Equal(117_120_893, v.Corridas);
    }

    [Fact]
    public void Nunca_passa_de_3_nem_tem_333()
    {
        var v = Medidas.De1();
        Assert.Equal(3, v.MaiorAlgarismo);
        Assert.Equal(3, v.MaiorCorrida);
        Assert.Equal(5, v.PrimeiroTermoComCorrida3[1]);
        Assert.Equal(7, v.PrimeiroTermoComCorrida3[2]);
        Assert.Equal(0, v.PrimeiroTermoComCorrida3[3]);
    }

    [Fact]
    public void As_sementes_de_1_a_9999()
    {
        var s = Medidas.DeUmA9999();
        Assert.Equal(new[] { "22" }, s.Paradas);
        Assert.Equal(("1", 302L), (s.MenorEm20, s.MenorComp));
        Assert.Equal(("3030", 1500L), (s.MaiorEm20, s.MaiorComp));
        Assert.Equal(9_747, s.ComAlgarismoAlto);
    }
}
