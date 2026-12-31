namespace Going.Plaid.Entity;

/// <summary>
/// <para>The warning code identifies a specific kind of warning.</para>
/// </summary>
public enum CheckReportWarningCode
{
	/// <summary>
	/// <para>Account-owner information is not available.</para>
	/// </summary>
	[EnumMember(Value = "IDENTITY_UNAVAILABLE")]
	IdentityUnavailable,

	/// <summary>
	/// <para>Transactions information associated with Credit and Depository accounts are unavailable.</para>
	/// </summary>
	[EnumMember(Value = "TRANSACTIONS_UNAVAILABLE")]
	TransactionsUnavailable,

	/// <summary>
	/// <para>The user has placed a fraud alert on their Plaid Check consumer report due to suspected fraud. Please note that when a fraud alert is in place, the recipient of the consumer report has an obligation to verify the consumer's identity.</para>
	/// </summary>
	[EnumMember(Value = "USER_FRAUD_ALERT")]
	UserFraudAlert,

	/// <summary>
	/// <para>An Item was left out of the report because it had an error, expired consent or no shared accounts when the report was created. The <c>cause</c> contains the Item's <c>item_id</c> and its error. Send the user through Link update mode to repair the Item, then refresh the report. Returned only by <c>/cra/report/get</c>, and not for <c>PLAID_NETWORK</c> reports.</para>
	/// </summary>
	[EnumMember(Value = "ITEMS_OMITTED")]
	ItemsOmitted,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
