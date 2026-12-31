namespace Going.Plaid.Entity;

/// <summary>
/// <para>A related Standard Industrial Classification (SIC) code and its description.</para>
/// </summary>
public record BusinessStandardIndustrialClassificationCode
{
	/// <summary>
	/// <para>A four-digit Standard Industrial Classification (SIC) code.</para>
	/// </summary>
	[JsonPropertyName("code")]
	public string Code { get; init; } = default!;

	/// <summary>
	/// <para>Description of the SIC code. <c>null</c> when unavailable.</para>
	/// </summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; } = default!;

}
