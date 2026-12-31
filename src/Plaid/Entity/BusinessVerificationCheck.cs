namespace Going.Plaid.Entity;

/// <summary>
/// <para>Results of matching submitted business information against provider records. <c>officers</c> returns a single match summary for all submitted officer names; <c>registered_agent</c> matches those names against the business's registered-agent records. Both are <c>no_input</c> when officer names were omitted. These name matches do not establish individual identity or beneficial ownership. Returned from creation. Until the check finishes (<c>status</c> is <c>waiting_for_prerequisite</c> or <c>active</c>), and for a sole proprietor, where the check doesn't apply (<c>status</c> is <c>not_applicable</c>), it has a <c>null</c> score, <c>no_data</c> match summaries, and <c>business_details</c> with <c>null</c> values and empty lists. When website analysis or industry classification ran without a business search match, this check has <c>status: failed</c> with the same empty results, alongside the website analysis and industry classification results.</para>
/// </summary>
public record BusinessVerificationCheck
{
	/// <summary>
	/// <para>Status of the business identity verification check. The overall verification can fail even when this check reports <c>success</c>.</para>
	/// </summary>
	[JsonPropertyName("status")]
	public Entity.BusinessVerificationStatus Status { get; init; } = default!;

	/// <summary>
	/// <para>Business identity confidence from 0 to 100. Higher scores indicate stronger evidence that the business information could be found and verified against external records. Interpret the score with the check status and field-level results; it is not a percentage probability or confirmation that every field matched. <c>null</c> means unavailable, not zero, including until the check finishes, when it doesn't apply, and when industry classification succeeds without a business search result.</para>
	/// </summary>
	[JsonPropertyName("score")]
	public int? Score { get; init; } = default!;

	/// <summary>
	/// <para>Summary of how a specific business field matched against data provider results</para>
	/// </summary>
	[JsonPropertyName("name")]
	public Entity.BusinessFieldMatchSummary Name { get; init; } = default!;

	/// <summary>
	/// <para>How the submitted address matched data provider records, and how the provider validated it. <c>summary</c> describes matching the submitted address to business records. <c>validation</c> describes standardization and validation against postal records.</para>
	/// </summary>
	[JsonPropertyName("address")]
	public Entity.BusinessAddressMatch Address { get; init; } = default!;

	/// <summary>
	/// <para>How the submitted business name and Taxpayer Identification Number (TIN) matched IRS records.</para>
	/// </summary>
	[JsonPropertyName("tin")]
	public Entity.BusinessTINMatch Tin { get; init; } = default!;

	/// <summary>
	/// <para>Summary of how a specific business field matched against data provider results</para>
	/// </summary>
	[JsonPropertyName("officers")]
	public Entity.BusinessFieldMatchSummary Officers { get; init; } = default!;

	/// <summary>
	/// <para>Summary of how a specific business field matched against data provider results</para>
	/// </summary>
	[JsonPropertyName("registered_agent")]
	public Entity.BusinessFieldMatchSummary RegisteredAgent { get; init; } = default!;

	/// <summary>
	/// <para>The business the data provider matched, and the records it holds for it. When there is no business search result, for example when only industry classification or website analysis ran, every scalar is <c>null</c> and every list is empty, while <c>industry</c> and <c>website_analysis</c> still report their results. <c>incorporation_date</c> is the date the business was incorporated, or <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("business_details")]
	public Entity.BusinessDetails BusinessDetails { get; init; } = default!;

}
