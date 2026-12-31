namespace Going.Plaid.Entity;

/// <summary>
/// <para>An officer listed on a registration.</para>
/// </summary>
public record BusinessRegistrationOfficer
{
	/// <summary>
	/// <para>The officer's name. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; } = default!;

	/// <summary>
	/// <para>The officer's titles on the registration.</para>
	/// </summary>
	[JsonPropertyName("titles")]
	public IReadOnlyList<string> Titles { get; init; } = default!;

}
