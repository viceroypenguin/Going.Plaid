namespace Going.Plaid.Transfer;

/// <summary>
/// <para>Defines the request schema for <c>/transfer/ledger/withdraw</c></para>
/// </summary>
public partial class TransferLedgerWithdrawRequest : RequestBase
{
	/// <summary>
	/// <para>Client ID of the customer that owns the Ledger balance. This is so Plaid knows which of your customers to pay out to or collect funds from. Only applicable for <a href="https://plaid.com/docs/transfer/application/#originators-vs-platforms">Platform customers</a>. Do not include if you're paying out to yourself.</para>
	/// </summary>
	[JsonPropertyName("originator_client_id")]
	public string? OriginatorClientId { get; set; } = default!;

	/// <summary>
	/// <para>Specify which funding account to use. Customers can find a list of <c>funding_account_id</c>s in the Accounts page of the Plaid Dashboard, under the "Account ID" column. If this field is left blank, the funding account associated with the specified Ledger will be used. If an <c>originator_client_id</c> is specified, the <c>funding_account_id</c> must belong to the specified originator.</para>
	/// </summary>
	[JsonPropertyName("funding_account_id")]
	public string? FundingAccountId { get; set; } = default!;

	/// <summary>
	/// <para>Specify which ledger balance to withdraw from. Customers can find a list of <c>ledger_id</c>s in the Accounts page of your Plaid Dashboard. If this field is left blank, this will default to the id of the default ledger balance.</para>
	/// </summary>
	[JsonPropertyName("ledger_id")]
	public string? LedgerId { get; set; } = default!;

	/// <summary>
	/// <para>A positive amount of how much will be withdrawn from the ledger balance (decimal string with two digits of precision e.g. "5.50").</para>
	/// </summary>
	[JsonPropertyName("amount")]
	public string Amount { get; set; } = default!;

	/// <summary>
	/// <para>The description of the deposit that will be passed to the receiving bank (up to 10 characters). Note that banks utilize this field differently, and may or may not show it on the bank statement.</para>
	/// </summary>
	[JsonPropertyName("description")]
	public string? Description { get; set; } = default!;

	/// <summary>
	/// <para>A unique key provided by the client, per unique ledger withdraw. Maximum of 50 characters.</para>
	/// <para>The API supports idempotency for safely retrying the request without accidentally performing the same operation twice. For example, if a request to create a ledger withdraw fails due to a network connection error, you can retry the request with the same idempotency key to guarantee that only a single withdraw is created.</para>
	/// </summary>
	[JsonPropertyName("idempotency_key")]
	public string IdempotencyKey { get; set; } = default!;

	/// <summary>
	/// <para>The network or rails used for the withdrawal: <c>ach</c> for Standard ACH or <c>same-day-ach</c> for Same Day ACH. The limit for a single Standard ACH withdrawal is $10,000,000, and the limit for a single Same Day ACH withdrawal is $1,000,000; withdrawals above the limit for their network will fail.</para>
	/// <para>The Same Day ACH cutoff is 3:00 PM Eastern Time and the Standard ACH cutoff is 8:30 PM Eastern Time. If a <c>same-day-ach</c> withdrawal is submitted on a banking day after the Same Day ACH cutoff and before the Standard ACH cutoff, it is downgraded to Standard ACH. Withdrawals submitted after the Standard ACH cutoff, or on a weekend or bank holiday, stay Same Day ACH and are submitted in the first Same Day ACH window of the next banking day. See <a href="https://plaid.com/docs/transfer/creating-transfers/#ach-processing-windows">ACH processing windows</a>.</para>
	/// </summary>
	[JsonPropertyName("network")]
	public Entity.TransferNetwork Network { get; set; } = default!;

}
