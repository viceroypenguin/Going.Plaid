namespace Going.Plaid.Entity;

/// <summary>
/// <para>The incident status. <c>INVESTIGATING</c>: the cause is being investigated. <c>RESOLVING</c>: work is underway to resolve the incident. <c>MONITORING</c>: recovery is being monitored. <c>RESOLVED</c>: Recovery from the incident has been confirmed. <c>CLOSED</c>: The incident has been closed and no more updates are expected. <c>PAUSED</c>: resolution work is paused.</para>
/// </summary>
public enum SupportAPIIncidentStatus
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "INVESTIGATING")]
	Investigating,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "RESOLVING")]
	Resolving,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "MONITORING")]
	Monitoring,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "RESOLVED")]
	Resolved,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "CLOSED")]
	Closed,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "PAUSED")]
	Paused,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
