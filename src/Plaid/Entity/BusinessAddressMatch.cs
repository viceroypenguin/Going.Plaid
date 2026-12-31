namespace Going.Plaid.Entity;

/// <summary>
/// <para>How the submitted address matched data provider records, and how the provider validated it. <c>summary</c> describes matching the submitted address to business records. <c>validation</c> describes standardization and validation against postal records.</para>
/// </summary>
public record BusinessAddressMatch
{
	/// <summary>
	/// <para>An enum indicating the match type between the submitted input data and data checked against an external data source.</para>
	/// </summary>
	[JsonPropertyName("summary")]
	public Entity.MatchSummaryCode Summary { get; init; } = default!;

	/// <summary>
	/// <para>How the data provider standardized and validated the submitted address. <c>null</c> when the provider returned neither a validation level nor a standardized address. Only US addresses are validated, so this is always <c>null</c> when the submitted address is outside the US. Postal validation does not establish that the business operates at the address.</para>
	/// </summary>
	[JsonPropertyName("validation")]
	public Entity.BusinessAddressValidation? Validation { get; init; } = default!;

}
