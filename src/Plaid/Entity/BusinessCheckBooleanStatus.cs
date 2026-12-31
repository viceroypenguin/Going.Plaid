namespace Going.Plaid.Entity;

/// <summary>
/// <para>Tri-state boolean status. <c>yes</c> means true, <c>no</c> means false, and <c>no_data</c> means the check could not determine a value.</para>
/// </summary>
public enum BusinessCheckBooleanStatus
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "yes")]
	Yes,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "no")]
	No,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "no_data")]
	NoData,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
