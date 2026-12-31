namespace Going.Plaid.Entity;

/// <summary>
/// <para>Plaid Check report details for the Link session.</para>
/// </summary>
public record LinkSessionCraReportResult
{
	/// <summary>
	/// <para>The identifier of the report being generated. Use it to retrieve the report with <c>/cra/report/get</c> once its products are ready. <c>null</c> if no report identifier is available for the session.</para>
	/// </summary>
	[JsonPropertyName("report_id")]
	public string? ReportId { get; init; } = default!;

}
