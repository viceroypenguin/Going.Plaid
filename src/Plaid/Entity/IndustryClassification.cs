namespace Going.Plaid.Entity;

/// <summary>
/// <para>A predicted NAICS industry classification, with related MCC and SIC codes describing the business's activities. <c>null</c> when classification was not requested or no prediction is available.</para>
/// </summary>
public record IndustryClassification
{
	/// <summary>
	/// <para>NAICS industry code.</para>
	/// </summary>
	[JsonPropertyName("code")]
	public string Code { get; init; } = default!;

	/// <summary>
	/// <para>Description of the NAICS industry.</para>
	/// </summary>
	[JsonPropertyName("description")]
	public string Description { get; init; } = default!;

	/// <summary>
	/// <para>Strength of evidence supporting the predicted industry classification, not a percentage probability or business-risk assessment.</para>
	/// </summary>
	[JsonPropertyName("confidence")]
	public Entity.BusinessIndustryConfidence? Confidence { get; init; } = default!;

	/// <summary>
	/// <para>Merchant Category Codes associated with the predicted industry; the processor-assigned MCC may differ. Empty when no codes are available.</para>
	/// </summary>
	[JsonPropertyName("mcc_codes")]
	public IReadOnlyList<Entity.BusinessMerchantCategoryCode> MccCodes { get; init; } = default!;

	/// <summary>
	/// <para>Related Standard Industrial Classification codes. Empty when no codes are available.</para>
	/// </summary>
	[JsonPropertyName("sic_codes")]
	public IReadOnlyList<Entity.BusinessStandardIndustrialClassificationCode> SicCodes { get; init; } = default!;

}
