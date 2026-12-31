namespace Going.Plaid.AssetReport;

/// <summary>
/// <para>AssetReportGetResponse defines the response schema for <c>/asset_report/get</c></para>
/// </summary>
public record AssetReportGetResponse : ResponseBase
{
	/// <summary>
	/// <para>An object representing an Asset Report</para>
	/// </summary>
	[JsonPropertyName("report")]
	public Entity.AssetReport Report { get; init; } = default!;

	/// <summary>
	/// <para>Warnings about data Plaid couldn't retrieve for a report that otherwise generated successfully, such as missing owner, transactions, investments, or Bank Income Insights data.</para>
	/// </summary>
	[JsonPropertyName("warnings")]
	public IReadOnlyList<Entity.Warning> Warnings { get; init; } = default!;

}
