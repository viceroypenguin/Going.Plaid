namespace Going.Plaid.Entity;

/// <summary>
/// <para>An address the data provider attributes to the business. The provider returns a single street line, so <c>street2</c> is always <c>null</c>. <c>country</c> is always <c>US</c>.</para>
/// </summary>
public record BusinessDetailAddress
{
	/// <summary>
	/// <para>Whether the data provider reported this as the business's primary address.</para>
	/// </summary>
	[JsonPropertyName("is_primary")]
	public bool IsPrimary { get; init; } = default!;

	/// <summary>
	/// <para>The primary street portion of an address. If an address is provided, this field will always be filled. A string with at least one non-whitespace alphabetical character, with a max length of 80 characters.</para>
	/// </summary>
	[JsonPropertyName("street")]
	public string? Street { get; init; } = default!;

	/// <summary>
	/// <para>Extra street information, like an apartment or suite number. If provided, a string with at least one non-whitespace character, with a max length of 50 characters.</para>
	/// </summary>
	[JsonPropertyName("street2")]
	public string? Street2 { get; init; } = default!;

	/// <summary>
	/// <para>City from the address. A string with at least one non-whitespace alphabetical character, with a max length of 100 characters.</para>
	/// </summary>
	[JsonPropertyName("city")]
	public string? City { get; init; } = default!;

	/// <summary>
	/// <para>A subdivision code. "Subdivision" is a generic term for "state", "province", "prefecture", "zone", etc. For the list of valid codes, see <a href="https://plaid.com/documents/country_subdivision_codes.json">country subdivision codes</a>. Country prefixes are omitted, since they are inferred from the <c>country</c> field.</para>
	/// </summary>
	[JsonPropertyName("region")]
	public string? Region { get; init; } = default!;

	/// <summary>
	/// <para>The postal code for the associated address. Between 2 and 10 alphanumeric characters. For US-based addresses this must be 5 numeric digits.</para>
	/// </summary>
	[JsonPropertyName("postal_code")]
	public string? PostalCode { get; init; } = default!;

	/// <summary>
	/// <para>Valid, capitalized, two-letter ISO code representing the country of this object. Must be in ISO 3166-1 alpha-2 form.</para>
	/// </summary>
	[JsonPropertyName("country")]
	public string Country { get; init; } = default!;

	/// <summary>
	/// <para>The latitude of the address. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("lat")]
	public decimal? Lat { get; init; } = default!;

	/// <summary>
	/// <para>The longitude of the address. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("lon")]
	public decimal? Lon { get; init; } = default!;

	/// <summary>
	/// <para>Delivery details for the address, as reported by the data provider.</para>
	/// </summary>
	[JsonPropertyName("deliverability")]
	public Entity.BusinessAddressDeliverability Deliverability { get; init; } = default!;

	/// <summary>
	/// <para>Where the data provider found the address. Empty when the provider did not say.</para>
	/// </summary>
	[JsonPropertyName("sources")]
	public IReadOnlyList<Entity.BusinessEntitySource> Sources { get; init; } = default!;

}
