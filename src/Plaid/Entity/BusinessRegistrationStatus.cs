namespace Going.Plaid.Entity;

/// <summary>
/// <para>Whether the registration is <c>active</c> or <c>inactive</c>, as the data provider normalized the state's standing. <c>unknown</c> means the provider could not tell. <c>null</c> when not available.</para>
/// </summary>
public enum BusinessRegistrationStatus
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "active")]
	Active,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "inactive")]
	Inactive,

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
