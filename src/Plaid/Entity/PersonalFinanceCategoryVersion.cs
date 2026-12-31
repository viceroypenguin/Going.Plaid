namespace Going.Plaid.Entity;

/// <summary>
/// <para>Indicates which version of the personal finance category taxonomy is being used. <a href="https://plaid.com/documents/pfc-taxonomy-all.csv">View PFCv2 and PFCv1 taxonomies</a>.</para>
/// </summary>
public enum PersonalFinanceCategoryVersion
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "v1")]
	V1,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "v2")]
	V2,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
