namespace Going.Plaid.Entity;

/// <summary>
/// <para>The version of the Base Report to use. <c>V1</c> and <c>V2</c> are supported. Defaults to <c>V1</c>. Requests that set <c>V2</c> and also request GSE or Home Lending reports are rejected with an <c>INVALID_FIELD</c> error.</para>
/// </summary>
public enum BaseReportVersion
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "V1")]
	V1,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "V2")]
	V2,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
