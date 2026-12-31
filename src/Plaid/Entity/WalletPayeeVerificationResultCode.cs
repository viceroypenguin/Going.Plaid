namespace Going.Plaid.Entity;

/// <summary>
/// <para>The reason for the <c>status</c>. It is <c>null</c> when <c>status</c> is <c>ERROR</c>. Use the code, not its description, for programmatic decisions.</para>
/// </summary>
public enum WalletPayeeVerificationResultCode
{
	/// <summary>
	/// <para>The payee name matches the account holder name. The account type also matches where it was checked. Status is <c>FULL_MATCH</c>.</para>
	/// </summary>
	[EnumMember(Value = "FULL_MATCH")]
	FullMatch,

	/// <summary>
	/// <para>The payee name is similar to the account holder name but is not a full match. Status is <c>PARTIAL_MATCH</c>.</para>
	/// </summary>
	[EnumMember(Value = "NAME_PARTIAL_MATCH")]
	NamePartialMatch,

	/// <summary>
	/// <para>The name matches, but the account is personal when business was specified, or the other way round. Status is <c>PARTIAL_MATCH</c>.</para>
	/// </summary>
	[EnumMember(Value = "ACCOUNT_TYPE_MISMATCH")]
	AccountTypeMismatch,

	/// <summary>
	/// <para>The name is a partial match and the account type also differs. Status is <c>PARTIAL_MATCH</c>.</para>
	/// </summary>
	[EnumMember(Value = "NAME_PARTIAL_MATCH_ACCOUNT_TYPE_MISMATCH")]
	NamePartialMatchAccountTypeMismatch,

	/// <summary>
	/// <para>The details do not match the account records, and no more specific reason is available. Status is <c>NO_MATCH</c>.</para>
	/// </summary>
	[EnumMember(Value = "NO_MATCH")]
	NoMatch,

	/// <summary>
	/// <para>The payee's bank reports that no account exists for the account details provided. Status is <c>NO_MATCH</c>.</para>
	/// </summary>
	[EnumMember(Value = "ACCOUNT_NOT_FOUND")]
	AccountNotFound,

	/// <summary>
	/// <para>The secondary reference for the account, such as a building society roll number, could not identify the account. Status is <c>CHECK_NOT_POSSIBLE</c>.</para>
	/// </summary>
	[EnumMember(Value = "SECONDARY_REFERENCE_INVALID")]
	SecondaryReferenceInvalid,

	/// <summary>
	/// <para>The account does not support payee verification. Status is <c>CHECK_NOT_POSSIBLE</c>.</para>
	/// </summary>
	[EnumMember(Value = "ACCOUNT_NOT_SUPPORTED")]
	AccountNotSupported,

	/// <summary>
	/// <para>The account has been switched to another bank through the Current Account Switch Service. Get updated account details before checking again. Status is <c>CHECK_NOT_POSSIBLE</c>.</para>
	/// </summary>
	[EnumMember(Value = "ACCOUNT_SWITCHED")]
	AccountSwitched,

	/// <summary>
	/// <para>The payee's bank does not take part in the verification scheme. Status is <c>CHECK_NOT_POSSIBLE</c>.</para>
	/// </summary>
	[EnumMember(Value = "INSTITUTION_NOT_ENROLLED")]
	InstitutionNotEnrolled,

	/// <summary>
	/// <para>The payee's bank did not respond to the check, so no conclusion about a match is available. Status is <c>CHECK_NOT_POSSIBLE</c>.</para>
	/// </summary>
	[EnumMember(Value = "INSTITUTION_NO_RESPONSE")]
	InstitutionNoResponse,

	/// <summary>
	/// <para>The payee has opted out of name checks at their bank. Status is <c>CHECK_NOT_POSSIBLE</c>.</para>
	/// </summary>
	[EnumMember(Value = "PAYEE_OPTED_OUT")]
	PayeeOptedOut,

	/// <summary>
	/// <para>The check could not be performed and no more specific reason is available. This does not mean the details are incorrect. Status is <c>CHECK_NOT_POSSIBLE</c>.</para>
	/// </summary>
	[EnumMember(Value = "CHECK_NOT_POSSIBLE")]
	CheckNotPossible,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
