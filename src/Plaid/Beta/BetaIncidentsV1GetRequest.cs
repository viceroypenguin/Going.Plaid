namespace Going.Plaid.Beta;

/// <summary>
/// <para>BetaIncidentsV1GetRequest defines the request schema for <c>/beta/incidents/v1/get</c>.</para>
/// </summary>
public partial class BetaIncidentsV1GetRequest : RequestBase
{
	/// <summary>
	/// <para>The stable public identifier of the incident to retrieve.</para>
	/// </summary>
	[JsonPropertyName("incident_id")]
	public string IncidentId { get; set; } = default!;

}
