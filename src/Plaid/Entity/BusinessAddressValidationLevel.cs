namespace Going.Plaid.Entity;

/// <summary>
/// <para>How completely the data provider validated the submitted address against postal records. <c>full</c>: the whole address, including any unit, matched a known deliverable address. <c>partial</c>: only part of the address matched, for example the building but not the suite. <c>invalid</c>: the address could not be matched to a known address. <c>null</c> when the provider returned a standardized address without a validation level.</para>
/// </summary>
public enum BusinessAddressValidationLevel
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "full")]
	Full,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "partial")]
	Partial,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "invalid")]
	Invalid,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
