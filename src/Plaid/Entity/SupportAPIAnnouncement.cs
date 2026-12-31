namespace Going.Plaid.Entity;

/// <summary>
/// <para>A customer-facing announcement about an institution. Announcement content and visibility are shared across all clients.</para>
/// </summary>
public record SupportAPIAnnouncement
{
	/// <summary>
	/// <para>The announcement identifier.</para>
	/// </summary>
	[JsonPropertyName("announcement_id")]
	public string AnnouncementId { get; init; } = default!;

	/// <summary>
	/// <para>The identifier of the institution the announcement applies to.</para>
	/// </summary>
	[JsonPropertyName("institution_id")]
	public string InstitutionId { get; init; } = default!;

	/// <summary>
	/// <para>The name of the institution the announcement applies to.</para>
	/// </summary>
	[JsonPropertyName("institution_name")]
	public string InstitutionName { get; init; } = default!;

	/// <summary>
	/// <para>The customer-facing announcement title.</para>
	/// </summary>
	[JsonPropertyName("title")]
	public string Title { get; init; } = default!;

	/// <summary>
	/// <para>The customer-facing announcement text.</para>
	/// </summary>
	[JsonPropertyName("description")]
	public string Description { get; init; } = default!;

	/// <summary>
	/// <para>The time the announcement becomes active, in ISO 8601 format.</para>
	/// </summary>
	[JsonPropertyName("start_time")]
	public DateTimeOffset StartTime { get; init; } = default!;

	/// <summary>
	/// <para>The time the announcement expires, in ISO 8601 format. <c>null</c> means the announcement does not expire.</para>
	/// </summary>
	[JsonPropertyName("end_time")]
	public DateTimeOffset? EndTime { get; init; } = default!;

}
