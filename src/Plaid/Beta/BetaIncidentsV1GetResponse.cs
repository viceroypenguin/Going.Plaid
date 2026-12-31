namespace Going.Plaid.Beta;

/// <summary>
/// <para>BetaIncidentsV1GetResponse defines the response schema for <c>/beta/incidents/v1/get</c>.</para>
/// </summary>
public record BetaIncidentsV1GetResponse : ResponseBase
{
	/// <summary>
	/// <para>A customer-visible institution incident. Incident content and visibility are shared across all clients.</para>
	/// </summary>
	[JsonPropertyName("incident")]
	public Entity.SupportAPIIncident Incident { get; init; } = default!;

}
