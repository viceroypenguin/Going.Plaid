namespace Going.Plaid.Entity;

/// <summary>
/// <para>The incident category. <c>CONNECTION_ERROR</c> indicates connection failures. <c>DATA_QUALITY</c> is reserved for future data quality incidents.</para>
/// </summary>
public enum SupportAPIIncidentType
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "CONNECTION_ERROR")]
	ConnectionError,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "DATA_QUALITY")]
	DataQuality,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
