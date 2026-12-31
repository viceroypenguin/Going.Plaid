namespace Going.Plaid.Entity;

/// <summary>
/// <para>The review site the listing is on. <c>other</c> is a site not listed here.</para>
/// </summary>
public enum BusinessReviewSource
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "yelp")]
	Yelp,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "google")]
	Google,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "trustpilot")]
	Trustpilot,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "tripadvisor")]
	Tripadvisor,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "other")]
	Other,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
