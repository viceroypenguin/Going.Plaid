namespace Going.Plaid.Entity;

/// <summary>
/// <para>A customer-visible effect of an incident.</para>
/// </summary>
public enum SupportAPIIncidentBehavior
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "NEW_CONNECTIONS_CANNOT_BE_ESTABLISHED")]
	NewConnectionsCannotBeEstablished,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "EXISTING_CONNECTIONS_WILL_NOT_RECEIVE_UPDATES")]
	ExistingConnectionsWillNotReceiveUpdates,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "FLIPPED_TRANSACTIONS")]
	FlippedTransactions,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INCORRECT_AUTH")]
	IncorrectAuth,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INCORRECT_ACCOUNTS")]
	IncorrectAccounts,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INCORRECT_LIABILITIES")]
	IncorrectLiabilities,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INCORRECT_HOLDINGS")]
	IncorrectHoldings,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INCORRECT_TRANSACTIONS")]
	IncorrectTransactions,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "MISSING_AUTH")]
	MissingAuth,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "MISSING_ACCOUNTS")]
	MissingAccounts,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "MISSING_LIABILITIES")]
	MissingLiabilities,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "MISSING_HOLDINGS")]
	MissingHoldings,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "MISSING_TRANSACTIONS")]
	MissingTransactions,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
