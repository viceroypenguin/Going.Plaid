namespace Going.Plaid.Entity;

/// <summary>
/// <para>The type of account holder the bank reported for the account. It is set only when it differs from the holder category in the request.</para>
/// </summary>
public enum WalletPayeeVerificationMatchedHolderCategory
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "personal")]
	Personal,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "business")]
	Business,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
