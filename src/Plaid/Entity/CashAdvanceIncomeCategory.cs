namespace Going.Plaid.Entity;

/// <summary>
/// <para>The category of an income stream.</para>
/// </summary>
public record CashAdvanceIncomeCategory
{
	/// <summary>
	/// <para>The primary income category: <c>EARNED_INCOME</c>, <c>RETIREMENT</c>, or <c>BENEFITS</c>. Only streams in these categories are returned.</para>
	/// </summary>
	[JsonPropertyName("primary")]
	public string? Primary { get; init; } = default!;

}
