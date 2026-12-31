namespace Going.Plaid.Entity;

/// <summary>
/// <para>Results from the initial entity watchlist screening for this business verification. When watchlist screening isn't configured on the template, the object is still returned, with a <c>status</c> of <c>not_applicable</c>.</para>
/// </summary>
public record BusinessWatchlistScreeningCheck
{
	/// <summary>
	/// <para>Status of the initial entity watchlist screening for this business verification. Once the screening is cleared or rejected, this status doesn't change, even if ongoing monitoring later updates the screening.</para>
	/// </summary>
	[JsonPropertyName("status")]
	public Entity.BusinessWatchlistScreeningStatus Status { get; init; } = default!;

	/// <summary>
	/// <para>The ID of the entity watchlist screening created for this business verification. Use it to match <c>ENTITY_SCREENING</c> webhooks or to retrieve the screening's hits with <c>/watchlist_screening/entity/get</c>. <c>null</c> until the screening is created, or when watchlist screening isn't configured on the template.</para>
	/// </summary>
	[JsonPropertyName("entity_watchlist_screening_id")]
	public string? EntityWatchlistScreeningId { get; init; } = default!;

}
