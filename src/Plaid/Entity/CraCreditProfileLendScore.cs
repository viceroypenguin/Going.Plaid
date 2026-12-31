namespace Going.Plaid.Entity;

/// <summary>
/// <para>An individual LendScore result within a credit profile report.</para>
/// </summary>
public record CraCreditProfileLendScore
{
	/// <summary>
	/// <para>The score returned by the LendScore model. Will be an integer in the range 1 to 99. Higher scores indicate lower credit risk.</para>
	/// </summary>
	[JsonPropertyName("score")]
	public int? Score { get; init; } = default!;

	/// <summary>
	/// <para>The reasons for an individual having risk according to the LendScore. For a full list of possible reason codes and a mapping of reason codes to human-readable reasons, contact your Plaid account manager. Different LendScore versions will use different sets of reason codes.</para>
	/// </summary>
	[JsonPropertyName("reason_codes")]
	public IReadOnlyList<string> ReasonCodes { get; init; } = default!;

	/// <summary>
	/// <para>The variant identifier for this LendScore result.</para>
	/// </summary>
	[JsonPropertyName("variant")]
	public string Variant { get; init; } = default!;

	/// <summary>
	/// <para>Human-readable description of why the LendScore could not be computed.</para>
	/// </summary>
	[JsonPropertyName("error_reason")]
	public string? ErrorReason { get; init; } = default!;

	/// <summary>
	/// <para>The error code explaining why the LendScore could not be computed. <c>null</c> on success. Possible values:</para>
	/// <para><c>INSUFFICIENT_TRANSACTION_HISTORY_30D</c>: User must have at least 30 days of transaction history</para>
	/// <para><c>INSUFFICIENT_TRANSACTIONS_30D</c>: User must have at least 1 transaction in the past 30 days</para>
	/// <para><c>INSUFFICIENT_INFLOW_TRANSACTIONS_30D</c>: User must have at least 1 inflow transaction in the past 30 days</para>
	/// <para><c>INSUFFICIENT_INFLOW_TRANSACTIONS_180D</c>: User must have at least 2 inflow transactions in the past 180 days</para>
	/// <para><c>INSUFFICIENT_OUTFLOW_TRANSACTIONS_30D</c>: User must have at least 2 outflow transactions in the past 30 days</para>
	/// <para><c>INSUFFICIENT_OUTFLOW_TRANSACTIONS_180D</c>: User must have at least 4 outflow transactions in the past 180 days</para>
	/// <para><c>BALANCE_UNAVAILABLE</c>: Balance unavailable for one or more of the user's accounts</para>
	/// <para>Other failures return <c>PRODUCT_GENERATION_FAILED</c>. New codes may be added over time, so treat an unrecognized value as a generic failure.</para>
	/// </summary>
	[JsonPropertyName("error_code")]
	public string? ErrorCode { get; init; } = default!;

}
