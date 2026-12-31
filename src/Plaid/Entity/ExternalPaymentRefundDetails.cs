namespace Going.Plaid.Entity;

/// <summary>
/// <para>Details about external payment refund</para>
/// </summary>
public record ExternalPaymentRefundDetails
{
	/// <summary>
	/// <para>The name of the account holder.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string Name { get; init; } = default!;

	/// <summary>
	/// <para>The International Bank Account Number (IBAN) for the account.</para>
	/// </summary>
	[JsonPropertyName("iban")]
	public string? Iban { get; init; } = default!;

	/// <summary>
	/// <para>An object containing a Bacs account number and sort code. If either value isn't available, it's returned as an empty string.</para>
	/// </summary>
	[JsonPropertyName("bacs")]
	public Entity.RecipientBACSNullableInResponse? Bacs { get; init; } = default!;

}
