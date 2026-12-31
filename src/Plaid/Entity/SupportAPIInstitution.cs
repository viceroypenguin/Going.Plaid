namespace Going.Plaid.Entity;

/// <summary>
/// <para>An institution affected by an incident or planned maintenance.</para>
/// </summary>
public record SupportAPIInstitution
{
	/// <summary>
	/// <para>The institution identifier.</para>
	/// </summary>
	[JsonPropertyName("institution_id")]
	public string InstitutionId { get; init; } = default!;

	/// <summary>
	/// <para>The institution name.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string Name { get; init; } = default!;

}
