namespace Going.Plaid.Entity;

/// <summary>
/// <para>Identifying information for transferring money to or from an international bank account via wire transfer.</para>
/// </summary>
public record NumbersInternational
{
	/// <summary>
	/// <para>The Plaid account ID associated with the account numbers</para>
	/// </summary>
	[JsonPropertyName("account_id")]
	public string AccountId { get; init; } = default!;

	/// <summary>
	/// <para>The International Bank Account Number (IBAN) for the account. May be <c>null</c> if only the BIC is available.</para>
	/// </summary>
	[JsonPropertyName("iban")]
	public string? Iban { get; init; } = default!;

	/// <summary>
	/// <para>The Business Identifier Code (BIC) for the account. May be <c>null</c> if only the IBAN is available.</para>
	/// </summary>
	[JsonPropertyName("bic")]
	public string? Bic { get; init; } = default!;

}
