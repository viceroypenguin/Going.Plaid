namespace Going.Plaid.Beta;

/// <summary>
/// <para>BetaIssuesV1MatchResponse defines the response schema for <c>/beta/issues/v1/match</c>.</para>
/// </summary>
public record BetaIssuesV1MatchResponse : ResponseBase
{
	/// <summary>
	/// <para>The identifier of the Item used to match support information.</para>
	/// </summary>
	[JsonPropertyName("item_id")]
	public string ItemId { get; init; } = default!;

	/// <summary>
	/// <para>Known issues matched to the Item. May be empty.</para>
	/// </summary>
	[JsonPropertyName("issues")]
	public IReadOnlyList<Entity.BetaIssuesV1Issue> Issues { get; init; } = default!;

	/// <summary>
	/// <para>Institution incidents matched to the Item. May be empty.</para>
	/// </summary>
	[JsonPropertyName("incidents")]
	public IReadOnlyList<Entity.SupportAPIIncident> Incidents { get; init; } = default!;

	/// <summary>
	/// <para>Planned maintenance matched to the Item. May be empty.</para>
	/// </summary>
	[JsonPropertyName("planned_maintenance")]
	public IReadOnlyList<Entity.SupportAPIPlannedMaintenance> PlannedMaintenance { get; init; } = default!;

	/// <summary>
	/// <para>Announcements matched to the Item. May be empty.</para>
	/// </summary>
	[JsonPropertyName("announcements")]
	public IReadOnlyList<Entity.SupportAPIAnnouncement> Announcements { get; init; } = default!;

}
