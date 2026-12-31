namespace Going.Plaid.Beta;

/// <summary>
/// <para>BetaIssuesV1SubscribeRequest defines the request schema for <c>/beta/issues/v1/subscribe</c>.</para>
/// </summary>
public partial class BetaIssuesV1SubscribeRequest : RequestBase
{
	/// <summary>
	/// <para>The KI-prefixed identifier of the known issue to subscribe to. Subscriptions to incidents are not currently supported.</para>
	/// </summary>
	[JsonPropertyName("issue_id")]
	public string IssueId { get; set; } = default!;

	/// <summary>
	/// <para>The URL that will receive issue resolution webhooks.</para>
	/// </summary>
	[JsonPropertyName("webhook")]
	public string Webhook { get; set; } = default!;

}
