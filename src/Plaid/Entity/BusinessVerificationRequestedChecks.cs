namespace Going.Plaid.Entity;

/// <summary>
/// <para>The optional checks selected by the template applied to this business verification. Use these values with the verification and check statuses to interpret result availability.</para>
/// </summary>
public record BusinessVerificationRequestedChecks
{
	/// <summary>
	/// <para>Whether website analysis was requested.</para>
	/// </summary>
	[JsonPropertyName("include_website_analysis")]
	public bool IncludeWebsiteAnalysis { get; init; } = default!;

	/// <summary>
	/// <para>Whether industry classification was requested.</para>
	/// </summary>
	[JsonPropertyName("include_industry_classification")]
	public bool IncludeIndustryClassification { get; init; } = default!;

}
