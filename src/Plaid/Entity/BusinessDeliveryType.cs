namespace Going.Plaid.Entity;

/// <summary>
/// <para>The USPS record type of the delivery point at the address, as reported by the data provider. <c>street</c>: a street address. <c>firm</c>: an address assigned to a specific business. <c>general_delivery</c>: mail held at a post office for pickup. <c>high_rise</c>: a building with many units, such as an apartment or office building. <c>post_office</c>: a PO box. <c>rural_route</c>: a rural route or highway contract address. <c>null</c> when the provider did not report one.</para>
/// </summary>
public enum BusinessDeliveryType
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "street")]
	Street,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "firm")]
	Firm,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "general_delivery")]
	GeneralDelivery,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "high_rise")]
	HighRise,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "post_office")]
	PostOffice,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "rural_route")]
	RuralRoute,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
