namespace Going.Plaid.Entity;

/// <summary>
/// <para>Industry classifications for the business.</para>
/// </summary>
public record BusinessIndustry
{
	/// <summary>
	/// <para>A predicted NAICS industry classification, with related MCC and SIC codes describing the business's activities. <c>null</c> when classification was not requested or no prediction is available.</para>
	/// </summary>
	[JsonPropertyName("classification")]
	public Entity.IndustryClassification? Classification { get; init; } = default!;

}
