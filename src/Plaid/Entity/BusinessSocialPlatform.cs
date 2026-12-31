namespace Going.Plaid.Entity;

/// <summary>
/// <para>The platform the profile is on. <c>linkedin_personal</c> is a personal LinkedIn profile and <c>linkedin_company</c> is a LinkedIn company page. <c>x</c> includes profiles on twitter.com.</para>
/// </summary>
public enum BusinessSocialPlatform
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "linkedin_personal")]
	LinkedinPersonal,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "linkedin_company")]
	LinkedinCompany,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "instagram")]
	Instagram,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "facebook")]
	Facebook,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "youtube")]
	Youtube,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "tiktok")]
	Tiktok,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "pinterest")]
	Pinterest,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "x")]
	X,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
