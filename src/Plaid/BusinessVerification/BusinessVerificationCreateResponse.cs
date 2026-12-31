namespace Going.Plaid.BusinessVerification;

/// <summary>
/// <para>A business verification represents a check of a business's identity and risk profile, including information collected about the business and results from third-party data providers.</para>
/// </summary>
public record BusinessVerificationCreateResponse : ResponseBase
{
	/// <summary>
	/// <para>ID of the associated business verification. Returned as <c>id</c> by <c>/business_verification/create</c>; pass this value as <c>business_verification_id</c> to <c>/business_verification/get</c> to retrieve its current status and results.</para>
	/// </summary>
	[JsonPropertyName("id")]
	public string Id { get; init; } = default!;

	/// <summary>
	/// <para>The resource ID and applied version number of the template configuring this Business Verification. Publishing a newer version does not change this reference.</para>
	/// </summary>
	[JsonPropertyName("template")]
	public Entity.BusinessVerificationTemplateReference Template { get; init; } = default!;

	/// <summary>
	/// <para>A unique ID that identifies the end user in your system. This ID can also be used to associate user-specific data from other Plaid products. Financial Account Matching requires this field and the <c>/link/token/create</c> <c>client_user_id</c> to be consistent. Personally identifiable information, such as an email address or phone number, should not be used in the <c>client_user_id</c>.</para>
	/// </summary>
	[JsonPropertyName("client_user_id")]
	public string ClientUserId { get; init; } = default!;

	/// <summary>
	/// <para>An ISO8601 formatted timestamp.</para>
	/// </summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset CreatedAt { get; init; } = default!;

	/// <summary>
	/// <para>An ISO8601 formatted timestamp.</para>
	/// </summary>
	[JsonPropertyName("completed_at")]
	public DateTimeOffset? CompletedAt { get; init; } = default!;

	/// <summary>
	/// <para>An ISO8601 formatted timestamp.</para>
	/// </summary>
	[JsonPropertyName("redacted_at")]
	public DateTimeOffset? RedactedAt { get; init; } = default!;

	/// <summary>
	/// <para>Status of the overall business verification. Read this status for the overall outcome and individual check results for supporting details.</para>
	/// </summary>
	[JsonPropertyName("status")]
	public Entity.BusinessVerificationStatus Status { get; init; } = default!;

	/// <summary>
	/// <para>The optional checks selected by the template applied to this business verification. Use these values with the verification and check statuses to interpret result availability.</para>
	/// </summary>
	[JsonPropertyName("requested_checks")]
	public Entity.BusinessVerificationRequestedChecks RequestedChecks { get; init; } = default!;

	/// <summary>
	/// <para>The business information that was used to perform the verification search</para>
	/// </summary>
	[JsonPropertyName("search_terms")]
	public Entity.BusinessSearchTerms SearchTerms { get; init; } = default!;

	/// <summary>
	/// <para>Results of matching submitted business information against provider records. <c>officers</c> returns a single match summary for all submitted officer names; <c>registered_agent</c> matches those names against the business's registered-agent records. Both are <c>no_input</c> when officer names were omitted. These name matches do not establish individual identity or beneficial ownership. Returned from creation. Until the check finishes (<c>status</c> is <c>waiting_for_prerequisite</c> or <c>active</c>), and for a sole proprietor, where the check doesn't apply (<c>status</c> is <c>not_applicable</c>), it has a <c>null</c> score, <c>no_data</c> match summaries, and <c>business_details</c> with <c>null</c> values and empty lists. When website analysis or industry classification ran without a business search match, this check has <c>status: failed</c> with the same empty results, alongside the website analysis and industry classification results.</para>
	/// </summary>
	[JsonPropertyName("business_verification")]
	public Entity.BusinessVerificationCheck? BusinessVerification { get; init; } = default!;

	/// <summary>
	/// <para>Results from the business risk assessment check. Returned from creation. <c>score</c> is <c>null</c> until the check finishes (<c>status</c> is <c>waiting_for_prerequisite</c> or <c>active</c>), and for a sole proprietor, where the check doesn't apply (<c>status</c> is <c>not_applicable</c>). Missing risk evidence isn't treated as a failure, so when neither the business search nor website analysis returned risk evidence, <c>status</c> is <c>success</c> and <c>score</c> is <c>null</c>.</para>
	/// </summary>
	[JsonPropertyName("risk_check")]
	public Entity.BusinessRiskCheck? RiskCheck { get; init; } = default!;

	/// <summary>
	/// <para>Results from the initial entity watchlist screening for this business verification. When watchlist screening isn't configured on the template, the object is still returned, with a <c>status</c> of <c>not_applicable</c>.</para>
	/// </summary>
	[JsonPropertyName("watchlist_screening")]
	public Entity.BusinessWatchlistScreeningCheck? WatchlistScreening { get; init; } = default!;

	/// <summary>
	/// <para>A shareable URL that can be sent directly to the user to complete verification</para>
	/// </summary>
	[JsonPropertyName("shareable_url")]
	public string? ShareableUrl { get; init; } = default!;

	/// <summary>
	/// <para>Warnings about unavailable or incomplete verification data. An empty array means there are no warnings for this business verification.</para>
	/// </summary>
	[JsonPropertyName("warnings")]
	public IReadOnlyList<Entity.BusinessVerificationWarning> Warnings { get; init; } = default!;

}
