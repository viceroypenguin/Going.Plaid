namespace Going.Plaid.Entity;

/// <summary>
/// <para>An adverse media risk type.</para>
/// </summary>
public enum AdverseMediaRiskType
{
	/// <summary>
	/// <para>Funding or other financial support for terrorist individuals, groups, or acts.</para>
	/// </summary>
	[EnumMember(Value = "terrorist_financing")]
	TerroristFinancing,

	/// <summary>
	/// <para>Money laundering and the crimes that generate the money being laundered, such as bribery and corruption, tax crimes, drug, arms, or human trafficking, organized crime, cybercrime, extortion, forgery, insider trading and market manipulation, robbery and theft, kidnapping, and violent crime.</para>
	/// </summary>
	[EnumMember(Value = "money_laundering")]
	MoneyLaundering,

	/// <summary>
	/// <para>Breaches of AML/CFT, financial, or other regulations, financial difficulty, and criminal conduct that doesn't generate illicit funds, any of which may affect the matched person's or business's reputation.</para>
	/// </summary>
	[EnumMember(Value = "regulatory_reputational")]
	RegulatoryReputational,

	/// <summary>
	/// <para>Deception for unlawful gain, such as scams, identity fraud, and other fraudulent activity.</para>
	/// </summary>
	[EnumMember(Value = "fraud")]
	Fraud,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
