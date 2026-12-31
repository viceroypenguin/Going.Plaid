namespace Going.Plaid.Entity;

/// <summary>
/// <para>The status to set on a screening.</para>
/// </summary>
public enum UpdateWatchlistScreeningStatus
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "rejected")]
	Rejected,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "pending_review")]
	PendingReview,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "cleared")]
	Cleared,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
