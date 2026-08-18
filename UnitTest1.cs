using Xunit;
using GitHubActions;
public class PruebasSuma
{
    [Fact]
    public void SumarDosNumeros_DeberiaRetornarValorCorrecto()
    {
        // Arrange (Preparar)
        int numeroA = 5;
        int numeroB = 10;

        // Act (Actuar)
        int resultado = Program.SumarDosNumeros(numeroA, numeroB);

        // Assert (Afirmar)
        Assert.Equal(125, resultado);
    }

    [Fact]
    public void SumarDosNumeros_ConNegativos_DeberiaRestarCorrectamente()
    {
        int resultado = Program.SumarDosNumeros(5, -3);
        Assert.Equal(2, resultado);
    }
}
