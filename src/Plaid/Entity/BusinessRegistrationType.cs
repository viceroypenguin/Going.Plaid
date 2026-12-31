namespace Going.Plaid.Entity;

/// <summary>
/// <para>Whether the registration is <c>domestic</c>, in the state where the business was first registered, or <c>foreign</c>, in another state where it registered to operate. <c>unknown</c> means the data provider could not tell. <c>null</c> when not available.</para>
/// </summary>
public enum BusinessRegistrationType
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "domestic")]
	Domestic,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "foreign")]
	Foreign,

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
