namespace Going.Plaid.Entity;

/// <summary>
/// <para>The kind of TIN the IRS reported. <c>unknown</c> means the IRS did not say which kind it is. <c>null</c> when no TIN was submitted (<c>summary</c> is <c>no_input</c>) or the IRS did not report a type, as when the check could not run (<c>summary</c> is <c>no_data</c>). A non-null <c>tin_type</c> does not mean the TIN matched; read <c>summary</c> for that.</para>
/// </summary>
public enum BusinessTINType
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "ein")]
	Ein,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "ssn")]
	Ssn,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "unknown")]
	Unknown,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
