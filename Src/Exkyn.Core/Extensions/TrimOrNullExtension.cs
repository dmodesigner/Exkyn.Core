namespace Exkyn.Core.Extensions
{
	public static class TrimOrNullExtension
	{
		/// <summary>
		/// Remove espaços em branco no início e no fim da string. 
		/// Retorna <see langword="null"/> caso o valor seja nulo, vazio ou contenha apenas espaços em branco.
		/// </summary>
		/// <param name="value">Texto a ser tratado.</param>
		/// <returns>A string sem espaços nas extremidades ou <see langword="null"/>.</returns>
		public static string? TrimOrNull(this string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}
}