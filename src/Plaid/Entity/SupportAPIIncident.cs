namespace Going.Plaid.Entity;

/// <summary>
/// <para>A customer-visible institution incident. Incident content and visibility are shared across all clients.</para>
/// </summary>
public record SupportAPIIncident
{
	/// <summary>
	/// <para>The stable public identifier of the incident.</para>
	/// </summary>
	[JsonPropertyName("incident_id")]
	public string IncidentId { get; init; } = default!;

	/// <summary>
	/// <para>The incident category. <c>CONNECTION_ERROR</c> indicates connection failures. <c>DATA_QUALITY</c> is reserved for future data quality incidents.</para>
	/// </summary>
	[JsonPropertyName("incident_type")]
	public Entity.SupportAPIIncidentType IncidentType { get; init; } = default!;

	/// <summary>
	/// <para>The institutions affected by the incident.</para>
	/// </summary>
	[JsonPropertyName("institutions")]
	public IReadOnlyList<Entity.SupportAPIInstitution> Institutions { get; init; } = default!;

	/// <summary>
	/// <para>The party responsible for the incident.</para>
	/// </summary>
	[JsonPropertyName("attribution")]
	public Entity.SupportAPIIncidentAttribution Attribution { get; init; } = default!;

	/// <summary>
	/// <para>The incident status. <c>INVESTIGATING</c>: the cause is being investigated. <c>RESOLVING</c>: work is underway to resolve the incident. <c>MONITORING</c>: recovery is being monitored. <c>RESOLVED</c>: Recovery from the incident has been confirmed. <c>CLOSED</c>: The incident has been closed and no more updates are expected. <c>PAUSED</c>: resolution work is paused.</para>
	/// </summary>
	[JsonPropertyName("status")]
	public Entity.SupportAPIIncidentStatus Status { get; init; } = default!;

	/// <summary>
	/// <para>The customer-facing incident title.</para>
	/// </summary>
	[JsonPropertyName("title")]
	public string Title { get; init; } = default!;

	/// <summary>
	/// <para>The customer-visible effects of the incident.</para>
	/// </summary>
	[JsonPropertyName("behaviors")]
	public IReadOnlyList<Entity.SupportAPIIncidentBehavior> Behaviors { get; init; } = default!;

	/// <summary>
	/// <para>The public timeline of incident status updates, ordered by <c>update_time</c> from oldest to newest.</para>
	/// </summary>
	[JsonPropertyName("updates")]
	public IReadOnlyList<Entity.SupportAPIIncidentUpdate> Updates { get; init; } = default!;

	/// <summary>
	/// <para>The time the incident was opened, in ISO 8601 format. This may be after customer impact began.</para>
	/// </summary>
	[JsonPropertyName("open_time")]
	public DateTimeOffset OpenTime { get; init; } = default!;

	/// <summary>
	/// <para>The time the incident was closed, in ISO 8601 format. This may be after customer impact ended. <c>null</c> if the incident has not been closed.</para>
	/// </summary>
	[JsonPropertyName("close_time")]
	public DateTimeOffset? CloseTime { get; init; } = default!;

	/// <summary>
	/// <para>The time the incident began affecting customers, in ISO 8601 format. Defaults to <c>open_time</c> and may be revised as the investigation progresses.</para>
	/// </summary>
	[JsonPropertyName("impact_start_time")]
	public DateTimeOffset ImpactStartTime { get; init; } = default!;

	/// <summary>
	/// <para>The time the incident stopped affecting customers, in ISO 8601 format. Defaults to <c>close_time</c> and may be revised as the investigation progresses. <c>null</c> for ongoing incidents.</para>
	/// </summary>
	[JsonPropertyName("impact_end_time")]
	public DateTimeOffset? ImpactEndTime { get; init; } = default!;

}
