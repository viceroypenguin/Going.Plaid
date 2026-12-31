namespace Going.Plaid;

public sealed partial class PlaidClient
{
	/// <summary>
	/// <para>Use the <c>/sandbox/transactions/create</c> endpoint to create new transactions for an existing Item. This endpoint can be used to add up to 10 transactions to any Item at a time.</para>
	/// <para>This endpoint can be used with any Sandbox Item that has Transactions enabled. Added transactions appear in the next <c>/transactions/sync</c> response without a call to <c>/transactions/refresh</c>, and persist across subsequent calls to <c>/transactions/get</c> and <c>/transactions/sync</c>.</para>
	/// <para>Each transaction is added to the account named by its <c>account_id</c>. When <c>account_id</c> is omitted, the transaction is added to the Item's checking account, or, for a custom Sandbox user, to the first depository account listed in its <c>override_accounts</c>, or its first account if it has no depository account.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransactionscreate" /></remarks>
	public Task<Sandbox.SandboxTransactionsCreateResponse> SandboxTransactionsCreateAsync(Sandbox.SandboxTransactionsCreateRequest request) =>
		PostAsync("/sandbox/transactions/create", request)
			.ParseResponseAsync<Sandbox.SandboxTransactionsCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/processor_token/create</c> endpoint to create a valid <c>processor_token</c> for an arbitrary institution ID and test credentials. The created <c>processor_token</c> corresponds to a new Sandbox Item. You can then use this <c>processor_token</c> with the <c>/processor/</c> API endpoints in Sandbox. You can also use <c>/sandbox/processor_token/create</c> with the <a href="https://plaid.com/docs/sandbox/user-custom"><c>user_custom</c> test username</a> to generate a test account with custom data.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxprocessor_tokencreate" /></remarks>
	public Task<Sandbox.SandboxProcessorTokenCreateResponse> SandboxProcessorTokenCreateAsync(Sandbox.SandboxProcessorTokenCreateRequest request) =>
		PostAsync("/sandbox/processor_token/create", request)
			.ParseResponseAsync<Sandbox.SandboxProcessorTokenCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/public_token/create</c> endpoint to create a valid <c>public_token</c>  for an arbitrary institution ID, initial products, and test credentials. The created <c>public_token</c> maps to a new Sandbox Item. You can then call <c>/item/public_token/exchange</c> to exchange the <c>public_token</c> for an <c>access_token</c> and perform all API actions. <c>/sandbox/public_token/create</c> can also be used with the <a href="https://plaid.com/docs/sandbox/user-custom"><c>user_custom</c> test username</a> to generate a test account with custom data, or with Plaid's <a href="https://plaid.com/docs/sandbox/test-credentials/">pre-populated Sandbox test accounts</a>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxpublic_tokencreate" /></remarks>
	public Task<Sandbox.SandboxPublicTokenCreateResponse> SandboxPublicTokenCreateAsync(Sandbox.SandboxPublicTokenCreateRequest request) =>
		PostAsync("/sandbox/public_token/create", request)
			.ParseResponseAsync<Sandbox.SandboxPublicTokenCreateResponse>();

	/// <summary>
	/// <para>The <c>/sandbox/item/fire_webhook</c> endpoint is used to test that code correctly handles webhooks. This endpoint can trigger the following webhooks:</para>
	/// <para><c>DEFAULT_UPDATE</c>: Webhook to be fired for a given Sandbox Item simulating a default update event for the respective product as specified with the <c>webhook_type</c> in the request body. Valid Sandbox <c>DEFAULT_UPDATE</c> webhook types include: <c>AUTH</c>, <c>IDENTITY</c>, <c>TRANSACTIONS</c>, <c>INVESTMENTS_TRANSACTIONS</c>, <c>LIABILITIES</c>, <c>HOLDINGS</c>. If the Item does not support the product, a <c>SANDBOX_PRODUCT_NOT_ENABLED</c> error will result.</para>
	/// <para><c>HISTORICAL_UPDATE</c>: Investments webhook to be fired for a given Sandbox Item simulating the completion of a background pull of its investment transaction history. <c>webhook_type</c> must be <c>INVESTMENTS_TRANSACTIONS</c>, and the webhook reports 0 new and 0 cancelled investment transactions. If the Item does not support Investments, a <c>SANDBOX_PRODUCT_NOT_ENABLED</c> error will result.</para>
	/// <para><c>NEW_ACCOUNTS_AVAILABLE</c>: Fired to indicate that a new account is available on the Item and you can launch update mode to request access to it.</para>
	/// <para><c>SMS_MICRODEPOSITS_VERIFICATION</c>: Fired when a given Same-Day Micro-deposit Item is verified via SMS verification.</para>
	/// <para><c>LOGIN_REPAIRED</c>: Fired when an Item recovers from the <c>ITEM_LOGIN_REQUIRED</c> without the user going through update mode in your app.</para>
	/// <para><c>PENDING_DISCONNECT</c>: Fired when an Item will stop working in the near future (e.g. due to a planned bank migration) and must be sent through update mode to continue working.</para>
	/// <para><c>CONSENT_UPDATED</c>: Fired when the user changes the consent duration at their institution and the Item's <c>consent_expiration_time</c> changes. The payload's <c>consent_expiration_time</c> is the Item's, or one year from the time the webhook is fired if the Item has none.</para>
	/// <para><c>PENDING_EXPIRATION</c>: Fired when an Item's access consent is expiring in 7 days, for Items at institutions in Europe (including the UK). The payload's <c>consent_expiration_time</c> is the Item's, or 7 days from the time the webhook is fired if the Item has none.</para>
	/// <para><c>RECURRING_TRANSACTIONS_UPDATE</c>: Recurring Transactions webhook to be fired for a given Sandbox Item. If your client is not enabled for Recurring Transactions, a <c>SANDBOX_PRODUCT_NOT_ENABLED</c> error will result.</para>
	/// <para><c>SYNC_UPDATES_AVAILABLE</c>: Transactions webhook to be fired for a given Sandbox Item.  If your client is not enabled for Transactions, a <c>SANDBOX_PRODUCT_NOT_ENABLED</c> error will result.</para>
	/// <para><c>PRODUCT_READY</c>: Assets webhook to be fired when a given asset report has been successfully generated. If the Item does not support Assets, a <c>SANDBOX_PRODUCT_NOT_ENABLED</c> error will result.</para>
	/// <para><c>ERROR</c>: Assets webhook to be fired when asset report generation has failed. If the Item does not support Assets, a <c>SANDBOX_PRODUCT_NOT_ENABLED</c> error will result.</para>
	/// <para><c>USER_PERMISSION_REVOKED</c>: Indicates an end user has revoked the permission that they previously granted to access an Item. May not always fire upon revocation, as some institutions' consent portals do not trigger this webhook. Upon receiving this webhook, it is recommended to delete any stored data from Plaid associated with the account or Item.</para>
	/// <para><c>USER_ACCOUNT_REVOKED</c>: Fired when an end user has revoked access to their account on the Data Provider's portal. This webhook is currently sent only for Chase, PNC, and Truist Items, but may be sent in the future for other financial institutions. Upon receiving this webhook, it is recommended to delete any stored data from Plaid associated with the account or Item.</para>
	/// <para>Note that this endpoint is provided for developer ease-of-use and is not required for testing webhooks; webhooks will also fire in Sandbox under the same conditions that they would in Production (except for webhooks of type <c>TRANSFER</c>).</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxitemfire_webhook" /></remarks>
	public Task<Sandbox.SandboxItemFireWebhookResponse> SandboxItemFireWebhookAsync(Sandbox.SandboxItemFireWebhookRequest request) =>
		PostAsync("/sandbox/item/fire_webhook", request)
			.ParseResponseAsync<Sandbox.SandboxItemFireWebhookResponse>();

	/// <summary>
	/// <para><c>/sandbox/user/fire_webhook</c> functions the same as <c>/sandbox/item/fire_webhook</c>, but fires webhooks associated with a user rather than an Item. This endpoint can trigger the following webhooks:</para>
	/// <para><c>USER_CHECK_REPORT_READY</c>: Fired when a Check Report is ready to be retrieved.</para>
	/// <para><c>USER_CHECK_REPORT_FAILED</c>: Fired when a Check Report has failed to generate.</para>
	/// <para><c>CHECK_REPORT_READY</c> / <c>CHECK_REPORT_FAILED</c>: The equivalents of the above for integrations that predate the <a href="https://plaid.com/docs/api/users/user-apis">New User APIs</a>.</para>
	/// <para>Note that this endpoint is provided for developer ease-of-use and is not required for testing webhooks; webhooks will also fire in Sandbox under the same conditions that they would in Production.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxuserfire_webhook" /></remarks>
	public Task<Sandbox.SandboxUserFireWebhookResponse> SandboxUserFireWebhookAsync(Sandbox.SandboxUserFireWebhookRequest request) =>
		PostAsync("/sandbox/user/fire_webhook", request)
			.ParseResponseAsync<Sandbox.SandboxUserFireWebhookResponse>();

	/// <summary>
	/// <para><c>/sandbox/item/reset_login</c> forces an Item into an <c>ITEM_LOGIN_REQUIRED</c> state in order to simulate an Item whose login is no longer valid. This makes it easy to test Link's <a href="https://plaid.com/docs/link/update-mode">update mode</a> flow in the Sandbox environment.  After calling <c>/sandbox/item/reset_login</c>, you can then use Plaid Link update mode to restore the Item to a good state. An <c>ITEM_LOGIN_REQUIRED</c> webhook will also be fired after a call to this endpoint, if one is associated with the Item.</para>
	/// <para>In the Sandbox, Items will transition to an <c>ITEM_LOGIN_REQUIRED</c> error state automatically after 30 days, even if this endpoint is not called.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxitemreset_login" /></remarks>
	public Task<Sandbox.SandboxItemResetLoginResponse> SandboxItemResetLoginAsync(Sandbox.SandboxItemResetLoginRequest request) =>
		PostAsync("/sandbox/item/reset_login", request)
			.ParseResponseAsync<Sandbox.SandboxItemResetLoginResponse>();

	/// <summary>
	/// <para><c>/sandbox/item/application/seed</c> creates a test connected application on an existing Permissions Manager Item's login. The seeded application will appear in subsequent calls to <c>/item/application/list</c>.</para>
	/// <para>The <c>access_token</c> must belong to a Permissions Manager Item created via <c>/item/import</c> in Sandbox. The <c>application_id</c> identifies the application to seed as a connected app. To disconnect a seeded application, use <c>/item/application/unlink</c>.</para>
	/// </summary>
	public Task<Sandbox.SandboxItemApplicationSeedResponse> SandboxItemApplicationSeedAsync(Sandbox.SandboxItemApplicationSeedRequest request) =>
		PostAsync("/sandbox/item/application/seed", request)
			.ParseResponseAsync<Sandbox.SandboxItemApplicationSeedResponse>();

	/// <summary>
	/// <para><c>/sandbox/fdx/consent/seed</c> creates a test FDX consent grant (and a backing Item) for a data provider's customer in Sandbox, so the FDX Consent API endpoints can be exercised end-to-end without a live data provider connection.</para>
	/// <para><c>customer_id</c> is the data provider's identifier for the end user and <c>application_id</c> identifies the data recipient application the consent is granted to; both are required. Optionally provide <c>consent_id</c> (a UUIDv4) to control the seeded grant's identifier; one is generated when omitted. The seeded grant is returned by <c>/fdx/consents</c> and <c>/fdx/consents/{consentId}</c>, and can be revoked via <c>/fdx/consents/{consentId}/revocation</c>.</para>
	/// </summary>
	public Task<Sandbox.SandboxFdxConsentSeedResponse> SandboxFdxConsentSeedAsync(Sandbox.SandboxFdxConsentSeedRequest request) =>
		PostAsync("/sandbox/fdx/consent/seed", request)
			.ParseResponseAsync<Sandbox.SandboxFdxConsentSeedResponse>();

	/// <summary>
	/// <para>The <c>/sandbox/item/set_verification_status</c> endpoint can be used to change the verification status of an Item in the Sandbox in order to simulate the Automated Micro-deposit flow.</para>
	/// <para>For more information on testing Automated Micro-deposits in Sandbox, see <a href="https://plaid.com/docs/auth/coverage/testing#">Auth full coverage testing</a>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxitemset_verification_status" /></remarks>
	public Task<Sandbox.SandboxItemSetVerificationStatusResponse> SandboxItemSetVerificationStatusAsync(Sandbox.SandboxItemSetVerificationStatusRequest request) =>
		PostAsync("/sandbox/item/set_verification_status", request)
			.ParseResponseAsync<Sandbox.SandboxItemSetVerificationStatusResponse>();

	/// <summary>
	/// <para><c>/sandbox/user/reset_login</c> functions the same as <c>/sandbox/item/reset_login</c>, but will modify Items related to a User. This endpoint forces each Item into an <c>ITEM_LOGIN_REQUIRED</c> state in order to simulate an Item whose login is no longer valid. This makes it easy to test Link's <a href="https://plaid.com/docs/link/update-mode">update mode</a> flow in the Sandbox environment.  After calling <c>/sandbox/user/reset_login</c>, you can then use Plaid Link update mode to restore Items associated with the User to a good state. An <c>ITEM_LOGIN_REQUIRED</c> webhook will also be fired after a call to this endpoint, if one is associated with the Item.</para>
	/// <para>In the Sandbox, Items will transition to an <c>ITEM_LOGIN_REQUIRED</c> error state automatically after 30 days, even if this endpoint is not called.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxuserreset_login" /></remarks>
	public Task<Sandbox.SandboxUserResetLoginResponse> SandboxUserResetLoginAsync(Sandbox.SandboxUserResetLoginRequest request) =>
		PostAsync("/sandbox/user/reset_login", request)
			.ParseResponseAsync<Sandbox.SandboxUserResetLoginResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/bank_transfer/simulate</c> endpoint to simulate a bank transfer event in the Sandbox environment.  Note that while an event will be simulated and will appear when using endpoints such as <c>/bank_transfer/event/sync</c> or <c>/bank_transfer/event/list</c>, no transactions will actually take place and funds will not move between accounts, even within the Sandbox.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/bank-transfers/reference/#sandboxbank_transfersimulate" /></remarks>
	public Task<Sandbox.SandboxBankTransferSimulateResponse> SandboxBankTransferSimulateAsync(Sandbox.SandboxBankTransferSimulateRequest request) =>
		PostAsync("/sandbox/bank_transfer/simulate", request)
			.ParseResponseAsync<Sandbox.SandboxBankTransferSimulateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/sweep/simulate</c> endpoint to create a sweep and associated events in the Sandbox environment. Upon calling this endpoint, all transfers with a sweep status of <c>swept</c> will become <c>swept_settled</c>, all <c>posted</c> or <c>pending</c> transfers with a sweep status of <c>unswept</c> will become <c>swept</c>, and all <c>returned</c> transfers with a sweep status of <c>swept</c> will become <c>return_swept</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransfersweepsimulate" /></remarks>
	public Task<Sandbox.SandboxTransferSweepSimulateResponse> SandboxTransferSweepSimulateAsync(Sandbox.SandboxTransferSweepSimulateRequest request) =>
		PostAsync("/sandbox/transfer/sweep/simulate", request)
			.ParseResponseAsync<Sandbox.SandboxTransferSweepSimulateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/simulate</c> endpoint to simulate a transfer event in the Sandbox environment. The event will appear when using endpoints such as <c>/transfer/event/sync</c> or <c>/transfer/event/list</c>, and Plaid Ledger balances will change as they would for the same event in Production. The balance of the end user's account will not change, and no transaction will be added to that account.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransfersimulate" /></remarks>
	public Task<Sandbox.SandboxTransferSimulateResponse> SandboxTransferSimulateAsync(Sandbox.SandboxTransferSimulateRequest request) =>
		PostAsync("/sandbox/transfer/simulate", request)
			.ParseResponseAsync<Sandbox.SandboxTransferSimulateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/refund/simulate</c> endpoint to simulate a refund event in the Sandbox environment. The event will appear when using endpoints such as <c>/transfer/event/sync</c> or <c>/transfer/event/list</c>, and Plaid Ledger balances will change as they would for the same event in Production. The balance of the end user's account will not change, and no transaction will be added to that account.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransferrefundsimulate" /></remarks>
	public Task<Sandbox.SandboxTransferRefundSimulateResponse> SandboxTransferRefundSimulateAsync(Sandbox.SandboxTransferRefundSimulateRequest request) =>
		PostAsync("/sandbox/transfer/refund/simulate", request)
			.ParseResponseAsync<Sandbox.SandboxTransferRefundSimulateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/ledger/simulate_available</c> endpoint to simulate converting pending balance to available balance for all originators in the Sandbox environment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransferledgersimulate_available" /></remarks>
	public Task<Sandbox.SandboxTransferLedgerSimulateAvailableResponse> SandboxTransferLedgerSimulateAvailableAsync(Sandbox.SandboxTransferLedgerSimulateAvailableRequest request) =>
		PostAsync("/sandbox/transfer/ledger/simulate_available", request)
			.ParseResponseAsync<Sandbox.SandboxTransferLedgerSimulateAvailableResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/ledger/deposit/simulate</c> endpoint to simulate a ledger deposit event in the Sandbox environment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransferledgerdepositsimulate" /></remarks>
	public Task<Sandbox.SandboxTransferLedgerDepositSimulateResponse> SandboxTransferLedgerDepositSimulateAsync(Sandbox.SandboxTransferLedgerDepositSimulateRequest request) =>
		PostAsync("/sandbox/transfer/ledger/deposit/simulate", request)
			.ParseResponseAsync<Sandbox.SandboxTransferLedgerDepositSimulateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/ledger/withdraw/simulate</c> endpoint to simulate a ledger withdraw event in the Sandbox environment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransferledgerwithdrawsimulate" /></remarks>
	public Task<Sandbox.SandboxTransferLedgerWithdrawSimulateResponse> SandboxTransferLedgerWithdrawSimulateAsync(Sandbox.SandboxTransferLedgerWithdrawSimulateRequest request) =>
		PostAsync("/sandbox/transfer/ledger/withdraw/simulate", request)
			.ParseResponseAsync<Sandbox.SandboxTransferLedgerWithdrawSimulateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/fire_webhook</c> endpoint to manually trigger a <c>TRANSFER_EVENTS_UPDATE</c> webhook in the Sandbox environment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransferfire_webhook" /></remarks>
	public Task<Sandbox.SandboxTransferFireWebhookResponse> SandboxTransferFireWebhookAsync(Sandbox.SandboxTransferFireWebhookRequest request) =>
		PostAsync("/sandbox/transfer/fire_webhook", request)
			.ParseResponseAsync<Sandbox.SandboxTransferFireWebhookResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/test_clock/create</c> endpoint to create a <c>test_clock</c> in the Sandbox environment.</para>
	/// <para>A test clock object represents an independent timeline and has a <c>virtual_time</c> field indicating the current timestamp of the timeline. Test clocks are used for testing recurring transfers in Sandbox.</para>
	/// <para>A test clock can be associated with up to 5 recurring transfers.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransfertest_clockcreate" /></remarks>
	public Task<Sandbox.SandboxTransferTestClockCreateResponse> SandboxTransferTestClockCreateAsync(Sandbox.SandboxTransferTestClockCreateRequest request) =>
		PostAsync("/sandbox/transfer/test_clock/create", request)
			.ParseResponseAsync<Sandbox.SandboxTransferTestClockCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/test_clock/advance</c> endpoint to advance a <c>test_clock</c> in the Sandbox environment.</para>
	/// <para>A test clock object represents an independent timeline and has a <c>virtual_time</c> field indicating the current timestamp of the timeline. A test clock can be advanced by incrementing <c>virtual_time</c>, but may never go back to a lower <c>virtual_time</c>.</para>
	/// <para>If a test clock is advanced, we will simulate the changes that ought to occur during the time that elapsed.</para>
	/// <para>For example, a client creates a weekly recurring transfer with a test clock set at t. When the client advances the test clock by setting <c>virtual_time</c> = t + 15 days, 2 new originations should be created, along with the webhook events.</para>
	/// <para>The advancement of the test clock from its current <c>virtual_time</c> should be limited such that there are no more than 20 originations resulting from the advance operation on each <c>recurring_transfer</c> associated with the <c>test_clock</c>.</para>
	/// <para>For example, if the recurring transfer associated with this test clock originates once every 4 weeks, you can advance the <c>virtual_time</c> up to 80 weeks on each API call.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransfertest_clockadvance" /></remarks>
	public Task<Sandbox.SandboxTransferTestClockAdvanceResponse> SandboxTransferTestClockAdvanceAsync(Sandbox.SandboxTransferTestClockAdvanceRequest request) =>
		PostAsync("/sandbox/transfer/test_clock/advance", request)
			.ParseResponseAsync<Sandbox.SandboxTransferTestClockAdvanceResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/test_clock/get</c> endpoint to get a <c>test_clock</c> in the Sandbox environment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransfertest_clockget" /></remarks>
	public Task<Sandbox.SandboxTransferTestClockGetResponse> SandboxTransferTestClockGetAsync(Sandbox.SandboxTransferTestClockGetRequest request) =>
		PostAsync("/sandbox/transfer/test_clock/get", request)
			.ParseResponseAsync<Sandbox.SandboxTransferTestClockGetResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/transfer/test_clock/list</c> endpoint to see a list of all your test clocks in the Sandbox environment, by descending <c>virtual_time</c>. Results are paginated; use the <c>count</c> and <c>offset</c> query parameters to retrieve the desired test clocks.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxtransfertest_clocklist" /></remarks>
	public Task<Sandbox.SandboxTransferTestClockListResponse> SandboxTransferTestClockListAsync(Sandbox.SandboxTransferTestClockListRequest request) =>
		PostAsync("/sandbox/transfer/test_clock/list", request)
			.ParseResponseAsync<Sandbox.SandboxTransferTestClockListResponse>();

	/// <summary>
	/// <para><c>/sandbox/payment_profile/reset_login</c> forces a Payment Profile into a state where the login is no longer valid. This makes it easy to test update mode for Payment Profile in the Sandbox environment.</para>
	/// <para> After calling <c>/sandbox/payment_profile/reset_login</c>, calls to the <c>/transfer/authorization/create</c> with the Payment Profile will result in a <c>decision_rationale</c> <c>PAYMENT_PROFILE_LOGIN_REQUIRED</c>. You can then use update mode for Payment Profile to restore it into a good state.</para>
	/// <para> In order to invoke this endpoint, you must first <a href="https://plaid.com/docs/transfer/add-to-app/#create-a-payment-profile-optional">create a Payment Profile</a> and <a href="https://plaid.com/docs/transfer/add-to-app/#create-a-link-token">go through the Link flow</a>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxpayment_profilereset_login" /></remarks>
	public Task<Sandbox.SandboxPaymentProfileResetLoginResponse> SandboxPaymentProfileResetLoginAsync(Sandbox.SandboxPaymentProfileResetLoginRequest request) =>
		PostAsync("/sandbox/payment_profile/reset_login", request)
			.ParseResponseAsync<Sandbox.SandboxPaymentProfileResetLoginResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/payment/simulate</c> endpoint to simulate various payment events in the Sandbox environment. This endpoint will trigger the corresponding payment status webhook.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxpaymentsimulate" /></remarks>
	public Task<Sandbox.SandboxPaymentSimulateResponse> SandboxPaymentSimulateAsync(Sandbox.SandboxPaymentSimulateRequest request) =>
		PostAsync("/sandbox/payment/simulate", request)
			.ParseResponseAsync<Sandbox.SandboxPaymentSimulateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/bank_transfer/fire_webhook</c> endpoint to manually trigger a Bank Transfers webhook in the Sandbox environment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/bank-transfers/reference/#sandboxbank_transferfire_webhook" /></remarks>
	public Task<Sandbox.SandboxBankTransferFireWebhookResponse> SandboxBankTransferFireWebhookAsync(Sandbox.SandboxBankTransferFireWebhookRequest request) =>
		PostAsync("/sandbox/bank_transfer/fire_webhook", request)
			.ParseResponseAsync<Sandbox.SandboxBankTransferFireWebhookResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/income/fire_webhook</c> endpoint to manually trigger a Payroll or Document Income webhook in the Sandbox environment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxincomefire_webhook" /></remarks>
	public Task<Sandbox.SandboxIncomeFireWebhookResponse> SandboxIncomeFireWebhookAsync(Sandbox.SandboxIncomeFireWebhookRequest request) =>
		PostAsync("/sandbox/income/fire_webhook", request)
			.ParseResponseAsync<Sandbox.SandboxIncomeFireWebhookResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/bank_income/fire_webhook</c> endpoint to manually trigger a Bank Income webhook in the Sandbox environment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxbankincomefire_webhook" /></remarks>
	public Task<Sandbox.SandboxBankIncomeFireWebhookResponse> SandboxBankIncomeFireWebhookAsync(Sandbox.SandboxBankIncomeFireWebhookRequest request) =>
		PostAsync("/sandbox/bank_income/fire_webhook", request)
			.ParseResponseAsync<Sandbox.SandboxBankIncomeFireWebhookResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/cra/cashflow_updates/update</c> endpoint to manually trigger an update for the legacy Cash Flow Updates product in the Sandbox environment. To simulate a report generation for a CRA Servicing subscription, use <c>/sandbox/cra/servicing/simulate</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxcracashflow_updatesupdate" /></remarks>
	public Task<Sandbox.SandboxCraCashflowUpdatesUpdateResponse> SandboxCraCashflowUpdatesUpdateAsync(Sandbox.SandboxCraCashflowUpdatesUpdateRequest request) =>
		PostAsync("/sandbox/cra/cashflow_updates/update", request)
			.ParseResponseAsync<Sandbox.SandboxCraCashflowUpdatesUpdateResponse>();

	/// <summary>
	/// <para>Use the <c>/sandbox/cra/servicing/simulate</c> endpoint to simulate a report update for a CRA Servicing subscription in the Sandbox environment. The endpoint seeds a report, returns a <c>report_id</c> that can be fetched via <c>/cra/report/get</c> with <c>decision_stage</c> set to <c>SERVICING</c>, and fires a <c>CRA_REPORT_UPDATED</c> webhook, mirroring the notification a live subscription would emit.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/sandbox/#sandboxcraservicingsimulate" /></remarks>
	public Task<Sandbox.SandboxCraServicingSimulateResponse> SandboxCraServicingSimulateAsync(Sandbox.SandboxCraServicingSimulateRequest request) =>
		PostAsync("/sandbox/cra/servicing/simulate", request)
			.ParseResponseAsync<Sandbox.SandboxCraServicingSimulateResponse>();

	/// <summary>
	/// <para>Save the selected accounts when connecting to the Platypus OAuth institution</para>
	/// </summary>
	public Task<Sandbox.SandboxOauthSelectAccountsResponse> SandboxOauthSelectAccountsAsync(Sandbox.SandboxOauthSelectAccountsRequest request) =>
		PostAsync("/sandbox/oauth/select_accounts", request)
			.ParseResponseAsync<Sandbox.SandboxOauthSelectAccountsResponse>();

}
