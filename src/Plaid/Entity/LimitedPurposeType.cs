namespace Going.Plaid.Entity;

/// <summary>
/// <para>A specific use case for a limited purpose checking account. Limited purpose checking accounts will reject or return ACH transactions that aren't for eligible use cases. For example, a <c>RENT_MORTGAGE</c> limited purpose checking account will reject ACH transactions that are not specifically rent or mortgage payments, and an <c>AUTO_LOAN</c> account will reject ACH transactions that are not auto loan payments. A <c>GENERAL_PURPOSE</c> limited purpose checking account accepts any ACH transaction within the limit the institution allows for the account.</para>
/// </summary>
public enum LimitedPurposeType
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "RENT_MORTGAGE")]
	RentMortgage,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "AUTO_LOAN")]
	AutoLoan,

	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "GENERAL_PURPOSE")]
	GeneralPurpose,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
