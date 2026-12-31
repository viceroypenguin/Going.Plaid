namespace Going.Plaid.Entity;

/// <summary>
/// <para>Documentation not found in the MISMO model viewer and not provided by Freddie Mac.</para>
/// </summary>
public record AssetHoldings
{
	/// <summary>
	/// <para>The holdings associated with the account. In CRA reports, this array may be empty when recent investment data was unavailable at report generation.</para>
	/// </summary>
	[JsonPropertyName("ASSET_HOLDING")]
	public IReadOnlyList<Entity.AssetHolding> AssetHolding { get; init; } = default!;

}
