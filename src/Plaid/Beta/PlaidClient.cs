namespace Going.Plaid;

public sealed partial class PlaidClient
{
	/// <summary>
	/// <para><c>/beta/webhook_events/list</c> returns the webhooks Plaid sent to your account in the last 7 days, including webhooks that weren't delivered. Use it to recover webhooks your endpoint missed. Events are returned oldest first.</para>
	/// <para><c>TRANSACTIONS</c> webhooks are not included. To recover Transactions updates, use <a href="https://plaid.com/docs/api/products/transactions/#transactionssync"><c>/transactions/sync</c></a>.</para>
	/// <para>To page through events, omit <c>cursor</c> on your first request, then pass the previous response's <c>next_cursor</c> on each later request. Store <c>next_cursor</c> even when <c>has_more</c> is <c>false</c>, so your next poll returns only newer events.</para>
	/// <para>Filters are optional. An event matches a filter if it matches any of the filter's values, and must match every filter you provide. A request can include up to 100 <c>item_ids</c>, and up to 10 values each in <c>webhook_types</c> and <c>webhook_codes</c>.</para>
	/// <para>Events older than 7 days are not retained. If your cursor or <c>start_time</c> is older than that, the request fails with <c>WEBHOOK_EVENTS_CURSOR_EXPIRED</c> or <c>WEBHOOK_EVENTS_START_TIME_OUT_OF_RANGE</c>.</para>
	/// <para>If a request takes too long, it fails with <c>REQUEST_TIMEOUT</c> (HTTP 504). Retry the request. If it keeps timing out, add <c>item_ids</c>, or remove <c>webhook_types</c>, <c>webhook_codes</c>, and <c>delivery_statuses</c> and filter the returned events yourself. You can keep using the same <c>cursor</c> when you change filters.</para>
	/// <para>This endpoint is in beta and may change in backwards-incompatible ways. Send feedback to building@plaid.com.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/webhooks/webhook-events/#betawebhook_eventslist" /></remarks>
	public Task<Beta.BetaWebhookEventsListResponse> BetaWebhookEventsListAsync(Beta.BetaWebhookEventsListRequest request) =>
		PostAsync("/beta/webhook_events/list", request)
			.ParseResponseAsync<Beta.BetaWebhookEventsListResponse>();

	/// <summary>
	/// <para><c>/beta/credit/v1/bank_employment/get</c> returns the employment report(s) derived from bank transaction data for a specified user.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/income/#creditbank_employmentget" /></remarks>
	public Task<Beta.CreditBankEmploymentGetResponse> BetaCreditV1BankEmploymentGetAsync(Beta.CreditBankEmploymentGetRequest request) =>
		PostAsync("/beta/credit/v1/bank_employment/get", request)
			.ParseResponseAsync<Beta.CreditBankEmploymentGetResponse>();

	/// <summary>
	/// <para>The <c>/beta/transactions/rules/v1/create</c> endpoint creates transaction categorization rules.</para>
	/// <para>Rules will be applied on the Item's transactions returned in <c>/transactions/get</c> response.</para>
	/// <para>The product is currently in beta. To request access, contact transactions-feedback@plaid.com.</para>
	/// </summary>
	public Task<Beta.TransactionsRulesCreateResponse> BetaTransactionsRulesV1CreateAsync(Beta.TransactionsRulesCreateRequest request) =>
		PostAsync("/beta/transactions/rules/v1/create", request)
			.ParseResponseAsync<Beta.TransactionsRulesCreateResponse>();

	/// <summary>
	/// <para>The <c>/beta/transactions/rules/v1/list</c> returns a list of transaction rules created for the end user specified by <c>client_user_id</c>.</para>
	/// </summary>
	public Task<Beta.TransactionsRulesListResponse> BetaTransactionsRulesV1ListAsync(Beta.TransactionsRulesListRequest request) =>
		PostAsync("/beta/transactions/rules/v1/list", request)
			.ParseResponseAsync<Beta.TransactionsRulesListResponse>();

	/// <summary>
	/// <para>The <c>/beta/transactions/rules/v1/remove</c> endpoint is used to remove a transaction rule.</para>
	/// </summary>
	public Task<Beta.TransactionsRulesRemoveResponse> BetaTransactionsRulesV1RemoveAsync(Beta.TransactionsRulesRemoveRequest request) =>
		PostAsync("/beta/transactions/rules/v1/remove", request)
			.ParseResponseAsync<Beta.TransactionsRulesRemoveResponse>();

	/// <summary>
	/// <para>The <c>/beta/transactions/user_insights/v1/get</c> gets user insights for clients who have enriched data with <c>/transactions/enrich</c>.</para>
	/// <para>The product is currently in beta.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/enrich/#userinsightsget" /></remarks>
	public Task<Beta.TransactionsUserInsightsGetResponse> BetaTransactionsUserInsightsV1GetAsync(Beta.TransactionsUserInsightsGetRequest request) =>
		PostAsync("/beta/transactions/user_insights/v1/get", request)
			.ParseResponseAsync<Beta.TransactionsUserInsightsGetResponse>();

	/// <summary>
	/// <para>The <c>/beta/ewa_report/v1/get</c> endpoint provides an Earned Wage Access (EWA) score that quantifies the delinquency risk associated with a given item. The score is derived from a combination of cashflow patterns and network-based behavioral features.</para>
	/// <para>The response returns a list of EWA scores, where each score corresponds to a potential advance amount range. These scores estimate the likelihood of repayment for advances within that range.</para>
	/// <para>Score range: 1-99</para>
	/// <para>Interpretation: Higher scores indicate a greater likelihood of repayment.</para>
	/// <para>This endpoint enables clients to assess repayment risk and make data-driven decisions when determining eligibility or limits for earned wage advances.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/beta/#betaewareportv1get" /></remarks>
	public Task<Beta.BetaEwaReportV1GetResponse> BetaEwaReportV1GetAsync(Beta.BetaEwaReportV1GetRequest request) =>
		PostAsync("/beta/ewa_report/v1/get", request)
			.ParseResponseAsync<Beta.BetaEwaReportV1GetResponse>();

	/// <summary>
	/// <para>The <c>/beta/cash_advance/income_insights/v1/get</c> endpoint returns a user's top income streams across the user's 10 most recently added active Items, ranked by historical net monthly income and capped at three, along with the next payment date and amount of the highest-ranked stream. Only income streams in USD are included.</para>
	/// <para>Only USD income streams are returned. If some, but not all, of the user's Items could not be evaluated, the response is based on the remaining Items.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/protect/#betacash_advanceincome_insightsv1get" /></remarks>
	public Task<Beta.BetaCashAdvanceIncomeInsightsV1GetResponse> BetaCashAdvanceIncomeInsightsV1GetAsync(Beta.BetaCashAdvanceIncomeInsightsV1GetRequest request) =>
		PostAsync("/beta/cash_advance/income_insights/v1/get", request)
			.ParseResponseAsync<Beta.BetaCashAdvanceIncomeInsightsV1GetResponse>();

	/// <summary>
	/// <para>Retrieve the latest public details for a specific institution issue.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/beta/#betaissuesv1get" /></remarks>
	public Task<Beta.BetaIssuesV1GetResponse> BetaIssuesV1GetAsync(Beta.BetaIssuesV1GetRequest request) =>
		PostAsync("/beta/issues/v1/get", request)
			.ParseResponseAsync<Beta.BetaIssuesV1GetResponse>();

	/// <summary>
	/// <para>Retrieve high-severity issues for an institution.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/beta/#betaissuesv1list" /></remarks>
	public Task<Beta.BetaIssuesV1ListResponse> BetaIssuesV1ListAsync(Beta.BetaIssuesV1ListRequest request) =>
		PostAsync("/beta/issues/v1/list", request)
			.ParseResponseAsync<Beta.BetaIssuesV1ListResponse>();

	/// <summary>
	/// <para>Retrieve a customer-visible institution incident by its public identifier. Returns <c>INVALID_REQUEST</c> with error code <c>NOT_FOUND</c> if the incident does not exist or is not customer-visible.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/beta/#betaincidentsv1get" /></remarks>
	public Task<Beta.BetaIncidentsV1GetResponse> BetaIncidentsV1GetAsync(Beta.BetaIncidentsV1GetRequest request) =>
		PostAsync("/beta/incidents/v1/get", request)
			.ParseResponseAsync<Beta.BetaIncidentsV1GetResponse>();

	/// <summary>
	/// <para>Match a Plaid identifier to institution issues, incidents, announcements, and planned maintenance that affect it.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/beta/#betaissuesv1match" /></remarks>
	public Task<Beta.BetaIssuesV1MatchResponse> BetaIssuesV1MatchAsync(Beta.BetaIssuesV1MatchRequest request) =>
		PostAsync("/beta/issues/v1/match", request)
			.ParseResponseAsync<Beta.BetaIssuesV1MatchResponse>();

	/// <summary>
	/// <para>Subscribe a webhook URL to resolution notifications for an institution issue. A client has a single subscription per issue, so subscribing again for the same issue overwrites the previously registered webhook URL.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/beta/#betaissuesv1subscribe" /></remarks>
	public Task<Beta.BetaIssuesV1SubscribeResponse> BetaIssuesV1SubscribeAsync(Beta.BetaIssuesV1SubscribeRequest request) =>
		PostAsync("/beta/issues/v1/subscribe", request)
			.ParseResponseAsync<Beta.BetaIssuesV1SubscribeResponse>();

	/// <summary>
	/// <para>Remove the client's subscription to resolution notifications for an institution issue. This removes the client's single subscription for that issue, identified by the issue alone.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/beta/#betaissuesv1unsubscribe" /></remarks>
	public Task<Beta.BetaIssuesV1UnsubscribeResponse> BetaIssuesV1UnsubscribeAsync(Beta.BetaIssuesV1UnsubscribeRequest request) =>
		PostAsync("/beta/issues/v1/unsubscribe", request)
			.ParseResponseAsync<Beta.BetaIssuesV1UnsubscribeResponse>();

	/// <summary>
	/// <para>The <c>/beta/partner/customer/v1/create</c> endpoint creates a new end customer record. You can provide as much information as you have available. If any required information is missing for the products you intend to use, it will be listed in the <c>requirements_due</c> field of the response.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/partner/#partnercustomercreate" /></remarks>
	public Task<Beta.BetaPartnerCustomerV1CreateResponse> BetaPartnerCustomerV1CreateAsync(Beta.BetaPartnerCustomerV1CreateRequest request) =>
		PostAsync("/beta/partner/customer/v1/create", request)
			.ParseResponseAsync<Beta.BetaPartnerCustomerV1CreateResponse>();

	/// <summary>
	/// <para>The <c>/beta/partner/customer/v1/get</c> endpoint is used by reseller partners to retrieve data about a single end customer.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/partner/#partnercustomerget" /></remarks>
	public Task<Beta.BetaPartnerCustomerV1GetResponse> BetaPartnerCustomerV1GetAsync(Beta.BetaPartnerCustomerV1GetRequest request) =>
		PostAsync("/beta/partner/customer/v1/get", request)
			.ParseResponseAsync<Beta.BetaPartnerCustomerV1GetResponse>();

	/// <summary>
	/// <para>The <c>/beta/partner/customer/v1/update</c> endpoint updates an existing end customer record.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/partner/#partnercustomercreate" /></remarks>
	public Task<Beta.BetaPartnerCustomerV1UpdateResponse> BetaPartnerCustomerV1UpdateAsync(Beta.BetaPartnerCustomerV1UpdateRequest request) =>
		PostAsync("/beta/partner/customer/v1/update", request)
			.ParseResponseAsync<Beta.BetaPartnerCustomerV1UpdateResponse>();

	/// <summary>
	/// <para>The <c>/beta/partner/customer/v1/enable</c> endpoint is used by reseller partners to enable an end customer in the full Production environment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/partner/#partnercustomerenable" /></remarks>
	public Task<Beta.BetaPartnerCustomerV1EnableResponse> BetaPartnerCustomerV1EnableAsync(Beta.BetaPartnerCustomerV1EnableRequest request) =>
		PostAsync("/beta/partner/customer/v1/enable", request)
			.ParseResponseAsync<Beta.BetaPartnerCustomerV1EnableResponse>();

}
