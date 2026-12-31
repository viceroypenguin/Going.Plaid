namespace Going.Plaid;

public sealed partial class PlaidClient
{
	/// <summary>
	/// <para>The <c>/auth/get</c> endpoint returns the bank account and bank identification numbers (such as routing numbers, for US accounts) associated with an Item's Auth-eligible accounts (by default, checking, savings, and cash management accounts; see <a href="https://plaid.com/docs/auth/#enabling-additional-account-types-for-auth">Enabling additional account types for Auth</a>), along with high-level account data and balances when available.</para>
	/// <para>Versioning note: In API version 2017-03-08, the schema of the <c>numbers</c> object returned by this endpoint is substantially different. For details, see <a href="https://plaid.com/docs/api/versioning/#version-2018-05-22">Plaid API versioning</a>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/auth/#authget" /></remarks>
	public Task<Auth.AuthGetResponse> AuthGetAsync(Auth.AuthGetRequest request) =>
		PostAsync("/auth/get", request)
			.ParseResponseAsync<Auth.AuthGetResponse>();

	/// <summary>
	/// <para>The <c>/auth/verify</c> endpoint verifies bank account and routing numbers and (optionally) account owner names against Plaid's database via <a href="https://plaid.com/docs/auth/coverage/database-auth/">Database Auth</a>. It can be used to verify account numbers that were not collected via the Plaid Link flow. <c>/auth/verify</c> supports US accounts only.</para>
	/// <para>This endpoint is currently in Early Availability; contact sales or your Plaid account manager to request access.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/auth/#authverify" /></remarks>
	public Task<Auth.AuthVerifyResponse> AuthVerifyAsync(Auth.AuthVerifyRequest request) =>
		PostAsync("/auth/verify", request)
			.ParseResponseAsync<Auth.AuthVerifyResponse>();

}
