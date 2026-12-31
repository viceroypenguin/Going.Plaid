namespace Going.Plaid.Entity;

/// <summary>
/// <para>An officer the data provider attributes to the business.</para>
/// </summary>
public record BusinessDetailOfficer
{
	/// <summary>
	/// <para>The officer's name, as the data provider reported it. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; } = default!;

	/// <summary>
	/// <para>The officer's titles, as the data provider reported them.</para>
	/// </summary>
	[JsonPropertyName("titles")]
	public IReadOnlyList<string> Titles { get; init; } = default!;

	/// <summary>
	/// <para>The US states the officer is registered in, as subdivision codes such as <c>IN</c>.</para>
	/// </summary>
	[JsonPropertyName("jurisdictions")]
	public IReadOnlyList<string> Jurisdictions { get; init; } = default!;

	/// <summary>
	/// <para>Where the data provider found the officer. Empty when the provider did not say.</para>
	/// </summary>
	[JsonPropertyName("sources")]
	public IReadOnlyList<Entity.BusinessEntitySource> Sources { get; init; } = default!;

}
