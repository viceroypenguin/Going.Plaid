namespace Going.Plaid.Wallet;

/// <summary>
/// <para>WalletPayeeVerificationCreateResponse defines the response schema for <c>/wallet/payee/verification/create</c></para>
/// </summary>
public record WalletPayeeVerificationCreateResponse : ResponseBase
{
	/// <summary>
	/// <para>The ID of the payee verification</para>
	/// </summary>
	[JsonPropertyName("payee_verification_id")]
	public string? PayeeVerificationId { get; init; } = default!;

	/// <summary>
	/// <para>The ID of the e-wallet the check was run for</para>
	/// </summary>
	[JsonPropertyName("wallet_id")]
	public string? WalletId { get; init; } = default!;

	/// <summary>
	/// <para>The payee verification scheme Plaid used for the check. It is chosen from the account details you provide.</para>
	/// </summary>
	[JsonPropertyName("verification_scheme")]
	public Entity.WalletPayeeVerificationScheme? VerificationScheme { get; init; } = default!;

	/// <summary>
	/// <para>The outcome of a payee verification check. The values match <c>payee_verification_status</c> on wallet transactions.</para>
	/// </summary>
	[JsonPropertyName("status")]
	public Entity.WalletPayeeVerificationStatus? Status { get; init; } = default!;

	/// <summary>
	/// <para>The reason for the <c>status</c>. It is <c>null</c> when <c>status</c> is <c>ERROR</c>. Use the code, not its description, for programmatic decisions.</para>
	/// </summary>
	[JsonPropertyName("result_code")]
	public Entity.WalletPayeeVerificationResultCode? ResultCode { get; init; } = default!;

	/// <summary>
	/// <para>The account holder name returned by the payee's bank, or <c>null</c> if none was returned.</para>
	/// </summary>
	[JsonPropertyName("matched_name")]
	public string? MatchedName { get; init; } = default!;

	/// <summary>
	/// <para>The type of account holder the bank reported for the account. It is set only when it differs from the holder category in the request.</para>
	/// </summary>
	[JsonPropertyName("matched_holder_category")]
	public Entity.WalletPayeeVerificationMatchedHolderCategory? MatchedHolderCategory { get; init; } = default!;

	/// <summary>
	/// <para>Timestamp when the check was created, in <a href="https://wikipedia.org/wiki/ISO_8601">ISO 8601</a> format.</para>
	/// </summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; } = default!;

}
