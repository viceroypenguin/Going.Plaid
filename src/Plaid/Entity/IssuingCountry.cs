namespace Going.Plaid.Entity;

/// <summary>
/// <para>A binary match indicator specifying whether the country that issued the provided document matches the country that the user separately provided to Plaid.</para>
/// </summary>
public enum IssuingCountry
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "match")]
	Match,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "no_match")]
	NoMatch,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
