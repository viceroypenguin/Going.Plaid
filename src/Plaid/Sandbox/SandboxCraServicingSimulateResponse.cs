namespace Going.Plaid.Sandbox;

/// <summary>
/// <para>SandboxCraServicingSimulateResponse defines the response schema for <c>/sandbox/cra/servicing/simulate</c></para>
/// </summary>
public record SandboxCraServicingSimulateResponse : ResponseBase
{
	/// <summary>
	/// <para>The <c>cra-report</c> token for the seeded snapshot. Pass as <c>report_id</c> to <c>/cra/report/get</c> with <c>decision_stage</c> set to <c>SERVICING</c>. Omitted when <c>error_webhook_code</c> was used.</para>
	/// </summary>
	[JsonPropertyName("report_id")]
	public string? ReportId { get; init; } = default!;

}
