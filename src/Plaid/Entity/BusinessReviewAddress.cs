namespace Going.Plaid.Entity;

/// <summary>
/// <para>The address on the listing. <c>null</c> when the listing has no address.</para>
/// </summary>
public record BusinessReviewAddress
{
	/// <summary>
	/// <para>The address as written on the listing, which may not be complete or well formatted.</para>
	/// </summary>
	[JsonPropertyName("full")]
	public string Full { get; init; } = default!;

}
