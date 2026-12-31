namespace Going.Plaid.User;

/// <summary>
/// <para>UserTransferLimitsGetResponse defines the response schema for <c>/user/transfer/limits/get</c>.</para>
/// </summary>
public record UserTransferLimitsGetResponse : ResponseBase
{
	/// <summary>
	/// <para>The user's Guaranteed ACH debit limits. Daily, weekly, and monthly limits are configured ceilings, not remaining capacity. Each rolling limit is <c>null</c> when no ceiling is enabled for that window.</para>
	/// </summary>
	[JsonPropertyName("guarantee_limits")]
	public Entity.UserGuaranteeLimits GuaranteeLimits { get; init; } = default!;

}
