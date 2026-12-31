namespace Going.Plaid.Entity;

/// <summary>
/// <para>How the submitted business name and Taxpayer Identification Number (TIN) matched IRS records.</para>
/// </summary>
public record BusinessTINMatch
{
	/// <summary>
	/// <para>An enum indicating the match type between the submitted input data and data checked against an external data source.</para>
	/// </summary>
	[JsonPropertyName("summary")]
	public Entity.MatchSummaryCode Summary { get; init; } = default!;

	/// <summary>
	/// <para>The kind of TIN the IRS reported. <c>unknown</c> means the IRS did not say which kind it is. <c>null</c> when no TIN was submitted (<c>summary</c> is <c>no_input</c>) or the IRS did not report a type, as when the check could not run (<c>summary</c> is <c>no_data</c>). A non-null <c>tin_type</c> does not mean the TIN matched; read <c>summary</c> for that.</para>
	/// </summary>
	[JsonPropertyName("tin_type")]
	public Entity.BusinessTINType? TinType { get; init; } = default!;

}
