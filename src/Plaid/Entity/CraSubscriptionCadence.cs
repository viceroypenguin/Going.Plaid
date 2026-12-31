namespace Going.Plaid.Entity;

/// <summary>
/// <para>The cadence at which products are generated and webhooks are fired. Required for Servicing subscriptions.</para>
/// </summary>
public enum CraSubscriptionCadence
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "DAILY")]
	Daily,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
