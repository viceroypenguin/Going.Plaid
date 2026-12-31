namespace Going.Plaid.Entity;

/// <summary>
/// <para>A public update in the incident timeline.</para>
/// </summary>
public record SupportAPIIncidentUpdate
{
	/// <summary>
	/// <para>The time of the update, in ISO 8601 format.</para>
	/// </summary>
	[JsonPropertyName("update_time")]
	public DateTimeOffset UpdateTime { get; init; } = default!;

	/// <summary>
	/// <para>The customer-facing description of the update.</para>
	/// </summary>
	[JsonPropertyName("description")]
	public string Description { get; init; } = default!;

	/// <summary>
	/// <para>The incident status. <c>INVESTIGATING</c>: the cause is being investigated. <c>RESOLVING</c>: work is underway to resolve the incident. <c>MONITORING</c>: recovery is being monitored. <c>RESOLVED</c>: Recovery from the incident has been confirmed. <c>CLOSED</c>: The incident has been closed and no more updates are expected. <c>PAUSED</c>: resolution work is paused.</para>
	/// </summary>
	[JsonPropertyName("status")]
	public Entity.SupportAPIIncidentStatus Status { get; init; } = default!;

}
