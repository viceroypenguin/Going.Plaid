namespace Going.Plaid.Entity;

/// <summary>
/// <para>Where the data provider found the record: <c>secretary_of_state</c> for a Secretary of State filing, or <c>online</c> for an online source.</para>
/// </summary>
public enum BusinessEntitySource
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "secretary_of_state")]
	SecretaryOfState,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "online")]
	Online,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
