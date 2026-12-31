namespace Going.Plaid.Entity;

/// <summary>
/// <para>An SEC EDGAR registration the data provider linked to the business.</para>
/// </summary>
public record BusinessSECRegistration
{
	/// <summary>
	/// <para>The registrant's SEC Central Index Key (CIK). <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("cik")]
	public string? Cik { get; init; } = default!;

	/// <summary>
	/// <para>The registrant's ticker symbols. Empty when the registrant has no listed securities.</para>
	/// </summary>
	[JsonPropertyName("tickers")]
	public IReadOnlyList<string> Tickers { get; init; } = default!;

	/// <summary>
	/// <para>The exchanges the registrant's securities trade on. Empty when the registrant has no listed securities.</para>
	/// </summary>
	[JsonPropertyName("exchanges")]
	public IReadOnlyList<string> Exchanges { get; init; } = default!;

	/// <summary>
	/// <para>The registrant's page on SEC EDGAR. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("edgar_url")]
	public string? EdgarUrl { get; init; } = default!;

}
