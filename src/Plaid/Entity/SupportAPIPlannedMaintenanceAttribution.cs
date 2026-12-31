namespace Going.Plaid.Entity;

/// <summary>
/// <para>The party responsible for planned maintenance. Always <c>DATA_PARTNER</c>.</para>
/// </summary>
public enum SupportAPIPlannedMaintenanceAttribution
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "DATA_PARTNER")]
	DataPartner,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
