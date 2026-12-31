namespace Going.Plaid.Entity;

/// <summary>
/// <para>Results of website analysis: how well the business's online presence matched the submitted business information, what the analysis found about the submitted website, and the social media profiles and review site listings the data provider found for the business. <c>null</c> when the verification did not include website analysis, or when no website analysis result is available.</para>
/// <para><c>is_parked</c> indicates whether the domain is undeveloped or displays a parked page. <c>email_is_deliverable</c> indicates whether email for the analyzed domain is reported as deliverable; it does not verify control of an individual mailbox. These fields and <c>ssl.is_valid</c> use <c>yes</c> for true, <c>no</c> for false, and <c>no_data</c> when a result is unavailable, including when no website was analyzed.</para>
/// </summary>
public record BusinessDetailsWebsiteAnalysis
{
	/// <summary>
	/// <para>Website analysis confidence from 0 to 100. Higher scores indicate stronger verification evidence from the business's online presence. The score measures verification confidence, not website security, design quality, or a percentage probability. Interpret it with the field-level results. <c>null</c> means unavailable, not zero, including when website analysis produced no score.</para>
	/// </summary>
	[JsonPropertyName("score")]
	public int? Score { get; init; } = default!;

	/// <summary>
	/// <para>Summary of how a specific business field matched against data provider results</para>
	/// </summary>
	[JsonPropertyName("address")]
	public Entity.BusinessFieldMatchSummary Address { get; init; } = default!;

	/// <summary>
	/// <para>Summary of how a specific business field matched against data provider results</para>
	/// </summary>
	[JsonPropertyName("phone_number")]
	public Entity.BusinessFieldMatchSummary PhoneNumber { get; init; } = default!;

	/// <summary>
	/// <para>Summary of how a specific business field matched against data provider results</para>
	/// </summary>
	[JsonPropertyName("email_address")]
	public Entity.BusinessFieldMatchSummary EmailAddress { get; init; } = default!;

	/// <summary>
	/// <para>Summary of how a specific business field matched against data provider results</para>
	/// </summary>
	[JsonPropertyName("website")]
	public Entity.BusinessFieldMatchSummary Website { get; init; } = default!;

	/// <summary>
	/// <para>Tri-state boolean status. <c>yes</c> means true, <c>no</c> means false, and <c>no_data</c> means the check could not determine a value.</para>
	/// </summary>
	[JsonPropertyName("is_parked")]
	public Entity.BusinessCheckBooleanStatus IsParked { get; init; } = default!;

	/// <summary>
	/// <para>Tri-state boolean status. <c>yes</c> means true, <c>no</c> means false, and <c>no_data</c> means the check could not determine a value.</para>
	/// </summary>
	[JsonPropertyName("email_is_deliverable")]
	public Entity.BusinessCheckBooleanStatus EmailIsDeliverable { get; init; } = default!;

	/// <summary>
	/// <para>The website's reported operational status, <c>active</c>, <c>coming_soon</c>, or <c>inactive</c>. <c>null</c> if the status could not be determined.</para>
	/// </summary>
	[JsonPropertyName("website_build_status")]
	public Entity.BusinessWebsiteBuildStatus? WebsiteBuildStatus { get; init; } = default!;

	/// <summary>
	/// <para>Domain registration information for the business website. <c>domain_created_at</c> is when the domain was first registered, <c>domain_updated_at</c> is when the registration record was last updated, and <c>domain_expires_at</c> is its expiration date. These dates describe the domain's history.</para>
	/// </summary>
	[JsonPropertyName("whois_record")]
	public Entity.BusinessWhoisRecord WhoisRecord { get; init; } = default!;

	/// <summary>
	/// <para>Whether the website's SSL certificate is reported as valid and active. <c>is_valid</c> uses <c>yes</c> for true, <c>no</c> for false, and <c>no_data</c> when a result is unavailable. SSL validity does not establish the business's legitimacy.</para>
	/// </summary>
	[JsonPropertyName("ssl")]
	public Entity.BusinessWebsiteSSL Ssl { get; init; } = default!;

	/// <summary>
	/// <para>Social media profiles the data provider found for the business. Empty when it found none.</para>
	/// </summary>
	[JsonPropertyName("social_profiles")]
	public IReadOnlyList<Entity.BusinessSocialProfile> SocialProfiles { get; init; } = default!;

	/// <summary>
	/// <para>The business's listings on review sites, as the data provider found them. Empty when it found none.</para>
	/// </summary>
	[JsonPropertyName("reviews")]
	public IReadOnlyList<Entity.BusinessReview> Reviews { get; init; } = default!;

}
