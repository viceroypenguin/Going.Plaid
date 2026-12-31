namespace Going.Plaid.Investments;

/// <summary>
/// <para>InvestmentsAuthGetResponse defines the response schema for <c>/investments/auth/get</c></para>
/// </summary>
public record InvestmentsAuthGetResponse : ResponseBase
{
	/// <summary>
	/// <para>The accounts for which data is being retrieved</para>
	/// </summary>
	[JsonPropertyName("accounts")]
	public IReadOnlyList<Entity.InvestmentAccount> Accounts { get; init; } = default!;

	/// <summary>
	/// <para>The holdings belonging to investment accounts associated with the Item. Details of the securities in the holdings are provided in the <c>securities</c> field.</para>
	/// <para>An account can contain multiple holdings with the same <c>security_id</c>, such as when the institution reports a security as separate positions by contribution source or vesting schedule. Holdings have no unique identifier, and no combination of holding fields is guaranteed to be unique. Treat each response as a complete snapshot of the account's holdings that replaces any holdings you stored previously. To combine holdings into one entry per security, add up the <c>quantity</c>, <c>institution_value</c>, and <c>cost_basis</c> of the holdings that share an <c>account_id</c> and <c>security_id</c>.</para>
	/// </summary>
	[JsonPropertyName("holdings")]
	public IReadOnlyList<Entity.Holding> Holdings { get; init; } = default!;

	/// <summary>
	/// <para>Objects describing the securities held in the accounts associated with the Item.</para>
	/// </summary>
	[JsonPropertyName("securities")]
	public IReadOnlyList<Entity.Security> Securities { get; init; } = default!;

	/// <summary>
	/// <para>Information about the account owners for the accounts associated with the Item.</para>
	/// </summary>
	[JsonPropertyName("owners")]
	public IReadOnlyList<Entity.InvestmentsAuthOwner> Owners { get; init; } = default!;

	/// <summary>
	/// <para>Identifying information for transferring holdings to an investment account.</para>
	/// </summary>
	[JsonPropertyName("numbers")]
	public Entity.InvestmentsAuthGetNumbers Numbers { get; init; } = default!;

	/// <summary>
	/// <para>Object with metadata pertaining to the source of data for the account numbers, owners, and holdings that are returned.</para>
	/// </summary>
	[JsonPropertyName("data_sources")]
	public Entity.InvestmentsAuthDataSources DataSources { get; init; } = default!;

	/// <summary>
	/// <para>Additional information for accounts of 401k subtype.</para>
	/// </summary>
	[JsonPropertyName("account_details_401k")]
	public IReadOnlyList<Entity.InvestmentsAuthAccountDetails401k>? AccountDetails401k { get; init; } = default!;

	/// <summary>
	/// <para>Metadata about the Item.</para>
	/// </summary>
	[JsonPropertyName("item")]
	public Entity.Item Item { get; init; } = default!;

}
