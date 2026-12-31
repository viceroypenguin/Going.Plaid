namespace Going.Plaid.Entity;

/// <summary>
/// <para>The phone number on the listing. <c>null</c> when the listing has no valid phone number.</para>
/// </summary>
public record BusinessReviewPhoneNumber
{
	/// <summary>
	/// <para>The phone number, in E.164 format.</para>
	/// </summary>
	[JsonPropertyName("number")]
	public string Number { get; init; } = default!;

}
