namespace Going.Plaid.Entity;

/// <summary>
/// <para>Configuration parameters for the Investments product</para>
/// </summary>
public class LinkTokenInvestments
{
	/// <summary>
	/// <para>If <c>true</c>, allow self-custody crypto wallets to be added without requiring signature verification. Defaults to <c>false</c>.</para>
	/// </summary>
	[JsonPropertyName("allow_unverified_crypto_wallets")]
	public bool? AllowUnverifiedCryptoWallets { get; set; } = default!;

	/// <summary>
	/// <para>If <c>true</c>, allow users to manually enter Investments account and holdings information. Defaults to <c>false</c>.</para>
	/// </summary>
	[JsonPropertyName("allow_manual_entry")]
	public bool? AllowManualEntry { get; set; } = default!;

	/// <summary>
	/// <para>If <c>true</c>, only a 30-day initial history of investment transactions is pulled synchronously before the Link session completes, with the full history being pulled asynchronously after Link. When the full history is available, an <c>INVESTMENTS_TRANSACTIONS: HISTORICAL_UPDATE</c> webhook will be sent. If <c>false</c>, Plaid pulls the full history before the Link session completes. Only applies when <c>investments</c> is initialized in the <c>products</c> array. This field is configurable only for Plaid teams created before November 18, 2026, and will default to <c>false</c> if omitted. For Plaid teams created on or after that date, this field is ignored, and the full history is always pulled asynchronously after Link.</para>
	/// </summary>
	[JsonPropertyName("async_update")]
	public bool? AsyncUpdate { get; set; } = default!;

}
