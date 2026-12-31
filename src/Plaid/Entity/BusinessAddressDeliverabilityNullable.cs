namespace Going.Plaid.Entity;

/// <summary>
/// <para>Delivery details for the standardized address, as reported by the data provider. <c>null</c> when <c>standardized_address</c> is <c>null</c>.</para>
/// </summary>
public record BusinessAddressDeliverabilityNullable
{
	/// <summary>
	/// <para>Whether the data provider reported the address as deliverable. <c>null</c> when the provider did not report it.</para>
	/// </summary>
	[JsonPropertyName("is_deliverable")]
	public bool? IsDeliverable { get; init; } = default!;

	/// <summary>
	/// <para>Whether the address is a Commercial Mail Receiving Agency (CMRA), such as a mailbox rental store. <c>null</c> when the provider did not report it.</para>
	/// </summary>
	[JsonPropertyName("is_cmra")]
	public bool? IsCmra { get; init; } = default!;

	/// <summary>
	/// <para>Whether the data provider classified the address as <c>residential</c> or <c>commercial</c>. <c>null</c> when the provider did not classify it.</para>
	/// </summary>
	[JsonPropertyName("residential_indicator")]
	public Entity.BusinessResidentialIndicator? ResidentialIndicator { get; init; } = default!;

	/// <summary>
	/// <para>The USPS record type of the delivery point at the address, as reported by the data provider. <c>street</c>: a street address. <c>firm</c>: an address assigned to a specific business. <c>general_delivery</c>: mail held at a post office for pickup. <c>high_rise</c>: a building with many units, such as an apartment or office building. <c>post_office</c>: a PO box. <c>rural_route</c>: a rural route or highway contract address. <c>null</c> when the provider did not report one.</para>
	/// </summary>
	[JsonPropertyName("delivery_type")]
	public Entity.BusinessDeliveryType? DeliveryType { get; init; } = default!;

}
