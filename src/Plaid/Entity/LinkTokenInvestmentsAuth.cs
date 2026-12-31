namespace Going.Plaid.Entity;

/// <summary>
/// <para>Configuration parameters for the Investments Move product. Masked Number Match and Stated Account Number default to <c>true</c> when omitted. Manual Entry defaults to <c>false</c>.</para>
/// </summary>
public class LinkTokenInvestmentsAuth
{
	/// <summary>
	/// <para>If <c>true</c>, show institutions that use the manual entry fallback flow. If omitted, this defaults to <c>false</c>.</para>
	/// </summary>
	[JsonPropertyName("manual_entry_enabled")]
	public bool? ManualEntryEnabled { get; set; } = default!;

	/// <summary>
	/// <para>If <c>true</c>, show institutions that use the masked number match fallback flow. If omitted, this defaults to <c>true</c>.</para>
	/// </summary>
	[JsonPropertyName("masked_number_match_enabled")]
	public bool? MaskedNumberMatchEnabled { get; set; } = default!;

	/// <summary>
	/// <para>If <c>true</c>, show institutions that use the stated account number fallback flow. If omitted, this defaults to <c>true</c>.</para>
	/// </summary>
	[JsonPropertyName("stated_account_number_enabled")]
	public bool? StatedAccountNumberEnabled { get; set; } = default!;

	/// <summary>
	/// <para>If <c>true</c>, the fee and contribution details for 401k accounts will be returned.</para>
	/// </summary>
	[JsonPropertyName("rollover_401k_enabled")]
	public bool? Rollover401kEnabled { get; set; } = default!;

}
