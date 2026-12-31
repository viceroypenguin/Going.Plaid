namespace Going.Plaid.Entity;

/// <summary>
/// <para>Defines configuration options to generate a Base Report</para>
/// </summary>
public class CraCheckReportCreateBaseReportOptions
{
	/// <summary>
	/// <para>Client-generated identifier, which can be used by lenders to track loan applications. This field is deprecated. Use the <c>client_report_id</c> field at the top level of the request instead.</para>
	/// </summary>
	[JsonPropertyName("client_report_id")]
	[Obsolete]
	public string? ClientReportId { get; set; } = default!;

	/// <summary>
	/// <para>Specifies options for creating reports that can be shared with GSEs for mortgage verification.</para>
	/// </summary>
	[JsonPropertyName("gse_options")]
	public Entity.CraCheckReportGSEOptions? GseOptions { get; set; } = default!;

	/// <summary>
	/// <para>Indicates that the report must include identity information. If identity information is not available, the report will fail.</para>
	/// </summary>
	[JsonPropertyName("require_identity")]
	public bool? RequireIdentity { get; set; } = default!;

	/// <summary>
	/// <para>Options for configuring Home Lending Report (Verification Report) generation.</para>
	/// </summary>
	[JsonPropertyName("home_lending_report_options")]
	public Entity.CraCheckReportHomeLendingReportOptions? HomeLendingReportOptions { get; set; } = default!;

	/// <summary>
	/// <para>When set to <c>true</c>, this option excludes account transaction records from the Base Report before it is stored. In the <c>/cra/check_report/base_report/get</c> response, each account's <c>transactions</c> field remains present as an empty array. This option does not affect insight calculations.</para>
	/// <para>Omitting this option or setting it to <c>null</c> or <c>false</c> preserves existing behavior. These values do not override any client configuration that excludes transactions.</para>
	/// <para>Requests with <c>exclude_transactions</c> set to <c>true</c> are rejected with an <c>INVALID_FIELD</c> error if they also request GSE or Home Lending reports. A Base Report created with this option set to <c>true</c> cannot be used to generate those reports later. Requests that set both <c>exclude_transactions</c> and <c>include_investments</c> to <c>true</c> are also rejected with an <c>INVALID_FIELD</c> error.</para>
	/// </summary>
	[JsonPropertyName("exclude_transactions")]
	public bool? ExcludeTransactions { get; set; } = default!;

	/// <summary>
	/// <para>The version of the Base Report to use. <c>V1</c> and <c>V2</c> are supported. Defaults to <c>V1</c>. Requests that set <c>V2</c> and also request GSE or Home Lending reports are rejected with an <c>INVALID_FIELD</c> error.</para>
	/// </summary>
	[JsonPropertyName("base_report_version")]
	public Entity.BaseReportVersion? BaseReportVersion { get; set; } = default!;

}
