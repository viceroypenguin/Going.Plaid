namespace Going.Plaid.Entity;

/// <summary>
/// <para>An object containing a Bacs account number and sort code. If either value isn't available, it's returned as an empty string.</para>
/// </summary>
public record RecipientBACSNullableInResponse
{
	/// <summary>
	/// <para>The account number of the account. Maximum of 10 characters.</para>
	/// </summary>
	[JsonPropertyName("account")]
	public string? Account { get; init; } = default!;

	/// <summary>
	/// <para>The 6-character sort code of the account.</para>
	/// </summary>
	[JsonPropertyName("sort_code")]
	public string? SortCode { get; init; } = default!;

}
