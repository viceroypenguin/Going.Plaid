namespace Going.Plaid.Entity;

/// <summary>
/// <para>The registered agent the data provider listed on the registration. <c>null</c> when the provider listed none.</para>
/// </summary>
public record BusinessRegisteredAgent
{
	/// <summary>
	/// <para>The registered agent's name. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; } = default!;

	/// <summary>
	/// <para>An address the data provider listed on a registration, for the registration itself or for its registered agent. <c>null</c> when the provider listed none. The provider returns a single street line, so <c>street2</c> is always <c>null</c>. <c>country</c> is always <c>US</c>.</para>
	/// </summary>
	[JsonPropertyName("address")]
	public Entity.BusinessRegistrationAddressNullable? Address { get; init; } = default!;

}
