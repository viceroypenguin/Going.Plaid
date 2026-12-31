namespace Going.Plaid.Entity;

/// <summary>
/// <para>Strength of evidence supporting the predicted industry classification, not a percentage probability or business-risk assessment.</para>
/// </summary>
public enum BusinessIndustryConfidence
{
	/// <summary>
	/// <para>Low confidence based on less conclusive evidence; the prediction may still be correct.</para>
	/// </summary>
	[EnumMember(Value = "low")]
	Low,

	/// <summary>
	/// <para>Moderate confidence in the classification.</para>
	/// </summary>
	[EnumMember(Value = "medium")]
	Medium,

	/// <summary>
	/// <para>High confidence in the classification.</para>
	/// </summary>
	[EnumMember(Value = "high")]
	High,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
