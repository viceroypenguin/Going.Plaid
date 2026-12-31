namespace Going.Plaid.Entity;

/// <summary>
/// 
/// </summary>
public enum AssetReportTransactionType
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "digital")]
	Digital,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "place")]
	Place,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "special")]
	Special,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "unresolved")]
	Unresolved,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
