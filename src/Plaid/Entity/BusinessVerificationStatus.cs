namespace Going.Plaid.Entity;

/// <summary>
/// <para>Status of the overall business verification. Read this status for the overall outcome and individual check results for supporting details.</para>
/// </summary>
public enum BusinessVerificationStatus
{
	/// <summary>
	/// <para>The verification is in progress and one or more checks have not finished.</para>
	/// </summary>
	[EnumMember(Value = "active")]
	Active,

	/// <summary>
	/// <para>The verification has completed and passed.</para>
	/// </summary>
	[EnumMember(Value = "success")]
	Success,

	/// <summary>
	/// <para>The verification has completed and failed.</para>
	/// </summary>
	[EnumMember(Value = "failed")]
	Failed,

	/// <summary>
	/// <para>The template's watchlist screening found potential hits that your team must review in the Plaid Dashboard before the verification can complete. <c>completed_at</c> is <c>null</c> while the verification is in this state. After the review, the status moves to <c>success</c> or <c>failed</c>, or returns to <c>active</c> if other checks are still running.</para>
	/// </summary>
	[EnumMember(Value = "pending_review")]
	PendingReview,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
