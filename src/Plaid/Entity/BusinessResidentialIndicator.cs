namespace Going.Plaid.Entity;

/// <summary>
/// <para>Whether the data provider classified the address as <c>residential</c> or <c>commercial</c>. <c>null</c> when the provider did not classify it.</para>
/// </summary>
public enum BusinessResidentialIndicator
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "residential")]
	Residential,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "commercial")]
	Commercial,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
