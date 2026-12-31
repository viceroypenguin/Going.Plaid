namespace Going.Plaid.Entity;

/// <summary>
/// <para>Documentation not found in the MISMO model viewer and not provided by Freddie Mac.</para>
/// </summary>
public record CreditFreddieMacAssetTransactions
{
	/// <summary>
	/// <para>The transactions associated with the account. In CRA reports, investment transactions may be excluded when recent investment data was unavailable at report generation. Other account transactions remain included.</para>
	/// </summary>
	[JsonPropertyName("ASSET_TRANSACTION")]
	public IReadOnlyList<Entity.CreditFreddieMacAssetTransaction> AssetTransaction { get; init; } = default!;

}
