namespace Going.Plaid.Entity;

/// <summary>
/// <para>The version of Income Insights to generate. <c>II2</c> is the only value you can set. If your integration has a default Income Insights version configured (integrations that started on Income Insights V1 keep V1 by default), omit this field to keep receiving that version, and set <c>II2</c> only when you are ready to migrate. If no default version is configured for your integration, this field is required and must be <c>II2</c>. The version is fixed when Income Insights is generated: if Income Insights is generated from <c>/link/token/create</c> or <c>/cra/check_report/create</c>, <c>/cra/check_report/income_insights/get</c> returns it at the version used in that call.</para>
/// </summary>
public enum IncomeInsightsVersion
{
	/// <summary>
	/// 
	/// </summary>
	[EnumMember(Value = "II2")]
	Ii2,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
