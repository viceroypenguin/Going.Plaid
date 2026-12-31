namespace Going.Plaid.Cra;

/// <summary>
/// <para>CraServicingSubscriptionCreateRequest defines the request schema for <c>/cra/servicing/subscription/create</c>.</para>
/// </summary>
public partial class CraServicingSubscriptionCreateRequest : RequestBase
{
	/// <summary>
	/// <para>A unique user identifier, created by <c>/user/create</c>. Integrations that began using <c>/user/create</c> after December 10, 2025 use this field to identify a user instead of the <c>user_token</c>. For more details, see <a href="https://plaid.com/docs/api/users/user-apis">New User APIs</a>.</para>
	/// </summary>
	[JsonPropertyName("user_id")]
	public string UserId { get; set; } = default!;

	/// <summary>
	/// <para>Determines whose items are used. <c>PLAID_NETWORK</c> (default) uses the Plaid Network view of the user's profile. <c>CLIENT_USER</c> uses only the items linked by this client.</para>
	/// </summary>
	[JsonPropertyName("scope")]
	public Entity.CraReportScope Scope { get; set; } = default!;

	/// <summary>
	/// <para>The cadence at which products are generated and webhooks are fired. Required for Servicing subscriptions.</para>
	/// </summary>
	[JsonPropertyName("cadence")]
	public Entity.CraSubscriptionCadence? Cadence { get; set; } = default!;

	/// <summary>
	/// <para>The URL to which the webhook should be sent. If provided, this will override the URL set in the dashboard.</para>
	/// </summary>
	[JsonPropertyName("webhook")]
	public string? Webhook { get; set; } = default!;

	/// <summary>
	/// <para>The products included in this subscription. <c>options</c> are not supported for <c>cra_base_report</c> on servicing subscriptions.</para>
	/// </summary>
	[JsonPropertyName("products")]
	public IReadOnlyList<Entity.CraReportProduct> Products { get; set; } = default!;

	/// <summary>
	/// <para>The number of days of history to include in each report the subscription generates. Defaults to 184. Maximum is 731. If a value lower than 180 is provided, a minimum of 180 days of history will be requested. Only supported for subscriptions with a <c>cadence</c>; must be null or omitted otherwise.</para>
	/// </summary>
	[JsonPropertyName("days_requested")]
	public int? DaysRequested { get; set; } = default!;

}
