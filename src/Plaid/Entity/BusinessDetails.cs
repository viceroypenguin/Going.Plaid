namespace Going.Plaid.Entity;

/// <summary>
/// <para>The business the data provider matched, and the records it holds for it. When there is no business search result, for example when only industry classification or website analysis ran, every scalar is <c>null</c> and every list is empty, while <c>industry</c> and <c>website_analysis</c> still report their results. <c>incorporation_date</c> is the date the business was incorporated, or <c>null</c> when not available.</para>
/// </summary>
public record BusinessDetails
{
	/// <summary>
	/// <para>The name of the business, as the data provider reported it. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; } = default!;

	/// <summary>
	/// <para>Other names the data provider holds for the business.</para>
	/// </summary>
	[JsonPropertyName("alternative_names")]
	public IReadOnlyList<string> AlternativeNames { get; init; } = default!;

	/// <summary>
	/// <para>The legal structure or type of business entity</para>
	/// </summary>
	[JsonPropertyName("entity_type")]
	public Entity.BusinessEntityType? EntityType { get; init; } = default!;

	/// <summary>
	/// <para>A date in the format YYYY-MM-DD (RFC 3339 Section 5.6).</para>
	/// </summary>
	[JsonPropertyName("incorporation_date")]
	public DateOnly? IncorporationDate { get; init; } = default!;

	/// <summary>
	/// <para>The US state the business was incorporated in, as a subdivision code such as <c>IN</c>. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("incorporation_jurisdiction")]
	public string? IncorporationJurisdiction { get; init; } = default!;

	/// <summary>
	/// <para>Addresses the data provider attributes to the business. Addresses listed on a registration are under <c>registrations</c> instead.</para>
	/// </summary>
	[JsonPropertyName("addresses")]
	public IReadOnlyList<Entity.BusinessDetailAddress> Addresses { get; init; } = default!;

	/// <summary>
	/// <para>Phone numbers the data provider holds for the business.</para>
	/// </summary>
	[JsonPropertyName("phone_numbers")]
	public IReadOnlyList<Entity.BusinessPhoneNumber> PhoneNumbers { get; init; } = default!;

	/// <summary>
	/// <para>Email addresses the data provider holds for the business.</para>
	/// </summary>
	[JsonPropertyName("email_addresses")]
	public IReadOnlyList<Entity.BusinessEmailAddress> EmailAddresses { get; init; } = default!;

	/// <summary>
	/// <para>The business's website, as the data provider reported it. Holds at most one entry.</para>
	/// </summary>
	[JsonPropertyName("websites")]
	public IReadOnlyList<Entity.BusinessWebsite> Websites { get; init; } = default!;

	/// <summary>
	/// <para>Officers the data provider attributes to the business. Officers listed on a registration are under <c>registrations</c> instead.</para>
	/// </summary>
	[JsonPropertyName("officers")]
	public IReadOnlyList<Entity.BusinessDetailOfficer> Officers { get; init; } = default!;

	/// <summary>
	/// <para>The business's state registrations, as the data provider reported them.</para>
	/// </summary>
	[JsonPropertyName("registrations")]
	public IReadOnlyList<Entity.BusinessRegistration> Registrations { get; init; } = default!;

	/// <summary>
	/// <para>Industry classifications for the business.</para>
	/// </summary>
	[JsonPropertyName("industry")]
	public Entity.BusinessIndustry Industry { get; init; } = default!;

	/// <summary>
	/// <para>SEC EDGAR registrations the data provider linked to the business.</para>
	/// </summary>
	[JsonPropertyName("sec_registrations")]
	public IReadOnlyList<Entity.BusinessSECRegistration> SecRegistrations { get; init; } = default!;

	/// <summary>
	/// <para>Results of website analysis: how well the business's online presence matched the submitted business information, what the analysis found about the submitted website, and the social media profiles and review site listings the data provider found for the business. <c>null</c> when the verification did not include website analysis, or when no website analysis result is available.</para>
	/// <para><c>is_parked</c> indicates whether the domain is undeveloped or displays a parked page. <c>email_is_deliverable</c> indicates whether email for the analyzed domain is reported as deliverable; it does not verify control of an individual mailbox. These fields and <c>ssl.is_valid</c> use <c>yes</c> for true, <c>no</c> for false, and <c>no_data</c> when a result is unavailable, including when no website was analyzed.</para>
	/// </summary>
	[JsonPropertyName("website_analysis")]
	public Entity.BusinessDetailsWebsiteAnalysis? WebsiteAnalysis { get; init; } = default!;

}
