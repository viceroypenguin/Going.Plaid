namespace Going.Plaid.Entity;

/// <summary>
/// <para>A related Merchant Category Code (MCC) and its description.</para>
/// </summary>
public record BusinessMerchantCategoryCode
{
	/// <summary>
	/// <para>A four-digit Merchant Category Code (MCC).</para>
	/// </summary>
	[JsonPropertyName("code")]
	public string Code { get; init; } = default!;

	/// <summary>
	/// <para>Description of the MCC code. <c>null</c> when unavailable.</para>
	/// </summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; } = default!;

}
