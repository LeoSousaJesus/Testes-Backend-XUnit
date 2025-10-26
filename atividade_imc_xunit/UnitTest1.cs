using Xunit;
using imc;

namespace atividade_imc_xunit
{
    public class UnitTest1
    {
        [Fact]
        public void Teste_Calculo_IMC()
        {
            double imc_previsto = 20.76;
            IMC i = new IMC();
            i.peso = 60;
            i.altura = 1.70;
            i.Calcular_IMC();
            Assert.Equal(imc_previsto, i.imc);
        }

        [Theory]
        [InlineData(80, 1.60, "Obesidade Grau I")]
        [InlineData(60, 1.70, "Peso normal")]
        [InlineData(45, 1.70, "Abaixo do peso")]
        [InlineData(90, 1.75, "Sobrepeso")]
        [InlineData(100, 1.65, "Obesidade Grau II")]
        [InlineData(120, 1.70, "Obesidade Grau III")]
        public void Teste_Categoria_IMC(double peso, double altura, string categoriaEsperada)
        {
            IMC i = new IMC();
            i.peso = peso;
            i.altura = altura;
            i.Calcular_IMC();
            i.Classificar_IMC();
            Assert.Equal(categoriaEsperada, i.categoria);
        }
    }
}
