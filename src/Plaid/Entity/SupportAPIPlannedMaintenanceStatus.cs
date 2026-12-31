namespace Going.Plaid.Entity;

/// <summary>
/// <para>The maintenance status. <c>SCHEDULED</c>: maintenance has not started. <c>IN_PROGRESS</c>: maintenance is underway. <c>COMPLETED</c>: maintenance has finished.</para>
/// </summary>
public enum SupportAPIPlannedMaintenanceStatus
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "SCHEDULED")]
	Scheduled,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "IN_PROGRESS")]
	InProgress,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "COMPLETED")]
	Completed,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
