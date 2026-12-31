namespace Going.Plaid.Beta;

/// <summary>
/// <para>BetaIssuesV1GetRequest defines the request schema for <c>/beta/issues/v1/get</c>.</para>
/// </summary>
public partial class BetaIssuesV1GetRequest : RequestBase
{
	/// <summary>
	/// <para>The KI-prefixed identifier of the known issue to retrieve.</para>
	/// </summary>
	[JsonPropertyName("issue_id")]
	public string IssueId { get; set; } = default!;

}
