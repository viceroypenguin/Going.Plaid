namespace Going.Plaid.Entity;

/// <summary>
/// <para>The user's Guaranteed ACH debit limits. Daily, weekly, and monthly limits are configured ceilings, not remaining capacity. Each rolling limit is <c>null</c> when no ceiling is enabled for that window.</para>
/// </summary>
public record UserGuaranteeLimits
{
	/// <summary>
	/// <para>The user's current per-transaction guarantee limit. A zero-dollar limit is returned with a value of <c>"0.00"</c>.</para>
	/// </summary>
	[JsonPropertyName("transaction_limit")]
	public Entity.UserGuaranteeLimitsTransactionLimitObject TransactionLimit { get; init; } = default!;

	/// <summary>
	/// <para>A transfer limit amount and its currency, or <c>null</c> when the limit is not configured.</para>
	/// </summary>
	[JsonPropertyName("daily_limit")]
	public Entity.UserTransferLimitAmount? DailyLimit { get; init; } = default!;

	/// <summary>
	/// <para>A transfer limit amount and its currency, or <c>null</c> when the limit is not configured.</para>
	/// </summary>
	[JsonPropertyName("weekly_limit")]
	public Entity.UserTransferLimitAmount? WeeklyLimit { get; init; } = default!;

	/// <summary>
	/// <para>A transfer limit amount and its currency, or <c>null</c> when the limit is not configured.</para>
	/// </summary>
	[JsonPropertyName("monthly_limit")]
	public Entity.UserTransferLimitAmount? MonthlyLimit { get; init; } = default!;

}
