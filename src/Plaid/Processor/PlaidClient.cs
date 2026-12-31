namespace Going.Plaid;

public sealed partial class PlaidClient
{
	/// <summary>
	/// <para>The <c>/processor/auth/get</c> endpoint returns the bank account and bank identification number (such as the routing number, for US accounts), for an Auth-eligible account (by default, a checking, savings, or cash management account; see <a href="https://plaid.com/docs/auth/#enabling-additional-account-types-for-auth">Enabling additional account types for Auth</a>) that''s associated with a given <c>processor_token</c>. The endpoint also returns high-level account data and balances when available.</para>
	/// <para>Versioning note: API versions 2019-05-29 and earlier use a different schema for the <c>numbers</c> object returned by this endpoint. For details, see <a href="https://plaid.com/docs/api/versioning/#version-2020-09-14">Plaid API versioning</a>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorauthget" /></remarks>
	public Task<Processor.ProcessorAuthGetResponse> ProcessorAuthGetAsync(Processor.ProcessorAuthGetRequest request) =>
		PostAsync("/processor/auth/get", request)
			.ParseResponseAsync<Processor.ProcessorAuthGetResponse>();

	/// <summary>
	/// <para>This endpoint returns the account associated with a given processor token.</para>
	/// <para>This endpoint retrieves cached information, rather than extracting fresh information from the institution. As a result, the account balance returned may not be up-to-date; for real-time balance information, use <c>/processor/balance/get</c> instead. Note that some information is nullable.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processoraccountget" /></remarks>
	public Task<Processor.ProcessorAccountGetResponse> ProcessorAccountGetAsync(Processor.ProcessorAccountGetRequest request) =>
		PostAsync("/processor/account/get", request)
			.ParseResponseAsync<Processor.ProcessorAccountGetResponse>();

	/// <summary>
	/// <para>This endpoint returns the stock position data of the account associated with a given processor token.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorinvestmentsholdingsget" /></remarks>
	public Task<Processor.ProcessorInvestmentsHoldingsGetResponse> ProcessorInvestmentsHoldingsGetAsync(Processor.ProcessorInvestmentsHoldingsGetRequest request) =>
		PostAsync("/processor/investments/holdings/get", request)
			.ParseResponseAsync<Processor.ProcessorInvestmentsHoldingsGetResponse>();

	/// <summary>
	/// <para>The <c>/processor/investments/auth/get</c> endpoint allows you to retrieve information about the account</para>
	/// <para>authorized by a processor token, including account numbers, account owners, holdings, and data provenance information.</para>
	/// <para>To receive Investments Auth webhooks for a processor token, set its webhook URL via the <a href="https://plaid.com/docs/api/processor-partners/#processortokenwebhookupdate"><c>/processor/token/webhook/update</c></a> endpoint.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorinvestmentsauthget" /></remarks>
	public Task<Processor.ProcessorInvestmentsAuthGetResponse> ProcessorInvestmentsAuthGetAsync(Processor.ProcessorInvestmentsAuthGetRequest request) =>
		PostAsync("/processor/investments/auth/get", request)
			.ParseResponseAsync<Processor.ProcessorInvestmentsAuthGetResponse>();

	/// <summary>
	/// <para>The <c>/processor/investments/transactions/get</c> endpoint allows developers to retrieve up to 24 months of user-authorized transaction data for the investment account associated with the processor token.</para>
	/// <para>Transactions are returned in reverse-chronological order, and the sequence of transaction ordering is stable and will not shift.</para>
	/// <para>Due to the potentially large number of investment transactions associated with the account, results are paginated. Manipulate the count and offset parameters in conjunction with the <c>total_investment_transactions</c> response body field to fetch all available investment transactions.</para>
	/// <para>Note that Investments does not have a webhook to indicate when initial transaction data has loaded (unless you use the <c>async_update</c> option). Instead, if transactions data is not ready when <c>/processor/investments/transactions/get</c> is first called, Plaid will wait for the data. For this reason, calling <c>/processor/investments/transactions/get</c> immediately after Link may take up to one to two minutes to return.</para>
	/// <para>Data returned by the asynchronous investments extraction flow (when <c>async_update</c> is set to true) may not be immediately available to <c>/processor/investments/transactions/get</c>. To be alerted when the data is ready to be fetched, listen for the <c>HISTORICAL_UPDATE</c> webhook. If no investments history is ready when <c>/processor/investments/transactions/get</c> is called, it will return a <c>PRODUCT_NOT_READY</c> error.</para>
	/// <para>To receive Investments Transactions webhooks for a processor token, set its webhook URL via the <a href="https://plaid.com/docs/api/processor-partners/#processortokenwebhookupdate"><c>/processor/token/webhook/update</c></a> endpoint.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorinvestmentstransactionsget" /></remarks>
	public Task<Processor.ProcessorInvestmentsTransactionsGetResponse> ProcessorInvestmentsTransactionsGetAsync(Processor.ProcessorInvestmentsTransactionsGetRequest request) =>
		PostAsync("/processor/investments/transactions/get", request)
			.ParseResponseAsync<Processor.ProcessorInvestmentsTransactionsGetResponse>();

	/// <summary>
	/// <para>The <c>/processor/transactions/get</c> endpoint allows developers to receive user-authorized transaction data for credit, depository, and loan-type accounts (coverage may be limited). Transaction data is standardized across financial institutions, and in many cases transactions are linked to a clean name, entity type, location, and category. Similarly, account data is standardized and returned with a clean name, number, balance, and other meta information where available.</para>
	/// <para>Transactions are returned in reverse-chronological order, and the sequence of transaction ordering is stable and will not shift.  Transactions are not immutable and can also be removed altogether by the institution; a removed transaction will no longer appear in <c>/processor/transactions/get</c>.  For more details, see <a href="https://plaid.com/docs/transactions/transactions-data/#pending-and-posted-transactions">Pending and posted transactions</a>.</para>
	/// <para>Due to the potentially large number of transactions associated with a processor token, results are paginated. Manipulate the <c>count</c> and <c>offset</c> parameters in conjunction with the <c>total_transactions</c> response body field to fetch all available transactions.</para>
	/// <para>Data returned by <c>/processor/transactions/get</c> will be the data available for the processor token as of the most recent successful check for new transactions. Plaid typically checks for new data multiple times a day, but these checks may occur less frequently, such as once a day, depending on the institution. To force Plaid to check for new transactions, you can use the <c>/processor/transactions/refresh</c> endpoint.</para>
	/// <para>Note that data may not be immediately available to <c>/processor/transactions/get</c>. Plaid will begin to prepare transactions data upon Item link, if Link was initialized with <c>transactions</c>, or upon the first call to <c>/processor/transactions/get</c>, if it wasn't. If no transaction history is ready when <c>/processor/transactions/get</c> is called, it will return a <c>PRODUCT_NOT_READY</c> error.</para>
	/// <para>To receive Transactions webhooks for a processor token, set its webhook URL via the <a href="https://plaid.com/docs/api/processor-partners/#processortokenwebhookupdate"><c>/processor/token/webhook/update</c></a> endpoint.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processortransactionsget" /></remarks>
	public Task<Processor.ProcessorTransactionsGetResponse> ProcessorTransactionsGetAsync(Processor.ProcessorTransactionsGetRequest request) =>
		PostAsync("/processor/transactions/get", request)
			.ParseResponseAsync<Processor.ProcessorTransactionsGetResponse>();

	/// <summary>
	/// <para>The <c>/processor/transactions/sync</c> endpoint retrieves transactions associated with an Item and can fetch updates using a cursor to track which updates have already been seen.</para>
	/// <para>For important instructions on integrating with <c>/processor/transactions/sync</c>, see the <a href="https://plaid.com/docs/transactions/#integration-overview">Transactions integration overview</a>. If you are migrating from an existing integration using <c>/processor/transactions/get</c>, see the <a href="https://plaid.com/docs/transactions/sync-migration/">Transactions Sync migration guide</a>.</para>
	/// <para>This endpoint supports <c>credit</c>, <c>depository</c>, and <c>loan</c>-type accounts. For <c>investments</c> accounts, use <c>/processor/investments/transactions/get</c> instead.</para>
	/// <para>When retrieving paginated updates, track both the <c>next_cursor</c> from the latest response and the original cursor from the first call in which <c>has_more</c> was <c>true</c>; if a call to <c>/processor/transactions/sync</c> fails when retrieving a paginated update (e.g. due to the <a href="https://plaid.com/docs/errors/transactions/#transactions_sync_mutation_during_pagination"><c>TRANSACTIONS_SYNC_MUTATION_DURING_PAGINATION</c></a> error), the entire pagination request loop must be restarted beginning with the cursor for the first page of the update, rather than retrying only the single request that failed.</para>
	/// <para>If transactions data is not yet available for the Item, which can happen if the Item was not initialized with transactions during the <c>/link/token/create</c> call or if <c>/processor/transactions/sync</c> was called within a few seconds of Item creation, <c>/processor/transactions/sync</c> will return empty transactions arrays.</para>
	/// <para>Plaid typically checks for new transactions data between one and four times per day, depending on the institution. To find out when transactions were last updated for an Item, use the <a href="https://plaid.com/docs/account/activity/#troubleshooting-with-item-debugger">Item Debugger</a> or call <c>/item/get</c>; the <c>item.status.transactions.last_successful_update</c> field will show the timestamp of the most recent successful update. To force Plaid to check for new transactions, use the <c>/processor/transactions/refresh</c> endpoint.</para>
	/// <para>To be alerted when new transactions are available, listen for the <a href="https://plaid.com/docs/api/products/transactions/#sync_updates_available"><c>SYNC_UPDATES_AVAILABLE</c></a> webhook.</para>
	/// <para>To receive Transactions webhooks for a processor token, set its webhook URL via the <a href="https://plaid.com/docs/api/processor-partners/#processortokenwebhookupdate"><c>/processor/token/webhook/update</c></a> endpoint.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processortransactionssync" /></remarks>
	public Task<Processor.ProcessorTransactionsSyncResponse> ProcessorTransactionsSyncAsync(Processor.ProcessorTransactionsSyncRequest request) =>
		PostAsync("/processor/transactions/sync", request)
			.ParseResponseAsync<Processor.ProcessorTransactionsSyncResponse>();

	/// <summary>
	/// <para><c>/processor/transactions/refresh</c> is an optional endpoint for users of the Transactions product. It initiates an on-demand extraction to fetch the newest transactions for a processor token. This on-demand extraction takes place in addition to the periodic extractions that automatically occur one or more times per day for any Transactions-enabled processor token. If changes to transactions are discovered after calling <c>/processor/transactions/refresh</c>, Plaid will fire a webhook: for <c>/processor/transactions/sync</c> users, <a href="https://plaid.com/docs/api/products/transactions/#sync_updates_available"><c>SYNC_UPDATES_AVAILABLE</c></a> will be fired if there are any transactions updated, added, or removed. For users of both <c>/processor/transactions/sync</c> and <c>/processor/transactions/get</c>, <a href="https://plaid.com/docs/api/products/transactions/#transactions_removed"><c>TRANSACTIONS_REMOVED</c></a> will be fired if any removed transactions are detected, and <a href="https://plaid.com/docs/api/products/transactions/#default_update"><c>DEFAULT_UPDATE</c></a> will be fired if any new transactions are detected. New transactions can be fetched by calling <c>/processor/transactions/get</c> or <c>/processor/transactions/sync</c>. Note that <c>/processor/transactions/refresh</c> returns a <c>PRODUCTS_NOT_SUPPORTED</c> error for a Capital One (<c>ins_128026</c>) Item that contains only non-depository accounts, if the Item was created before May 18, 2026 and hasn't been through update mode since.</para>
	/// <para>As this endpoint triggers a synchronous request for fresh data, latency may be higher than for other Plaid endpoints (typically less than 10 seconds, but occasionally up to 30 seconds or more); if you encounter errors, you may find it necessary to adjust your timeout period when making requests.</para>
	/// <para><c>/processor/transactions/refresh</c> is offered as an add-on to Transactions and has a separate <a href="https://plaid.com/docs/account/billing/#per-request-flat-fee">fee model</a>. To request access to this endpoint, submit a <a href="https://dashboard.plaid.com/team/products">product access request</a> or contact your Plaid account manager.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processortransactionsrefresh" /></remarks>
	public Task<Processor.ProcessorTransactionsRefreshResponse> ProcessorTransactionsRefreshAsync(Processor.ProcessorTransactionsRefreshRequest request) =>
		PostAsync("/processor/transactions/refresh", request)
			.ParseResponseAsync<Processor.ProcessorTransactionsRefreshResponse>();

	/// <summary>
	/// <para>The <c>/processor/transactions/recurring/get</c> endpoint allows developers to receive a summary of the recurring outflow and inflow streams (expenses and deposits) from a user's checking, savings or credit card accounts. Additionally, Plaid provides key insights about each recurring stream including the category, merchant, last amount, and more. Developers can use these insights to build tools and experiences that help their users better manage cash flow, monitor subscriptions, reduce spend, and stay on track with bill payments.</para>
	/// <para>This endpoint is offered as an add-on to Transactions. To request access to this endpoint, submit a <a href="https://dashboard.plaid.com/team/products">product access request</a> or contact your Plaid account manager.</para>
	/// <para>This endpoint can only be called on a processor token that has already been initialized with Transactions (either during Link, by specifying it in <c>/link/token/create</c>; or after Link, by calling <c>/processor/transactions/get</c> or <c>/processor/transactions/sync</c>). Once all historical transactions have been fetched, call <c>/processor/transactions/recurring/get</c> to receive the Recurring Transactions streams and subscribe to the <a href="https://plaid.com/docs/api/products/transactions/#recurring_transactions_update"><c>RECURRING_TRANSACTIONS_UPDATE</c></a> webhook. To know when historical transactions have been fetched, if you are using <c>/processor/transactions/sync</c> listen for the <a href="https://plaid.com/docs/api/products/transactions/#SyncUpdatesAvailableWebhook-historical-update-complete"><c>SYNC_UPDATES_AVAILABLE</c></a> webhook and check that the <c>historical_update_complete</c> field in the payload is <c>true</c>. If using <c>/processor/transactions/get</c>, listen for the <a href="https://plaid.com/docs/api/products/transactions/#historical_update"><c>HISTORICAL_UPDATE</c></a> webhook.</para>
	/// <para>After the initial call, you can call the <c>/processor/transactions/recurring/get</c> endpoint at any point in the future to retrieve the latest summary of recurring streams. Listen to the <a href="https://plaid.com/docs/api/products/transactions/#recurring_transactions_update"><c>RECURRING_TRANSACTIONS_UPDATE</c></a> webhook to be notified when new updates are available.</para>
	/// <para>To receive Transactions webhooks for a processor token, set its webhook URL via the <a href="https://plaid.com/docs/api/processor-partners/#processortokenwebhookupdate"><c>/processor/token/webhook/update</c></a> endpoint.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processortransactionsrecurringget" /></remarks>
	public Task<Processor.ProcessorTransactionsRecurringGetResponse> ProcessorTransactionsRecurringGetAsync(Processor.ProcessorTransactionsRecurringGetRequest request) =>
		PostAsync("/processor/transactions/recurring/get", request)
			.ParseResponseAsync<Processor.ProcessorTransactionsRecurringGetResponse>();

	/// <summary>
	/// <para>Use <c>/processor/signal/evaluate</c> to evaluate a planned ACH transaction to get a return risk assessment and additional risk signals.</para>
	/// <para><c>/processor/signal/evaluate</c> uses Rulesets that are configured on the end customer's Dashboard and can be used with either the Signal Transaction Scores product or the Balance product. Which product is used will be determined by the <c>ruleset_key</c> that you provide. Note that only customer-configured rulesets work with this endpoint; as a processor partner, you cannot create or configure your own rulesets. For more details, see <a href="https://plaid.com/docs/signal/signal-rules/">Signal Rules</a>.</para>
	/// <para>Note: This request may have higher latency if Signal Transaction Scores is being added to an existing Item for the first time, or when using a Balance-only ruleset. This is because Plaid must communicate directly with the institution to request data.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorsignalevaluate" /></remarks>
	public Task<Processor.ProcessorSignalEvaluateResponse> ProcessorSignalEvaluateAsync(Processor.ProcessorSignalEvaluateRequest request) =>
		PostAsync("/processor/signal/evaluate", request)
			.ParseResponseAsync<Processor.ProcessorSignalEvaluateResponse>();

	/// <summary>
	/// <para>After you call <c>/processor/signal/evaluate</c>, Plaid will normally infer the outcome from your Signal Rules. However, if you are not using Signal Rules, if the Signal Rules outcome was <c>REVIEW</c>, or if you take a different action than the one determined by the Signal Rules, you will need to call <c>/processor/signal/decision/report</c>. This helps improve Signal Transaction Score accuracy for your account and is necessary for proper functioning of the rule performance and rule tuning capabilities in the Dashboard. If your effective decision changes after calling <c>/processor/signal/decision/report</c> (for example, you indicated that you accepted a transaction, but later on, your payment processor rejected it, so it was never initiated), call <c>/processor/signal/decision/report</c> again for the transaction to correct Plaid's records.</para>
	/// <para>If you are using Plaid Transfer as your payment processor, you also do not need to call <c>/processor/signal/decision/report</c>, as Plaid can infer outcomes from your Transfer activity.</para>
	/// <para>If using a Balance-only ruleset, this endpoint will not impact scores (Balance does not use scores), but is necessary to view accurate transaction outcomes and tune rule logic in the Dashboard.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorsignaldecisionreport" /></remarks>
	public Task<Processor.ProcessorSignalDecisionReportResponse> ProcessorSignalDecisionReportAsync(Processor.ProcessorSignalDecisionReportRequest request) =>
		PostAsync("/processor/signal/decision/report", request)
			.ParseResponseAsync<Processor.ProcessorSignalDecisionReportResponse>();

	/// <summary>
	/// <para>Call the <c>/processor/signal/return/report</c> endpoint to report a returned transaction that was previously sent to the <c>/processor/signal/evaluate</c> endpoint. Your feedback will be used by the model to incorporate the latest risk trend in your portfolio.</para>
	/// <para>If you are using the <a href="https://plaid.com/docs/transfer">Plaid Transfer product</a> to create transfers, it is not necessary to use this endpoint, as Plaid already knows whether the transfer was returned.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorsignalreturnreport" /></remarks>
	public Task<Processor.ProcessorSignalReturnReportResponse> ProcessorSignalReturnReportAsync(Processor.ProcessorSignalReturnReportRequest request) =>
		PostAsync("/processor/signal/return/report", request)
			.ParseResponseAsync<Processor.ProcessorSignalReturnReportResponse>();

	/// <summary>
	/// <para>When a processor token is not initialized with <c>signal</c>, call <c>/processor/signal/prepare</c> to opt-in that processor token to the data collection process, which will improve the accuracy of the Signal Transaction Score.</para>
	/// <para>If this endpoint is called with a processor token that is already initialized with <c>signal</c>, it will return a 200 response and will not modify the processor token.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorsignalprepare" /></remarks>
	public Task<Processor.ProcessorSignalPrepareResponse> ProcessorSignalPrepareAsync(Processor.ProcessorSignalPrepareRequest request) =>
		PostAsync("/processor/signal/prepare", request)
			.ParseResponseAsync<Processor.ProcessorSignalPrepareResponse>();

	/// <summary>
	/// <para>Use the <c>/processor/bank_transfer/create</c> endpoint to initiate a new bank transfer as a processor</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#bank_transfercreate" /></remarks>
	public Task<Processor.ProcessorBankTransferCreateResponse> ProcessorBankTransferCreateAsync(Processor.ProcessorBankTransferCreateRequest request) =>
		PostAsync("/processor/bank_transfer/create", request)
			.ParseResponseAsync<Processor.ProcessorBankTransferCreateResponse>();

	/// <summary>
	/// <para>The <c>/processor/liabilities/get</c> endpoint returns various details about a loan or credit account. Liabilities data is available primarily for US financial institutions, with some limited coverage of Canadian institutions. Supported account types are account type <c>credit</c> with account subtype <c>credit card</c> or <c>paypal</c>; and account type <c>loan</c> with account subtype <c>auto</c>, <c>commercial</c>, <c>commercial line of credit</c>, <c>consumer</c>, <c>home equity</c>, <c>home equity loan</c>, <c>line of credit</c>, <c>loan</c>, <c>mortgage</c>, or <c>student</c>.</para>
	/// <para>The types of information returned by Liabilities can include balances and due dates, loan terms, and account details such as original loan amount and guarantor. Data is refreshed approximately once per day; the latest data can be retrieved by calling <c>/processor/liabilities/get</c>.</para>
	/// <para>Note: This request may take some time to complete if <c>liabilities</c> was not specified as an initial product when creating the processor token. This is because Plaid must communicate directly with the institution to retrieve the additional data.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorliabilitiesget" /></remarks>
	public Task<Processor.ProcessorLiabilitiesGetResponse> ProcessorLiabilitiesGetAsync(Processor.ProcessorLiabilitiesGetRequest request) =>
		PostAsync("/processor/liabilities/get", request)
			.ParseResponseAsync<Processor.ProcessorLiabilitiesGetResponse>();

	/// <summary>
	/// <para>The <c>/processor/identity/get</c> endpoint allows you to retrieve various account holder information on file with the financial institution, including names, emails, phone numbers, and addresses.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processoridentityget" /></remarks>
	public Task<Processor.ProcessorIdentityGetResponse> ProcessorIdentityGetAsync(Processor.ProcessorIdentityGetRequest request) =>
		PostAsync("/processor/identity/get", request)
			.ParseResponseAsync<Processor.ProcessorIdentityGetResponse>();

	/// <summary>
	/// <para>The <c>/processor/identity/match</c> endpoint generates a match score, which indicates how well the provided identity data matches the identity information on file with the account holder's financial institution.</para>
	/// <para>Fields within the <c>balances</c> object will always be null when retrieved by <c>/processor/identity/match</c>. Instead, use the <c>/processor/balance/get</c> endpoint to retrieve balance data.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processoridentitymatch" /></remarks>
	public Task<Processor.ProcessorIdentityMatchResponse> ProcessorIdentityMatchAsync(Processor.ProcessorIdentityMatchRequest request) =>
		PostAsync("/processor/identity/match", request)
			.ParseResponseAsync<Processor.ProcessorIdentityMatchResponse>();

	/// <summary>
	/// <para>The <c>/processor/balance/get</c> endpoint returns the real-time balance for the account associated with the processor token. While other endpoints may return a balance object, only <c>/processor/balance/get</c> forces the available and current balance fields to be refreshed rather than cached.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processorbalanceget" /></remarks>
	public Task<Processor.ProcessorBalanceGetResponse> ProcessorBalanceGetAsync(Processor.ProcessorBalanceGetRequest request) =>
		PostAsync("/processor/balance/get", request)
			.ParseResponseAsync<Processor.ProcessorBalanceGetResponse>();

	/// <summary>
	/// <para>Used to create a token suitable for sending to one of Plaid's partners to enable integrations. If using multiple processors, multiple different processor tokens can be created for a single access token. Once created, a processor token for a given Item can be modified by calling <c>/processor/token/permissions/set</c>. To revoke the processor's access, the entire Item must be deleted by calling <c>/item/remove</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processors/#processortokencreate" /></remarks>
	public Task<Processor.ProcessorTokenCreateResponse> ProcessorTokenCreateAsync(Processor.ProcessorTokenCreateRequest request) =>
		PostAsync("/processor/token/create", request)
			.ParseResponseAsync<Processor.ProcessorTokenCreateResponse>();

	/// <summary>
	/// <para>Used to control a processor's access to products on the given processor token. By default, a processor will have access to all available products on the corresponding item. To restrict access to a particular set of products, call this endpoint with the desired products. To restore access to all available products, call this endpoint with an empty list. This endpoint can be called multiple times as your needs and your processor's needs change.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processors/#processortokenpermissionsset" /></remarks>
	public Task<Processor.ProcessorTokenPermissionsSetResponse> ProcessorTokenPermissionsSetAsync(Processor.ProcessorTokenPermissionsSetRequest request) =>
		PostAsync("/processor/token/permissions/set", request)
			.ParseResponseAsync<Processor.ProcessorTokenPermissionsSetResponse>();

	/// <summary>
	/// <para>Used to get a processor token's product permissions. The <c>products</c> field will be an empty list if the processor can access all available products.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processors/#processortokenpermissionsget" /></remarks>
	public Task<Processor.ProcessorTokenPermissionsGetResponse> ProcessorTokenPermissionsGetAsync(Processor.ProcessorTokenPermissionsGetRequest request) =>
		PostAsync("/processor/token/permissions/get", request)
			.ParseResponseAsync<Processor.ProcessorTokenPermissionsGetResponse>();

	/// <summary>
	/// <para>This endpoint allows you, the processor, to update the webhook URL associated with a processor token. This request triggers a <c>WEBHOOK_UPDATE_ACKNOWLEDGED</c> webhook to the newly specified webhook URL.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processor-partners/#processortokenwebhookupdate" /></remarks>
	public Task<Processor.ProcessorTokenWebhookUpdateResponse> ProcessorTokenWebhookUpdateAsync(Processor.ProcessorTokenWebhookUpdateRequest request) =>
		PostAsync("/processor/token/webhook/update", request)
			.ParseResponseAsync<Processor.ProcessorTokenWebhookUpdateResponse>();

	/// <summary>
	/// <para>This endpoint is deprecated. New Stripe integrations should call <c>/processor/token/create</c> with <c>processor</c> set to <c>stripe</c>, and existing integrations must migrate by July 12, 2027. For details, see <a href="https://plaid.com/docs/auth/partnerships/stripe/">Add Stripe to your app</a>.</para>
	/// <para>Used to create a token suitable for sending to Stripe to enable Plaid-Stripe integrations.</para>
	/// <para>Note that the Stripe bank account token is a one-time use token. To store bank account information for later use, you can use a Stripe customer object and create an associated bank account from the token, or you can use a Stripe Custom account and create an associated external bank account from the token. This bank account information should work indefinitely, unless the user's bank account information changes or they revoke Plaid's permissions to access their account. Stripe bank account information cannot be modified once the bank account token has been created. If you ever need to change the bank account details used by Stripe for a specific customer, have the user go through Link again and create a new bank account token from the new <c>access_token</c>.</para>
	/// <para>To revoke a bank account token, the entire underlying access token must be revoked using <c>/item/remove</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/processors/#processorstripebank_account_tokencreate" /></remarks>
	public Task<Processor.ProcessorStripeBankAccountTokenCreateResponse> ProcessorStripeBankAccountTokenCreateAsync(Processor.ProcessorStripeBankAccountTokenCreateRequest request) =>
		PostAsync("/processor/stripe/bank_account_token/create", request)
			.ParseResponseAsync<Processor.ProcessorStripeBankAccountTokenCreateResponse>();

	/// <summary>
	/// <para>Used to create a token suitable for sending to Apex to enable Plaid-Apex integrations.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/none/" /></remarks>
	public Task<Processor.ProcessorTokenCreateResponse> ProcessorApexProcessorTokenCreateAsync(Processor.ProcessorApexProcessorTokenCreateRequest request) =>
		PostAsync("/processor/apex/processor_token/create", request)
			.ParseResponseAsync<Processor.ProcessorTokenCreateResponse>();

}
