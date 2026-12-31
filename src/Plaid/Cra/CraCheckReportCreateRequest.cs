namespace Going.Plaid.Cra;

/// <summary>
/// <para>CraCheckReportCreateRequest defines the request schema for <c>/cra/check_report/create</c>.</para>
/// </summary>
public partial class CraCheckReportCreateRequest : RequestBase
{
	/// <summary>
	/// <para>A unique user identifier, created by <c>/user/create</c>. Integrations that began using <c>/user/create</c> after December 10, 2025 use this field to identify a user instead of the <c>user_token</c>. For more details, see <a href="https://plaid.com/docs/api/users/user-apis">New User APIs</a>.</para>
	/// </summary>
	[JsonPropertyName("user_id")]
	public string? UserId { get; set; } = default!;

	/// <summary>
	/// <para>The user token associated with the user for which data is being requested. This field is used only by customers with pre-existing integrations that already use the <c>user_token</c> field. All other customers should use the <c>user_id</c> instead. For more details, see <a href="https://plaid.com/docs/api/users/user-apis">New User APIs</a>.</para>
	/// </summary>
	[JsonPropertyName("user_token")]
	public string? UserToken { get; set; } = default!;

	/// <summary>
	/// <para>The destination URL to which webhooks will be sent. When the request uses a delegated OAuth2 access token, the webhooks for this report go to the URL the partner provides here.</para>
	/// </summary>
	[JsonPropertyName("webhook")]
	public string Webhook { get; set; } = default!;

	/// <summary>
	/// <para>The number of days of data to request for the report. Maximum is 731.</para>
	/// </summary>
	[JsonPropertyName("days_requested")]
	public int DaysRequested { get; set; } = default!;

	/// <summary>
	/// <para>The minimum number of days of data required for the report to be successfully generated.</para>
	/// </summary>
	[JsonPropertyName("days_required")]
	public int? DaysRequired { get; set; } = default!;

	/// <summary>
	/// <para>Client-generated identifier, which can be used by lenders to track loan applications.</para>
	/// </summary>
	[JsonPropertyName("client_report_id")]
	public string? ClientReportId { get; set; } = default!;

	/// <summary>
	/// <para>Specifies a list of products to generate when creating the report (in addition to the Base Report, which is always generated except for requests for only <c>cra_network_insights</c> or for FICO-only Partner Insights). These products will be made available before a success webhook is sent. Note that specifying <c>cra_partner_insights</c> in this field will trigger a billable event. Other products are not billed until the respective reports are retrieved via their product-specific <c>/get</c> endpoints.</para>
	/// </summary>
	[JsonPropertyName("products")]
	public IReadOnlyList<Entity.Products>? Products { get; set; } = default!;

	/// <summary>
	/// <para>Defines configuration options to generate a Base Report</para>
	/// </summary>
	[JsonPropertyName("base_report")]
	public Entity.CraCheckReportCreateBaseReportOptions? BaseReport { get; set; } = default!;

	/// <summary>
	/// <para>Defines configuration options to generate Cashflow Insights</para>
	/// </summary>
	[JsonPropertyName("cashflow_insights")]
	public Entity.CraCheckReportCreateCashflowInsightsOptions? CashflowInsights { get; set; } = default!;

	/// <summary>
	/// <para>Defines configuration to generate Partner Insights.</para>
	/// </summary>
	[JsonPropertyName("partner_insights")]
	public Entity.CraCheckReportCreatePartnerInsightsOptions? PartnerInsights { get; set; } = default!;

	/// <summary>
	/// <para>Defines configuration options to generate the LendScore</para>
	/// </summary>
	[JsonPropertyName("lend_score")]
	public Entity.CraCheckReportCreateLendScoreOptions? LendScore { get; set; } = default!;

	/// <summary>
	/// <para>Defines configuration options to generate Network Insights</para>
	/// </summary>
	[JsonPropertyName("network_insights")]
	public Entity.CraCheckReportCreateNetworkInsightsOptions? NetworkInsights { get; set; } = default!;

	/// <summary>
	/// <para>Indicates that investment data should be extracted from the linked account(s).</para>
	/// </summary>
	[JsonPropertyName("include_investments")]
	public bool? IncludeInvestments { get; set; } = default!;

	/// <summary>
	/// <para>Defines configuration options to generate Income Insights.</para>
	/// </summary>
	[JsonPropertyName("income_insights")]
	public Entity.CraCheckReportCreateIncomeInsightsOptions? IncomeInsights { get; set; } = default!;

	/// <summary>
	/// <para>Describes the reason you are generating a Consumer Report for this user. When calling <c>/link/token/create</c>, this field is required when using Plaid Check (CRA) products; invalid if not using Plaid Check (CRA) products.</para>
	/// </summary>
	[JsonPropertyName("consumer_report_permissible_purpose")]
	public Entity.ConsumerReportPermissiblePurpose ConsumerReportPermissiblePurpose { get; set; } = default!;

}
