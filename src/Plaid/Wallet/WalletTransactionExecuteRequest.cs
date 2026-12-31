namespace Going.Plaid.Wallet;

/// <summary>
/// <para>WalletTransactionExecuteRequest defines the request schema for <c>/wallet/transaction/execute</c></para>
/// </summary>
public partial class WalletTransactionExecuteRequest : RequestBase
{
	/// <summary>
	/// <para>A random key provided by the client, per unique wallet transaction. Maximum of 128 characters.</para>
	/// <para>The API supports idempotency for safely retrying requests without accidentally performing the same operation twice. If a request to execute a wallet transaction fails due to a network connection error, then after a minimum delay of one minute, you can retry the request with the same idempotency key to guarantee that only a single wallet transaction is created. If the request was successfully processed, it will prevent any transaction that uses the same idempotency key, and was received within 48 hours of the first request, from being processed.</para>
	/// </summary>
	[JsonPropertyName("idempotency_key")]
	public string IdempotencyKey { get; set; } = default!;

	/// <summary>
	/// <para>The ID of the e-wallet to debit from</para>
	/// </summary>
	[JsonPropertyName("wallet_id")]
	public string WalletId { get; set; } = default!;

	/// <summary>
	/// <para>An object representing the e-wallet transaction's counterparty</para>
	/// </summary>
	[JsonPropertyName("counterparty")]
	public Entity.WalletTransactionCounterparty Counterparty { get; set; } = default!;

	/// <summary>
	/// <para>The amount and currency of a transaction</para>
	/// </summary>
	[JsonPropertyName("amount")]
	public Entity.WalletTransactionAmount Amount { get; set; } = default!;

	/// <summary>
	/// <para>The <c>user_id</c> of the end user the transaction is for, as returned by <a href="https://plaid.com/docs/api/users/#usercreate"><c>/user/create</c></a>. The user must have a <c>name</c> and either an email address or a phone number. Required for new integrations.</para>
	/// </summary>
	[JsonPropertyName("user_id")]
	public string? UserId { get; set; } = default!;

	/// <summary>
	/// <para>A reference for the transaction. This must be a string of 6 to 18 characters containing only letters, numbers, and spaces. The characters must not all be the same.</para>
	/// <para>Ensure that the <c>reference</c> field is unique for each transaction.</para>
	/// </summary>
	[JsonPropertyName("reference")]
	public string Reference { get; set; } = default!;

	/// <summary>
	/// <para>The original source of the funds. This field is required by local regulation for certain businesses (e.g. money remittance) to send payouts to recipients in the EU and UK.</para>
	/// </summary>
	[JsonPropertyName("originating_fund_source")]
	public Entity.OriginatingFundSource? OriginatingFundSource { get; set; } = default!;

	/// <summary>
	/// <para>The ID of a payee verification from <c>/wallet/payee/verification/create</c>. The payout uses that check's result and does not run another check. Plaid rejects the request if the check is for a different wallet or a different payee account, or if the check's status is <c>ERROR</c>.</para>
	/// </summary>
	[JsonPropertyName("payee_verification_id")]
	public string? PayeeVerificationId { get; set; } = default!;

}
