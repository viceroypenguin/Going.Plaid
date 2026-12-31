namespace Going.Plaid.Entity;

/// <summary>
/// <para>The type of warning.</para>
/// </summary>
public enum BusinessVerificationWarningCode
{
	/// <summary>
	/// <para>TIN verification could not be completed because the verification source was temporarily unavailable. The business verification stays <c>active</c> while Plaid retries the TIN check automatically. If the source is still unavailable after 24 hours, Plaid stops retrying, <c>business_verification.tin.summary</c> is <c>no_data</c>, and the business verification completes based on its other checks. The warning is still returned after the verification completes.</para>
	/// </summary>
	[EnumMember(Value = "TIN_VERIFICATION_UNAVAILABLE")]
	TinVerificationUnavailable,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
