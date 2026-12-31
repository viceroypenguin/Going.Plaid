namespace Going.Plaid.Entity;

/// <summary>
/// <para>A filter to apply to <c>depository</c>-type accounts</para>
/// </summary>
public class DepositoryFilter
{
	/// <summary>
	/// <para>An array of account subtypes to display in Link. If not specified, all account subtypes will be shown. For a full list of valid types and subtypes, see the <a href="https://plaid.com/docs/api/accounts#account-type-schema">Account schema</a>.</para>
	/// </summary>
	[JsonPropertyName("account_subtypes")]
	public IReadOnlyList<Entity.DepositoryAccountSubtype> AccountSubtypes { get; set; } = default!;

	/// <summary>
	/// <para>An array of limited purpose types. Restricts which kinds of limited purpose checking accounts may be connected in Link to prevent users from connecting them for unsupported use cases. Only allowed when <c>limited purpose checking</c> is in <c>account_subtypes</c>. If omitted or empty while <c>limited purpose checking</c> is in <c>account_subtypes</c>, only <c>GENERAL_PURPOSE</c> limited purpose checking accounts may be connected. <c>GENERAL_PURPOSE</c> accounts may be connected with any <c>limited_purpose_types</c> value.</para>
	/// </summary>
	[JsonPropertyName("limited_purpose_types")]
	public IReadOnlyList<Entity.LimitedPurposeType>? LimitedPurposeTypes { get; set; } = default!;

}
