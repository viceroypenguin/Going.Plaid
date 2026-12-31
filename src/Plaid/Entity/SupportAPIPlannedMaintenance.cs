namespace Going.Plaid.Entity;

/// <summary>
/// <para>A planned maintenance window at one or more institutions.</para>
/// </summary>
public record SupportAPIPlannedMaintenance
{
	/// <summary>
	/// <para>The institutions affected by the maintenance window.</para>
	/// </summary>
	[JsonPropertyName("institutions")]
	public IReadOnlyList<Entity.SupportAPIInstitution> Institutions { get; init; } = default!;

	/// <summary>
	/// <para>The party responsible for planned maintenance. Always <c>DATA_PARTNER</c>.</para>
	/// </summary>
	[JsonPropertyName("attribution")]
	public Entity.SupportAPIPlannedMaintenanceAttribution Attribution { get; init; } = default!;

	/// <summary>
	/// <para>The maintenance status. <c>SCHEDULED</c>: maintenance has not started. <c>IN_PROGRESS</c>: maintenance is underway. <c>COMPLETED</c>: maintenance has finished.</para>
	/// </summary>
	[JsonPropertyName("status")]
	public Entity.SupportAPIPlannedMaintenanceStatus Status { get; init; } = default!;

	/// <summary>
	/// <para>The expected start time of this maintenance occurrence, in ISO 8601 format.</para>
	/// </summary>
	[JsonPropertyName("start_time")]
	public DateTimeOffset StartTime { get; init; } = default!;

	/// <summary>
	/// <para>The expected end time of this maintenance occurrence, in ISO 8601 format. Maintenance may remain <c>IN_PROGRESS</c> after this time.</para>
	/// </summary>
	[JsonPropertyName("end_time")]
	public DateTimeOffset EndTime { get; init; } = default!;

	/// <summary>
	/// <para>Whether this maintenance window recurs. <c>start_time</c> and <c>end_time</c> describe a particular occurrence.</para>
	/// </summary>
	[JsonPropertyName("is_recurring")]
	public bool IsRecurring { get; init; } = default!;

	/// <summary>
	/// <para>The effects of maintenance on new connections and data updates.</para>
	/// </summary>
	[JsonPropertyName("behaviors")]
	public IReadOnlyList<Entity.SupportAPIPlannedMaintenanceBehavior> Behaviors { get; init; } = default!;

}
