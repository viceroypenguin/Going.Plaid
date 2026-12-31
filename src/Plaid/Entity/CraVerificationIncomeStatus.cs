namespace Going.Plaid.Entity;

/// <summary>
/// <para>The status of the income source.</para>
/// </summary>
public enum CraVerificationIncomeStatus
{
	/// <summary>
	/// <para>An income stream is active when its most recent transaction is within a set number of days of the report date. The number of days depends on the pay frequency: 8 days for <c>DAILY</c>, 15 days for <c>WEEKLY</c> or <c>UNKNOWN</c>, 23 days for <c>BIWEEKLY</c> or <c>SEMI_MONTHLY</c>, and 38 days for <c>MONTHLY</c>.</para>
	/// </summary>
	[EnumMember(Value = "ACTIVE")]
	Active,

	/// <summary>
	/// <para>An income stream is inactive when its most recent transaction is not within the number of days listed for its pay frequency under <c>ACTIVE</c>.</para>
	/// </summary>
	[EnumMember(Value = "INACTIVE")]
	Inactive,

	/// <summary>
	/// <para>The income source status is unknown.</para>
	/// </summary>
	[EnumMember(Value = "UNKNOWN")]
	Unknown,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
