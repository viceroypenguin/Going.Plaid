namespace Going.Plaid.Entity;

/// <summary>
/// <para>A code representing the rationale for approving or declining the proposed transfer.</para>
/// </summary>
public enum TransferAuthorizationDecisionRationaleCode
{
	/// <summary>
	/// <para>Transaction has an elevated risk of resulting in a return due to insufficient funds, or, for credit transfers, your available balance (in your Plaid Ledger or prefunded account) is insufficient to cover the transfer.</para>
	/// </summary>
	[EnumMember(Value = "NSF")]
	Nsf,

	/// <summary>
	/// <para>Transaction is high-risk.</para>
	/// </summary>
	[EnumMember(Value = "RISK")]
	Risk,

	/// <summary>
	/// <para>One or several transfer limits are reached, e.g. monthly transfer limit. Check the accompanying <c>description</c> field to understand which limit has been reached.</para>
	/// </summary>
	[EnumMember(Value = "TRANSFER_LIMIT_REACHED")]
	TransferLimitReached,

	/// <summary>
	/// <para>Item created via a manual entry flow (i.e. Same-Day Micro-deposit, Instant Micro-deposit, or database-based verification), limited information available.</para>
	/// </summary>
	[EnumMember(Value = "MANUALLY_VERIFIED_ITEM")]
	ManuallyVerifiedItem,

	/// <summary>
	/// <para>Unable to collect the account information due to Item staleness. Can be resolved by using Link and setting <a href="https://plaid.com/docs/api/link/#link-token-create-request-transfer-authorization-id"><c>transfer.authorization_id</c></a> in the request to <c>/link/token/create</c>.</para>
	/// </summary>
	[EnumMember(Value = "ITEM_LOGIN_REQUIRED")]
	ItemLoginRequired,

	/// <summary>
	/// <para>The Payment Profile associated with the call to <c>/transfer/authorization/create</c> is in a state that requires the end user to re-authenticate. Can be resolved by using Link to refresh the Payment Profile.</para>
	/// </summary>
	[EnumMember(Value = "PAYMENT_PROFILE_LOGIN_REQUIRED")]
	PaymentProfileLoginRequired,

	/// <summary>
	/// <para>Unable to collect the account information due to an unspecified error.</para>
	/// </summary>
	[EnumMember(Value = "ERROR")]
	Error,

	/// <summary>
	/// <para>Item created via <c>/transfer/migrate_account</c> endpoint, limited information available.</para>
	/// </summary>
	[EnumMember(Value = "MIGRATED_ACCOUNT_ITEM")]
	MigratedAccountItem,

	/// <summary>
	/// <para>Transaction has an elevated risk of resulting in an administrative return (for example a closed, invalid, or unauthorized account).</para>
	/// </summary>
	[EnumMember(Value = "ADMIN")]
	Admin,

	/// <summary>
	/// <para>Transaction has an elevated risk of being fraudulent.</para>
	/// </summary>
	[EnumMember(Value = "FRAUD")]
	Fraud,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
