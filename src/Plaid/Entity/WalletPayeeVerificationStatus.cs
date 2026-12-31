namespace Going.Plaid.Entity;

/// <summary>
/// <para>The outcome of a payee verification check. The values match <c>payee_verification_status</c> on wallet transactions.</para>
/// </summary>
public enum WalletPayeeVerificationStatus
{
	/// <summary>
	/// <para>The payee name fully matches the account holder.</para>
	/// </summary>
	[EnumMember(Value = "FULL_MATCH")]
	FullMatch,

	/// <summary>
	/// <para>The payee name partially matches the account holder, or the account type differs.</para>
	/// </summary>
	[EnumMember(Value = "PARTIAL_MATCH")]
	PartialMatch,

	/// <summary>
	/// <para>The payee name does not match the account holder, or the account was not found.</para>
	/// </summary>
	[EnumMember(Value = "NO_MATCH")]
	NoMatch,

	/// <summary>
	/// <para>An error occurred during payee verification.</para>
	/// </summary>
	[EnumMember(Value = "ERROR")]
	Error,

	/// <summary>
	/// <para>Payee verification could not be performed.</para>
	/// </summary>
	[EnumMember(Value = "CHECK_NOT_POSSIBLE")]
	CheckNotPossible,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
