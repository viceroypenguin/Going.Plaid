namespace Going.Plaid.Entity;

/// <summary>
/// <para>Modeled income values for a given time period.</para>
/// </summary>
public record CraVerificationIncomeValues
{
	/// <summary>
	/// <para>Estimated gross income. For <c>EARNED_INCOME.SALARY</c> streams, Plaid estimates gross income from net income by adding back estimated income tax, Social Security, Medicare, and estimated 401(k) and health insurance withholdings. For <c>RETIREMENT.*</c> streams, Plaid adds back estimated income tax only. For all other income categories, <c>gross_income</c> equals <c>net_income</c>.</para>
	/// </summary>
	[JsonPropertyName("gross_income")]
	public decimal GrossIncome { get; init; } = default!;

	/// <summary>
	/// <para>Net Income estimated from observed transactions.</para>
	/// </summary>
	[JsonPropertyName("net_income")]
	public decimal NetIncome { get; init; } = default!;

}
