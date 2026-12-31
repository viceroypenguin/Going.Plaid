namespace Going.Plaid.Entity;

/// <summary>
/// <para>The user's current per-transaction guarantee limit. A zero-dollar limit is returned with a value of <c>"0.00"</c>.</para>
/// </summary>
public record UserGuaranteeLimitsTransactionLimitObject
{
	/// <summary>
	/// <para>The limit in dollars, formatted as a decimal string with two digits of precision (for example, <c>"150.25"</c> represents $150.25).</para>
	/// </summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; } = default!;

	/// <summary>
	/// <para>The ISO-4217 currency code of the limit. Currently always <c>USD</c>.</para>
	/// </summary>
	[JsonPropertyName("iso_currency_code")]
	public string? IsoCurrencyCode { get; init; } = default!;

}
