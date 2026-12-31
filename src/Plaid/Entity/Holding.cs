namespace Going.Plaid.Entity;

/// <summary>
/// <para>A securities holding at an institution.</para>
/// </summary>
public record Holding
{
	/// <summary>
	/// <para>The Plaid <c>account_id</c> associated with the holding.</para>
	/// </summary>
	[JsonPropertyName("account_id")]
	public string AccountId { get; init; } = default!;

	/// <summary>
	/// <para>The Plaid <c>security_id</c> associated with the holding. Security data is not specific to a user's account; any user who held the same security at the same financial institution at the same time would have identical security data. The <c>security_id</c> for the same security will typically be the same across different institutions, but this is not guaranteed. The <c>security_id</c> does not typically change, but may change if inherent details of the security change due to a corporate action, for example, in the event of a ticker symbol change or CUSIP change.</para>
	/// </summary>
	[JsonPropertyName("security_id")]
	public string SecurityId { get; init; } = default!;

	/// <summary>
	/// <para>The last price given by the institution for this security.</para>
	/// </summary>
	[JsonPropertyName("institution_price")]
	public decimal? InstitutionPrice { get; init; } = default!;

	/// <summary>
	/// <para>The date at which <c>institution_price</c> was current.</para>
	/// </summary>
	[JsonPropertyName("institution_price_as_of")]
	public DateOnly? InstitutionPriceAsOf { get; init; } = default!;

	/// <summary>
	/// <para>Date and time at which <c>institution_price</c> was current, in ISO 8601 format (YYYY-MM-DDTHH:mm:ssZ).</para>
	/// <para>This field is returned for select financial institutions and comes as provided by the institution. It may contain default time values (such as 00:00:00).</para>
	/// </summary>
	[JsonPropertyName("institution_price_datetime")]
	public DateTimeOffset? InstitutionPriceDatetime { get; init; } = default!;

	/// <summary>
	/// <para>The value of the holding, as reported by the institution.</para>
	/// </summary>
	[JsonPropertyName("institution_value")]
	public decimal? InstitutionValue { get; init; } = default!;

	/// <summary>
	/// <para>The total cost basis of the holding (e.g., the total amount spent to acquire all assets currently in the holding).</para>
	/// </summary>
	[JsonPropertyName("cost_basis")]
	public decimal? CostBasis { get; init; } = default!;

	/// <summary>
	/// <para>The total quantity of the asset held, as reported by the financial institution. If the security is an option, <c>quantity</c> will reflect the total number of options (typically the number of contracts multiplied by 100), not the number of contracts.</para>
	/// </summary>
	[JsonPropertyName("quantity")]
	public decimal? Quantity { get; init; } = default!;

	/// <summary>
	/// <para>The ISO-4217 currency code of the holding. Always <c>null</c> if <c>unofficial_currency_code</c> is non-<c>null</c>.</para>
	/// </summary>
	[JsonPropertyName("iso_currency_code")]
	public string? IsoCurrencyCode { get; init; } = default!;

	/// <summary>
	/// <para>The unofficial currency code associated with the holding. Always <c>null</c> if <c>iso_currency_code</c> is non-<c>null</c>. Unofficial currency codes are used for currencies that do not have official ISO currency codes, such as cryptocurrencies and the currencies of certain countries.</para>
	/// <para>See the <a href="https://plaid.com/docs/api/accounts#currency-code-schema">currency code schema</a> for a full listing of supported <c>unofficial_currency_code</c>s.</para>
	/// </summary>
	[JsonPropertyName("unofficial_currency_code")]
	public string? UnofficialCurrencyCode { get; init; } = default!;

	/// <summary>
	/// <para>The total quantity of vested assets held, as reported by the financial institution. Vested assets are only associated with <a href="https://plaid.com/docs/api/products/investments/#investments-holdings-get-response-securities-type">equities</a>.</para>
	/// </summary>
	[JsonPropertyName("vested_quantity")]
	public decimal? VestedQuantity { get; init; } = default!;

	/// <summary>
	/// <para>The value of the vested holdings as reported by the institution.</para>
	/// </summary>
	[JsonPropertyName("vested_value")]
	public decimal? VestedValue { get; init; } = default!;

	/// <summary>
	/// <para>Per-lot acquisition data for this holding. An empty array indicates that lot-level data is unavailable for this response. This field is omitted when using plaid-python earlier than 13.0.0.</para>
	/// </summary>
	[JsonPropertyName("tax_lots")]
	public IReadOnlyList<Entity.HoldingTaxLot> TaxLots { get; init; } = default!;

}
