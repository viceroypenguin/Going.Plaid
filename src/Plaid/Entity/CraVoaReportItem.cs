namespace Going.Plaid.Entity;

/// <summary>
/// <para>A representation of an Item within a VOA report.</para>
/// </summary>
public record CraVoaReportItem
{
	/// <summary>
	/// <para>Data about each of the accounts open on the Item. Investment accounts are included only when <c>include_investments</c> in <c>/cra/check_report/create</c> or <c>cra_options.include_investments</c> in <c>/link/token/create</c> was <c>true</c>. They are excluded if recent investment data was unavailable at report generation.</para>
	/// </summary>
	[JsonPropertyName("accounts")]
	public IReadOnlyList<Entity.CraVoaReportAccount> Accounts { get; init; } = default!;

	/// <summary>
	/// <para>The full financial institution name associated with the Item.</para>
	/// </summary>
	[JsonPropertyName("institution_name")]
	public string InstitutionName { get; init; } = default!;

	/// <summary>
	/// <para>The id of the financial institution associated with the Item.</para>
	/// </summary>
	[JsonPropertyName("institution_id")]
	public string InstitutionId { get; init; } = default!;

	/// <summary>
	/// <para>The <c>item_id</c> of the Item associated with this webhook, warning, or error</para>
	/// </summary>
	[JsonPropertyName("item_id")]
	public string ItemId { get; init; } = default!;

	/// <summary>
	/// <para>The date and time when this Item's data was last retrieved from the financial institution, in <a href="https://wikipedia.org/wiki/ISO_8601">ISO 8601</a> format.</para>
	/// </summary>
	[JsonPropertyName("last_update_time")]
	public DateTimeOffset LastUpdateTime { get; init; } = default!;

}
