namespace Going.Plaid.Entity;

/// <summary>
/// <para>Status of the initial entity watchlist screening for this business verification. Once the screening is cleared or rejected, this status doesn't change, even if ongoing monitoring later updates the screening.</para>
/// </summary>
public enum BusinessWatchlistScreeningStatus
{
	/// <summary>
	/// <para>Watchlist screening is configured on the template, but the screening is waiting for an earlier step of the verification to finish before it's created.</para>
	/// </summary>
	[EnumMember(Value = "waiting_for_prerequisite")]
	WaitingForPrerequisite,

	/// <summary>
	/// <para>Watchlist screening is configured on the template and the screening is being created or run.</para>
	/// </summary>
	[EnumMember(Value = "active")]
	Active,

	/// <summary>
	/// <para>The screening needs review by your team.</para>
	/// </summary>
	[EnumMember(Value = "pending_review")]
	PendingReview,

	/// <summary>
	/// <para>The screening was cleared.</para>
	/// </summary>
	[EnumMember(Value = "success")]
	Success,

	/// <summary>
	/// <para>The screening was rejected.</para>
	/// </summary>
	[EnumMember(Value = "failed")]
	Failed,

	/// <summary>
	/// <para>Watchlist screening isn't configured on the template version used for this verification.</para>
	/// </summary>
	[EnumMember(Value = "not_applicable")]
	NotApplicable,

	/// <summary>
	/// <para>The screening's result was overridden to pass by a reviewer.</para>
	/// </summary>
	[EnumMember(Value = "manually_approved")]
	ManuallyApproved,

	/// <summary>
	/// <para>The screening's result was overridden to fail by a reviewer.</para>
	/// </summary>
	[EnumMember(Value = "manually_rejected")]
	ManuallyRejected,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
