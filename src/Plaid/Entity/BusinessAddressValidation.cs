namespace Going.Plaid.Entity;

/// <summary>
/// <para>How the data provider standardized and validated the submitted address. <c>null</c> when the provider returned neither a validation level nor a standardized address. Only US addresses are validated, so this is always <c>null</c> when the submitted address is outside the US. Postal validation does not establish that the business operates at the address.</para>
/// </summary>
public record BusinessAddressValidation
{
	/// <summary>
	/// <para>How completely the data provider validated the submitted address against postal records. <c>full</c>: the whole address, including any unit, matched a known deliverable address. <c>partial</c>: only part of the address matched, for example the building but not the suite. <c>invalid</c>: the address could not be matched to a known address. <c>null</c> when the provider returned a standardized address without a validation level.</para>
	/// </summary>
	[JsonPropertyName("level")]
	public Entity.BusinessAddressValidationLevel? Level { get; init; } = default!;

	/// <summary>
	/// <para>The submitted address as the data provider standardized it. <c>null</c> when the provider returned a validation level without a standardized address. The provider returns a single street line, so <c>street2</c> is always <c>null</c>. <c>country</c> is always <c>US</c>.</para>
	/// </summary>
	[JsonPropertyName("standardized_address")]
	public Entity.BusinessStandardizedAddress? StandardizedAddress { get; init; } = default!;

	/// <summary>
	/// <para>Delivery details for the standardized address, as reported by the data provider. <c>null</c> when <c>standardized_address</c> is <c>null</c>.</para>
	/// </summary>
	[JsonPropertyName("deliverability")]
	public Entity.BusinessAddressDeliverabilityNullable? Deliverability { get; init; } = default!;

}
