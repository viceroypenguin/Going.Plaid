namespace Going.Plaid.Entity;

/// <summary>
/// <para>A transfer limit amount and its currency.</para>
/// </summary>
public record UserTransferLimitAmount
{
	/// <summary>
	/// <para>The limit in dollars, formatted as a decimal string with two digits of precision (for example, <c>"150.25"</c> represents $150.25).</para>
	/// </summary>
	[JsonPropertyName("value")]
	public string Value { get; init; } = default!;

	/// <summary>
	/// <para>The ISO-4217 currency code of the limit. Currently always <c>USD</c>.</para>
	/// </summary>
	[JsonPropertyName("iso_currency_code")]
	public string IsoCurrencyCode { get; init; } = default!;

}
