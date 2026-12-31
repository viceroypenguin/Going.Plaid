namespace Going.Plaid.Entity;

/// <summary>
/// <para>An optional object to be used with the request. If specified, <c>options</c> must not be <c>null</c>.</para>
/// </summary>
public class TransactionsRecurringGetRequestOptions
{
	/// <summary>
	/// <para>Personal finance categories are now returned by default.</para>
	/// </summary>
	[JsonPropertyName("include_personal_finance_category")]
	[Obsolete]
	public bool? IncludePersonalFinanceCategory { get; set; } = default!;

	/// <summary>
	/// <para>Indicates which version of the personal finance category taxonomy is being used. <a href="https://plaid.com/documents/pfc-taxonomy-all.csv">View PFCv2 and PFCv1 taxonomies</a>.</para>
	/// </summary>
	[JsonPropertyName("personal_finance_category_version")]
	public Entity.PersonalFinanceCategoryVersion? PersonalFinanceCategoryVersion { get; set; } = default!;

}
