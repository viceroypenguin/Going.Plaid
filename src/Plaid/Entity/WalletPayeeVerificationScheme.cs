namespace Going.Plaid.Entity;

/// <summary>
/// <para>The payee verification scheme Plaid used for the check. It is chosen from the account details you provide.</para>
/// </summary>
public enum WalletPayeeVerificationScheme
{
	/// <summary>
	/// <para>Confirmation of Payee, used for UK accounts.</para>
	/// </summary>
	[EnumMember(Value = "COP")]
	Cop,

	/// <summary>
	/// <para>Verification of Payee, used for accounts identified by an IBAN.</para>
	/// </summary>
	[EnumMember(Value = "VOP")]
	Vop,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
