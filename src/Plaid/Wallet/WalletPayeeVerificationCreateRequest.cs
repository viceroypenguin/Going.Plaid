namespace Going.Plaid.Wallet;

/// <summary>
/// <para>WalletPayeeVerificationCreateRequest defines the request schema for <c>/wallet/payee/verification/create</c></para>
/// </summary>
public partial class WalletPayeeVerificationCreateRequest : RequestBase
{
	/// <summary>
	/// <para>A random key provided by the client, per unique payee verification. Maximum of 128 characters.</para>
	/// <para>The API supports idempotency for safely retrying requests without running the same check twice. If a request to create a payee verification fails due to a network connection error, then after a minimum delay of one minute, you can retry the request with the same idempotency key to guarantee that only a single payee verification is created. If the request was successfully processed, a request that uses the same idempotency key and was received within 48 hours of the first request returns the first payee verification instead of running a new check.</para>
	/// </summary>
	[JsonPropertyName("idempotency_key")]
	public string IdempotencyKey { get; set; } = default!;

	/// <summary>
	/// <para>The ID of the e-wallet the payout would be sent from</para>
	/// </summary>
	[JsonPropertyName("wallet_id")]
	public string WalletId { get; set; } = default!;

	/// <summary>
	/// <para>The payee to check. <c>holder_category</c> is required when <c>numbers.bacs</c> is set.</para>
	/// </summary>
	[JsonPropertyName("counterparty")]
	public Entity.WalletPayeeVerificationCreateCounterparty Counterparty { get; set; } = default!;

}
