using Exkyn.Core.Extensions;

namespace Exkyn.Core.Tests.Extensions
{
	public class TrimOrNullExtensionTests
	{
		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		[InlineData("     ")]
		[InlineData("\t")]
		[InlineData("\r\n")]
		[InlineData(" \t \r\n ")]
		public void TrimOrNull_DeveRetornarNull_QuandoValorForNuloVazioOuApenasEspacos(string? input)
		{
			// Act
			var result = input.TrimOrNull();

			// Assert
			Assert.Null(result);
		}

		[Theory]
		[InlineData("Flux Hub", "Flux Hub")]
		[InlineData("   Flux Hub", "Flux Hub")]
		[InlineData("Flux Hub   ", "Flux Hub")]
		[InlineData("   Flux Hub   ", "Flux Hub")]
		[InlineData("\t Flux Hub \r\n", "Flux Hub")]
		[InlineData("  Flux   Hub  ", "Flux   Hub")]
		public void TrimOrNull_DeveRetornarStringSemEspacosNasExtremidades_QuandoValorForValido(string input, string expected)
		{
			// Act
			var result = input.TrimOrNull();

			// Assert
			Assert.Equal(expected, result);
		}
	}
}