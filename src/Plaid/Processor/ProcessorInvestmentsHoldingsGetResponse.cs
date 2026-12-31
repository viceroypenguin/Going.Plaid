namespace Going.Plaid.Processor;

/// <summary>
/// <para>ProcessorInvestmentsHoldingsGetResponse defines the response schema for <c>/processor/investments/holdings/get</c></para>
/// </summary>
public record ProcessorInvestmentsHoldingsGetResponse : ResponseBase
{
	/// <summary>
	/// <para>A single account at a financial institution, with additional investment-specific balance information.</para>
	/// </summary>
	[JsonPropertyName("account")]
	public Entity.InvestmentAccount Account { get; init; } = default!;

	/// <summary>
	/// <para>The holdings belonging to investment accounts associated with the Item. Details of the securities in the holdings are provided in the <c>securities</c> field.</para>
	/// <para>An account can contain multiple holdings with the same <c>security_id</c>, such as when the institution reports a security as separate positions by contribution source or vesting schedule. Holdings have no unique identifier, and no combination of holding fields is guaranteed to be unique. Treat each response as a complete snapshot of the account's holdings that replaces any holdings you stored previously. To combine holdings into one entry per security, add up the <c>quantity</c>, <c>institution_value</c>, and <c>cost_basis</c> of the holdings that share an <c>account_id</c> and <c>security_id</c>.</para>
	/// </summary>
	[JsonPropertyName("holdings")]
	public IReadOnlyList<Entity.Holding> Holdings { get; init; } = default!;

	/// <summary>
	/// <para>Objects describing the securities held in the account.</para>
	/// </summary>
	[JsonPropertyName("securities")]
	public IReadOnlyList<Entity.Security> Securities { get; init; } = default!;

	/// <summary>
	/// <para>When true, this field indicates that the Item's portfolio was manually created with the Investments Fallback flow.</para>
	/// </summary>
	[JsonPropertyName("is_investments_fallback_item")]
	public bool? IsInvestmentsFallbackItem { get; init; } = default!;

}
