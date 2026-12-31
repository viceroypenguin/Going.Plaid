namespace Going.Plaid;

public sealed partial class PlaidClient
{
	/// <summary>
	/// <para>The <c>/investments/holdings/get</c> endpoint allows developers to receive user-authorized stock position data for <c>investment</c>-type accounts.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/investments/#investmentsholdingsget" /></remarks>
	public Task<Investments.InvestmentsHoldingsGetResponse> InvestmentsHoldingsGetAsync(Investments.InvestmentsHoldingsGetRequest request) =>
		PostAsync("/investments/holdings/get", request)
			.ParseResponseAsync<Investments.InvestmentsHoldingsGetResponse>();

	/// <summary>
	/// <para>The <c>/investments/transactions/get</c> endpoint allows developers to retrieve up to 24 months of user-authorized transaction data for investment accounts.</para>
	/// <para>Transactions are returned in reverse-chronological order, and the sequence of transaction ordering is stable and will not shift.</para>
	/// <para>Due to the potentially large number of investment transactions associated with an Item, results are paginated. Manipulate the count and offset parameters in conjunction with the <c>total_investment_transactions</c> response body field to fetch all available investment transactions.</para>
	/// <para>What <c>/investments/transactions/get</c> returns right after Investments is added depends on how it was added:</para>
	/// <para>- If Investments was in <c>required_if_supported_products</c>, or in <c>products</c> with <c>investments.async_update</c> set to <c>true</c>, Plaid fetches the history in the background. Until the <c>INVESTMENTS_TRANSACTIONS: HISTORICAL_UPDATE</c> webhook fires, the endpoint returns only a short recent history (typically up to 30 days). <c>investments.async_update</c> is always <c>true</c> for Plaid teams created on or after November 18, 2026.</para>
	/// <para>- If Investments was in <c>optional_products</c>, Plaid fetches the history only after Link. For Plaid teams created on or after November 18, 2026, the endpoint returns a <c>PRODUCT_NOT_READY</c> error until the <c>HISTORICAL_UPDATE</c> webhook fires. For older teams, Plaid waits for the data.</para>
	/// <para>- If Investments was in <c>products</c> and <c>investments.async_update</c> was <c>false</c> or omitted, Plaid fetched the full history during Link, so it's available right away.</para>
	/// <para>- If Investments was added after Link and <c>options.async_update</c> is false, Plaid waits for the data, so the first call may take one to two minutes to return.</para>
	/// <para>- If Investments was added after Link and <c>options.async_update</c> is true, the endpoint returns a <c>PRODUCT_NOT_READY</c> error until the <c>HISTORICAL_UPDATE</c> webhook fires. <c>options.async_update</c> is always true for Plaid teams created on or after November 18, 2026.</para>
	/// <para>For details, see <a href="https://plaid.com/docs/investments/#investments-transactions-initialization-behavior">Investments transactions initialization behavior</a>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/investments/#investmentstransactionsget" /></remarks>
	public Task<Investments.InvestmentsTransactionsGetResponse> InvestmentsTransactionsGetAsync(Investments.InvestmentsTransactionsGetRequest request) =>
		PostAsync("/investments/transactions/get", request)
			.ParseResponseAsync<Investments.InvestmentsTransactionsGetResponse>();

	/// <summary>
	/// <para><c>/investments/refresh</c> is an optional endpoint for users of the Investments product. It initiates an on-demand extraction to fetch the newest investment holdings and transactions for an Item. This on-demand extraction takes place in addition to the periodic extractions that automatically occur one or more times per day for any Investments-enabled Item. If changes to investments are discovered after calling <c>/investments/refresh</c>, Plaid will fire webhooks: <a href="https://plaid.com/docs/api/products/investments/#holdings-default_update"><c>HOLDINGS: DEFAULT_UPDATE</c></a> if any new holdings are detected, and <a href="https://plaid.com/docs/api/products/investments/#investments_transactions-default_update"><c>INVESTMENTS_TRANSACTIONS: DEFAULT_UPDATE</c></a> if any new investment transactions are detected. This webhook will typically not fire in the Sandbox environment, due to the lack of dynamic investment transactions and holdings data. To test this webhook in Sandbox, call <c>/sandbox/item/fire_webhook</c>. Updated holdings and investment transactions can be fetched by calling <c>/investments/holdings/get</c> and <c>/investments/transactions/get</c>. Note that the <c>/investments/refresh</c> endpoint is not supported by all institutions. If called on an Item from an institution that does not support this functionality, it will return a <c>PRODUCTS_NOT_SUPPORTED</c> error.</para>
	/// <para>As this endpoint triggers a synchronous request for fresh data, latency may be higher than for other Plaid endpoints (typically less than 10 seconds, but occasionally up to 30 seconds or more); if you encounter errors, you may find it necessary to adjust your timeout period when making requests.</para>
	/// <para><c>/investments/refresh</c> is offered as an add-on to Investments and has a separate <a href="https://plaid.com/docs/account/billing/#per-request-flat-fee">fee model</a>. To request access to this endpoint, submit a <a href="https://dashboard.plaid.com/team/products">product access request</a> or contact your Plaid account manager.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/investments/#investmentsrefresh" /></remarks>
	public Task<Investments.InvestmentsRefreshResponse> InvestmentsRefreshAsync(Investments.InvestmentsRefreshRequest request) =>
		PostAsync("/investments/refresh", request)
			.ParseResponseAsync<Investments.InvestmentsRefreshResponse>();

	/// <summary>
	/// <para>The <c>/investments/auth/get</c> endpoint allows developers to receive user-authorized data to facilitate the transfer of holdings</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/investments-move/#investmentsauthget" /></remarks>
	public Task<Investments.InvestmentsAuthGetResponse> InvestmentsAuthGetAsync(Investments.InvestmentsAuthGetRequest request) =>
		PostAsync("/investments/auth/get", request)
			.ParseResponseAsync<Investments.InvestmentsAuthGetResponse>();

}
