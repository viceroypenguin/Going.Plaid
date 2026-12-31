namespace Going.Plaid;

public sealed partial class PlaidClient
{
	/// <summary>
	/// <para>The <c>/transfer/get</c> endpoint fetches information about the transfer corresponding to the given <c>transfer_id</c> or <c>authorization_id</c>. One of <c>transfer_id</c> or <c>authorization_id</c> must be populated but not both.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/reading-transfers/#transferget" /></remarks>
	public Task<Transfer.TransferGetResponse> TransferGetAsync(Transfer.TransferGetRequest request) =>
		PostAsync("/transfer/get", request)
			.ParseResponseAsync<Transfer.TransferGetResponse>();

	/// <summary>
	/// <para>The <c>/transfer/recurring/get</c> fetches information about the recurring transfer corresponding to the given <c>recurring_transfer_id</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/recurring-transfers/#transferrecurringget" /></remarks>
	public Task<Transfer.TransferRecurringGetResponse> TransferRecurringGetAsync(Transfer.TransferRecurringGetRequest request) =>
		PostAsync("/transfer/recurring/get", request)
			.ParseResponseAsync<Transfer.TransferRecurringGetResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/authorization/create</c> endpoint to authorize a transfer. This endpoint must be called prior to calling <c>/transfer/create</c>. The transfer authorization will expire if not used after one hour. (You can contact your account manager to change the default authorization lifetime.)</para>
	/// <para>There are four possible outcomes to calling this endpoint:</para>
	/// <para>  - If the <c>authorization.decision</c> in the response is <c>declined</c>, the proposed transfer has failed the risk check and you cannot proceed with the transfer.</para>
	/// <para>  - If the <c>authorization.decision</c> is <c>user_action_required</c>, additional user input is needed, usually to fix a broken bank connection, before Plaid can properly assess the risk. You need to launch Link in update mode to complete the required user action. When calling <c>/link/token/create</c> to get a new Link token, instead of providing <c>access_token</c> in the request, you should set <a href="https://plaid.com/docs/api/link/#link-token-create-request-transfer-authorization-id"><c>transfer.authorization_id</c></a> as the <c>authorization.id</c>. After the Link flow is completed, you may re-attempt the authorization.</para>
	/// <para>  - If the <c>authorization.decision</c> is <c>approved</c>, and the <c>authorization.decision_rationale.code</c> is <c>null</c>, the transfer has passed the risk check and you can proceed to call <c>/transfer/create</c>.</para>
	/// <para>  - If the <c>authorization.decision</c> is <c>approved</c> and the <c>authorization.decision_rationale.code</c> is non-<c>null</c>, the risk check could not be run: you may proceed with the transfer, but should perform your own risk evaluation. For more details, see the response schema.</para>
	/// <para>In Plaid's Sandbox environment the decisions will be returned as follows:</para>
	/// <para>  - To approve a transfer with <c>null</c> rationale code, make an authorization request with an <c>amount</c> less than the available balance in the account.</para>
	/// <para>  - To approve a transfer with the rationale code <c>MANUALLY_VERIFIED_ITEM</c>, create an Item in Link through the <a href="https://plaid.com/docs/auth/coverage/testing/#testing-same-day-micro-deposits">Same-Day Micro-deposits flow</a>.</para>
	/// <para>  - To get an authorization decision of <c>user_action_required</c>, <a href="https://plaid.com/docs/sandbox/#item_login_required">reset the login for an Item</a>.</para>
	/// <para>  - To decline a transfer with the rationale code <c>NSF</c>, the available balance on the account must be less than the authorization <c>amount</c>. See <a href="https://plaid.com/docs/sandbox/user-custom/">Create Sandbox test data</a> for details on how to customize data in Sandbox.</para>
	/// <para>  - To decline a transfer with the rationale code <c>RISK</c>, the available balance on the account must be exactly $0. See <a href="https://plaid.com/docs/sandbox/user-custom/">Create Sandbox test data</a> for details on how to customize data in Sandbox.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/initiating-transfers/#transferauthorizationcreate" /></remarks>
	public Task<Transfer.TransferAuthorizationCreateResponse> TransferAuthorizationCreateAsync(Transfer.TransferAuthorizationCreateRequest request) =>
		PostAsync("/transfer/authorization/create", request)
			.ParseResponseAsync<Transfer.TransferAuthorizationCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/authorization/cancel</c> endpoint to cancel a transfer authorization. A transfer authorization is eligible for cancellation if it has not yet been used to create a transfer.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/initiating-transfers/#transferauthorizationcancel" /></remarks>
	public Task<Transfer.TransferAuthorizationCancelResponse> TransferAuthorizationCancelAsync(Transfer.TransferAuthorizationCancelRequest request) =>
		PostAsync("/transfer/authorization/cancel", request)
			.ParseResponseAsync<Transfer.TransferAuthorizationCancelResponse>();

	/// <summary>
	/// <para>(Deprecated) Use the <c>/transfer/ledger/get</c> endpoint to view a balance held with Plaid.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/none/" /></remarks>
	public Task<Transfer.TransferBalanceGetResponse> TransferBalanceGetAsync(Transfer.TransferBalanceGetRequest request) =>
		PostAsync("/transfer/balance/get", request)
			.ParseResponseAsync<Transfer.TransferBalanceGetResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/capabilities/get</c> endpoint to determine the RTP eligibility information of an account to be used with Transfer. This endpoint works on all Transfer-capable Items, including those created by <c>/transfer/migrate_account</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/account-linking/#transfercapabilitiesget" /></remarks>
	public Task<Transfer.TransferCapabilitiesGetResponse> TransferCapabilitiesGetAsync(Transfer.TransferCapabilitiesGetRequest request) =>
		PostAsync("/transfer/capabilities/get", request)
			.ParseResponseAsync<Transfer.TransferCapabilitiesGetResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/configuration/get</c> endpoint to view your transfer product configurations.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/metrics/#transferconfigurationget" /></remarks>
	public Task<Transfer.TransferConfigurationGetResponse> TransferConfigurationGetAsync(Transfer.TransferConfigurationGetRequest request) =>
		PostAsync("/transfer/configuration/get", request)
			.ParseResponseAsync<Transfer.TransferConfigurationGetResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/ledger/get</c> endpoint to view a balance on the ledger held with Plaid.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/ledger/#transferledgerget" /></remarks>
	public Task<Transfer.TransferLedgerGetResponse> TransferLedgerGetAsync(Transfer.TransferLedgerGetRequest request) =>
		PostAsync("/transfer/ledger/get", request)
			.ParseResponseAsync<Transfer.TransferLedgerGetResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/ledger/distribute</c> endpoint to move available balance between ledgers, if you have multiple. If you're a platform, you can move funds between one of your ledgers and one of your customer's ledgers.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/ledger/#transferledgerdistribute" /></remarks>
	public Task<Transfer.TransferLedgerDistributeResponse> TransferLedgerDistributeAsync(Transfer.TransferLedgerDistributeRequest request) =>
		PostAsync("/transfer/ledger/distribute", request)
			.ParseResponseAsync<Transfer.TransferLedgerDistributeResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/ledger/deposit</c> endpoint to deposit funds into Plaid Ledger.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/ledger/#transferledgerdeposit" /></remarks>
	public Task<Transfer.TransferLedgerDepositResponse> TransferLedgerDepositAsync(Transfer.TransferLedgerDepositRequest request) =>
		PostAsync("/transfer/ledger/deposit", request)
			.ParseResponseAsync<Transfer.TransferLedgerDepositResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/ledger/withdraw</c> endpoint to withdraw funds from a Plaid Ledger balance.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/ledger/#transferledgerwithdraw" /></remarks>
	public Task<Transfer.TransferLedgerWithdrawResponse> TransferLedgerWithdrawAsync(Transfer.TransferLedgerWithdrawRequest request) =>
		PostAsync("/transfer/ledger/withdraw", request)
			.ParseResponseAsync<Transfer.TransferLedgerWithdrawResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/originator/funding_account/update</c> endpoint to update the funding account associated with the originator.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferoriginatorfunding_accountupdate" /></remarks>
	public Task<Transfer.TransferOriginatorFundingAccountUpdateResponse> TransferOriginatorFundingAccountUpdateAsync(Transfer.TransferOriginatorFundingAccountUpdateRequest request) =>
		PostAsync("/transfer/originator/funding_account/update", request)
			.ParseResponseAsync<Transfer.TransferOriginatorFundingAccountUpdateResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/originator/funding_account/create</c> endpoint to create a new funding account for the originator.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferoriginatorfunding_accountcreate" /></remarks>
	public Task<Transfer.TransferOriginatorFundingAccountCreateResponse> TransferOriginatorFundingAccountCreateAsync(Transfer.TransferOriginatorFundingAccountCreateRequest request) =>
		PostAsync("/transfer/originator/funding_account/create", request)
			.ParseResponseAsync<Transfer.TransferOriginatorFundingAccountCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/metrics/get</c> endpoint to view your transfer product usage metrics.</para>
	/// <para>In the Sandbox environment, this endpoint returns static placeholder values rather than metrics computed from your Sandbox transfer activity.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/metrics/#transfermetricsget" /></remarks>
	public Task<Transfer.TransferMetricsGetResponse> TransferMetricsGetAsync(Transfer.TransferMetricsGetRequest request) =>
		PostAsync("/transfer/metrics/get", request)
			.ParseResponseAsync<Transfer.TransferMetricsGetResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/create</c> endpoint to initiate a new transfer. This endpoint is retryable and idempotent; if a transfer with the provided <c>authorization_id</c> has already been created, it will return the transfer details without creating a new transfer. A transfer may still be created if a 500 error is returned; to detect this scenario, use <a href="https://plaid.com/docs/transfer/reconciling-transfers/">Transfer events</a>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/initiating-transfers/#transfercreate" /></remarks>
	public Task<Transfer.TransferCreateResponse> TransferCreateAsync(Transfer.TransferCreateRequest request) =>
		PostAsync("/transfer/create", request)
			.ParseResponseAsync<Transfer.TransferCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/recurring/create</c> endpoint to initiate a new recurring transfer. This capability is not currently supported for Transfer UI or Transfer for Platforms (beta) customers.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/recurring-transfers/#transferrecurringcreate" /></remarks>
	public Task<Transfer.TransferRecurringCreateResponse> TransferRecurringCreateAsync(Transfer.TransferRecurringCreateRequest request) =>
		PostAsync("/transfer/recurring/create", request)
			.ParseResponseAsync<Transfer.TransferRecurringCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/list</c> endpoint to see a list of all your transfers and their statuses. Results are paginated; use the <c>count</c> and <c>offset</c> query parameters to retrieve the desired transfers.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/reading-transfers/#transferlist" /></remarks>
	public Task<Transfer.TransferListResponse> TransferListAsync(Transfer.TransferListRequest request) =>
		PostAsync("/transfer/list", request)
			.ParseResponseAsync<Transfer.TransferListResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/recurring/list</c> endpoint to see a list of all your recurring transfers and their statuses. Results are paginated; use the <c>count</c> and <c>offset</c> query parameters to retrieve the desired recurring transfers.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/recurring-transfers/#transferrecurringlist" /></remarks>
	public Task<Transfer.TransferRecurringListResponse> TransferRecurringListAsync(Transfer.TransferRecurringListRequest request) =>
		PostAsync("/transfer/recurring/list", request)
			.ParseResponseAsync<Transfer.TransferRecurringListResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/cancel</c> endpoint to cancel a transfer.  A transfer is eligible for cancellation if the <c>cancellable</c> property returned by <c>/transfer/get</c> is <c>true</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/initiating-transfers/#transfercancel" /></remarks>
	public Task<Transfer.TransferCancelResponse> TransferCancelAsync(Transfer.TransferCancelRequest request) =>
		PostAsync("/transfer/cancel", request)
			.ParseResponseAsync<Transfer.TransferCancelResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/recurring/cancel</c> endpoint to cancel a recurring transfer.  A scheduled transfer that hasn't been submitted to the bank will be cancelled.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/recurring-transfers/#transferrecurringcancel" /></remarks>
	public Task<Transfer.TransferRecurringCancelResponse> TransferRecurringCancelAsync(Transfer.TransferRecurringCancelRequest request) =>
		PostAsync("/transfer/recurring/cancel", request)
			.ParseResponseAsync<Transfer.TransferRecurringCancelResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/event/list</c> endpoint to get a list of transfer events based on specified filter criteria.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/reading-transfers/#transfereventlist" /></remarks>
	public Task<Transfer.TransferEventListResponse> TransferEventListAsync(Transfer.TransferEventListRequest request) =>
		PostAsync("/transfer/event/list", request)
			.ParseResponseAsync<Transfer.TransferEventListResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/ledger/event/list</c> endpoint to get a list of ledger events for a specific ledger based on specified filter criteria.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/ledger/#transferledgereventlist" /></remarks>
	public Task<Transfer.TransferLedgerEventListResponse> TransferLedgerEventListAsync(Transfer.TransferLedgerEventListRequest request) =>
		PostAsync("/transfer/ledger/event/list", request)
			.ParseResponseAsync<Transfer.TransferLedgerEventListResponse>();

	/// <summary>
	/// <para><c>/transfer/event/sync</c> allows you to request up to the next 500 transfer events that happened after a specific <c>event_id</c>. Use the <c>/transfer/event/sync</c> endpoint to guarantee you have seen all transfer events.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/reading-transfers/#transfereventsync" /></remarks>
	public Task<Transfer.TransferEventSyncResponse> TransferEventSyncAsync(Transfer.TransferEventSyncRequest request) =>
		PostAsync("/transfer/event/sync", request)
			.ParseResponseAsync<Transfer.TransferEventSyncResponse>();

	/// <summary>
	/// <para>The <c>/transfer/sweep/get</c> endpoint fetches a sweep corresponding to the given <c>sweep_id</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/reading-transfers/#transfersweepget" /></remarks>
	public Task<Transfer.TransferSweepGetResponse> TransferSweepGetAsync(Transfer.TransferSweepGetRequest request) =>
		PostAsync("/transfer/sweep/get", request)
			.ParseResponseAsync<Transfer.TransferSweepGetResponse>();

	/// <summary>
	/// <para>The <c>/transfer/sweep/list</c> endpoint fetches sweeps matching the given filters.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/reading-transfers/#transfersweeplist" /></remarks>
	public Task<Transfer.TransferSweepListResponse> TransferSweepListAsync(Transfer.TransferSweepListRequest request) =>
		PostAsync("/transfer/sweep/list", request)
			.ParseResponseAsync<Transfer.TransferSweepListResponse>();

	/// <summary>
	/// <para>As an alternative to adding Items via Link, you can also use the <c>/transfer/migrate_account</c> endpoint to migrate previously-verified account and routing numbers to Plaid Items. This endpoint is also required when adding an Item for use with wire transfers; if you intend to create wire transfers on this account, you must provide <c>wire_routing_number</c>. Note that Items created in this way are not compatible with endpoints for other products, such as <c>/accounts/balance/get</c>, and can only be used with Transfer endpoints.  If you require access to other endpoints, create the Item through Link instead.  Access to <c>/transfer/migrate_account</c> is not enabled by default; to obtain access, contact your Plaid account manager or <a href="https://dashboard.plaid.com/support">support</a>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/account-linking/#transfermigrate_account" /></remarks>
	public Task<Transfer.TransferMigrateAccountResponse> TransferMigrateAccountAsync(Transfer.TransferMigrateAccountRequest request) =>
		PostAsync("/transfer/migrate_account", request)
			.ParseResponseAsync<Transfer.TransferMigrateAccountResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/intent/create</c> endpoint to generate a transfer intent object and invoke the Transfer UI.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/account-linking/#transferintentcreate" /></remarks>
	public Task<Transfer.TransferIntentCreateResponse> TransferIntentCreateAsync(Transfer.TransferIntentCreateRequest request) =>
		PostAsync("/transfer/intent/create", request)
			.ParseResponseAsync<Transfer.TransferIntentCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/intent/get</c> endpoint to retrieve more information about a transfer intent.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/account-linking/#transferintentget" /></remarks>
	public Task<Transfer.TransferIntentGetResponse> TransferIntentGetAsync(Transfer.TransferIntentGetRequest request) =>
		PostAsync("/transfer/intent/get", request)
			.ParseResponseAsync<Transfer.TransferIntentGetResponse>();

	/// <summary>
	/// <para>The <c>/transfer/repayment/list</c> endpoint fetches repayments matching the given filters. Repayments are returned in reverse-chronological order (most recent first) starting at the given <c>start_date</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/#transferrepaymentlist" /></remarks>
	public Task<Transfer.TransferRepaymentListResponse> TransferRepaymentListAsync(Transfer.TransferRepaymentListRequest request) =>
		PostAsync("/transfer/repayment/list", request)
			.ParseResponseAsync<Transfer.TransferRepaymentListResponse>();

	/// <summary>
	/// <para>The <c>/transfer/repayment/return/list</c> endpoint retrieves the set of returns that were batched together into the specified repayment. The sum of amounts of returns retrieved by this request equals the amount of the repayment.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/#transferrepaymentreturnlist" /></remarks>
	public Task<Transfer.TransferRepaymentReturnListResponse> TransferRepaymentReturnListAsync(Transfer.TransferRepaymentReturnListRequest request) =>
		PostAsync("/transfer/repayment/return/list", request)
			.ParseResponseAsync<Transfer.TransferRepaymentReturnListResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/platform/requirement/submit</c> endpoint to submit additional onboarding information that is needed by Plaid to approve or decline the originator. See <a href="https://docs.google.com/document/d/1NEQkTD0sVK50iAQi6xHigrexDUxZ4QxXqSEfV_FFTiU/">Requirement type schema documentation</a> for a list of requirement types and possible values.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferplatformrequirementsubmit" /></remarks>
	public Task<Transfer.TransferPlatformRequirementSubmitResponse> TransferPlatformRequirementSubmitAsync(Transfer.TransferPlatformRequirementSubmitRequest request) =>
		PostAsync("/transfer/platform/requirement/submit", request)
			.ParseResponseAsync<Transfer.TransferPlatformRequirementSubmitResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/originator/create</c> endpoint to create a new originator and return an <c>originator_client_id</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferoriginatorcreate" /></remarks>
	public Task<Transfer.TransferOriginatorCreateResponse> TransferOriginatorCreateAsync(Transfer.TransferOriginatorCreateRequest request) =>
		PostAsync("/transfer/originator/create", request)
			.ParseResponseAsync<Transfer.TransferOriginatorCreateResponse>();

	/// <summary>
	/// <para>The <c>/transfer/questionnaire/create</c> endpoint generates a Plaid-hosted onboarding UI URL. Redirect the originator to this URL to provide their due diligence information and agree to Plaid's terms for ACH money movement.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferquestionnairecreate" /></remarks>
	public Task<Transfer.TransferQuestionnaireCreateResponse> TransferQuestionnaireCreateAsync(Transfer.TransferQuestionnaireCreateRequest request) =>
		PostAsync("/transfer/questionnaire/create", request)
			.ParseResponseAsync<Transfer.TransferQuestionnaireCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/diligence/submit</c> endpoint to submit transfer diligence on behalf of the originator (i.e., the end customer).</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferdiligencesubmit" /></remarks>
	public Task<Transfer.TransferDiligenceSubmitResponse> TransferDiligenceSubmitAsync(Transfer.TransferDiligenceSubmitRequest request) =>
		PostAsync("/transfer/diligence/submit", request)
			.ParseResponseAsync<Transfer.TransferDiligenceSubmitResponse>();

	/// <summary>
	/// <para>Third-party sender customers can use the <c>/transfer/diligence/document/upload</c> endpoint to upload a document on behalf of their end customer (i.e. originator) to Plaid. You'll need to send a request of type <c>multipart/form-data</c>.</para>
	/// <para>You must provide the <c>client_id</c> in the <c>PLAID-CLIENT-ID</c> header and <c>secret</c> in the <c>PLAID-SECRET</c> header.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferdiligencedocumentupload" /></remarks>
	public Task<Transfer.TransferDiligenceDocumentUploadResponse> TransferDiligenceDocumentUploadAsync(Transfer.TransferDiligenceDocumentUploadRequest request) =>
		PostAsync("/transfer/diligence/document/upload", request)
			.ParseResponseAsync<Transfer.TransferDiligenceDocumentUploadResponse>();

	/// <summary>
	/// <para>The <c>/transfer/originator/get</c> endpoint gets status updates for an originator's onboarding process. This information is also available via the Transfer page on the Plaid dashboard.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferoriginatorget" /></remarks>
	public Task<Transfer.TransferOriginatorGetResponse> TransferOriginatorGetAsync(Transfer.TransferOriginatorGetRequest request) =>
		PostAsync("/transfer/originator/get", request)
			.ParseResponseAsync<Transfer.TransferOriginatorGetResponse>();

	/// <summary>
	/// <para>The <c>/transfer/originator/list</c> endpoint gets status updates for all of your originators' onboarding. This information is also available via the Plaid dashboard.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferoriginatorlist" /></remarks>
	public Task<Transfer.TransferOriginatorListResponse> TransferOriginatorListAsync(Transfer.TransferOriginatorListRequest request) =>
		PostAsync("/transfer/originator/list", request)
			.ParseResponseAsync<Transfer.TransferOriginatorListResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/refund/create</c> endpoint to create a refund for a transfer. A transfer can be refunded if the transfer was initiated in the past 180 days.</para>
	/// <para>Refunds come out of the available balance of the ledger used for the original debit transfer. If there are not enough funds in the available balance to cover the refund amount, the refund will be rejected. Plaid does not impose a hold time before a refund can be created; you do not need to wait for the original transfer to settle.</para>
	/// <para>A refund can still be issued even if the Item's <c>access_token</c> is no longer valid (e.g. if the user revoked OAuth consent or the Item was deleted via <c>/item/remove</c>), as long as the account and routing number pair used to make the original transaction is still valid. A refund cannot be issued if the Item has an <a href="https://plaid.com/docs/auth/#tokenized-account-numbers">invalidated TAN</a>, which can occur at Chase or PNC.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/refunds/#transferrefundcreate" /></remarks>
	public Task<Transfer.TransferRefundCreateResponse> TransferRefundCreateAsync(Transfer.TransferRefundCreateRequest request) =>
		PostAsync("/transfer/refund/create", request)
			.ParseResponseAsync<Transfer.TransferRefundCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/return/recover</c> endpoint to notify Plaid that you have recovered some or all of the loss on a returned guaranteed transfer.</para>
	/// <para>Recovery can be reported in full or in parts. Plaid debits your Ledger for at most the guaranteed amount of the original transfer. If a call would bring the total recovered past the guaranteed amount, only the remaining amount will be debited. If earlier calls already add up to the guaranteed amount, the call succeeds without a debit or a <c>client_return_recovered</c> event.</para>
	/// <para>This endpoint is available only if joint return recovery is enabled for your client. To enable it, contact your account manager.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/guaranteed-payments/#transferreturnrecover" /></remarks>
	public Task<Transfer.TransferReturnRecoverResponse> TransferReturnRecoverAsync(Transfer.TransferReturnRecoverRequest request) =>
		PostAsync("/transfer/return/recover", request)
			.ParseResponseAsync<Transfer.TransferReturnRecoverResponse>();

	/// <summary>
	/// <para>The <c>/transfer/refund/get</c> endpoint fetches information about the refund corresponding to the given <c>refund_id</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/refunds/#transferrefundget" /></remarks>
	public Task<Transfer.TransferRefundGetResponse> TransferRefundGetAsync(Transfer.TransferRefundGetRequest request) =>
		PostAsync("/transfer/refund/get", request)
			.ParseResponseAsync<Transfer.TransferRefundGetResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/refund/cancel</c> endpoint to cancel a refund.  A refund is eligible for cancellation if it has not yet been submitted to the payment network.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/refunds/#transferrefundcancel" /></remarks>
	public Task<Transfer.TransferRefundCancelResponse> TransferRefundCancelAsync(Transfer.TransferRefundCancelRequest request) =>
		PostAsync("/transfer/refund/cancel", request)
			.ParseResponseAsync<Transfer.TransferRefundCancelResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/platform/originator/create</c> endpoint to submit information about the originator you are onboarding, including the originator's agreement to the required legal terms.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferplatformoriginatorcreate" /></remarks>
	public Task<Transfer.TransferPlatformOriginatorCreateResponse> TransferPlatformOriginatorCreateAsync(Transfer.TransferPlatformOriginatorCreateRequest request) =>
		PostAsync("/transfer/platform/originator/create", request)
			.ParseResponseAsync<Transfer.TransferPlatformOriginatorCreateResponse>();

	/// <summary>
	/// <para>Use the <c>/transfer/platform/person/create</c> endpoint to create a person associated with an originator (e.g. beneficial owner or control person) and optionally submit personal identification information for them.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/transfer/platform-payments/#transferplatformpersoncreate" /></remarks>
	public Task<Transfer.TransferPlatformPersonCreateResponse> TransferPlatformPersonCreateAsync(Transfer.TransferPlatformPersonCreateRequest request) =>
		PostAsync("/transfer/platform/person/create", request)
			.ParseResponseAsync<Transfer.TransferPlatformPersonCreateResponse>();

}
