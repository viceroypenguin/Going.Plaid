namespace Going.Plaid;

public sealed partial class PlaidClient
{
	/// <summary>
	/// <para>Use this endpoint to get basic information about a user as it relates to their fraud profile with Protect.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docsnone" /></remarks>
	public Task<Protect.ProtectUserInsightsGetResponse> ProtectUserInsightsGetAsync(Protect.ProtectUserInsightsGetRequest request) =>
		PostAsync("/protect/user/insights/get", request)
			.ParseResponseAsync<Protect.ProtectUserInsightsGetResponse>();

	/// <summary>
	/// <para>Use this endpoint to create a Protect report to document fraud incidents, investigation outcomes, or other risk events. This endpoint allows you to report various types of incidents including account takeovers, identity fraud, unauthorized transactions, and other security events. The reported data helps improve fraud detection models and provides valuable feedback to enhance the overall security of the Plaid network.</para>
	/// <para>Reports can be created for confirmed incidents that have been fully investigated, or for suspected incidents that require further review. You can associate reports with specific users, sessions, or transactions to provide comprehensive context about the incident. Each report must include <c>user_id</c>, <c>client_user_id</c>, or an <c>incident_event</c> with at least one supported identifier: <c>link_session_id</c>, <c>idv_session_id</c>, <c>protect_event_id</c>, <c>signal_client_transaction_id</c>, or <c>access_token</c>. Context fields such as <c>internal_reference</c>, <c>time</c>, <c>amount</c>, and <c>bank_account</c> do not satisfy this identifier requirement.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/protect/#protectreportcreate" /></remarks>
	public Task<Protect.ProtectReportCreateResponse> ProtectReportCreateAsync(Protect.ProtectReportCreateRequest request) =>
		PostAsync("/protect/report/create", request)
			.ParseResponseAsync<Protect.ProtectReportCreateResponse>();

	/// <summary>
	/// <para>Use this endpoint to record a cash-advance decision as feedback. A decision is a determination of whether to approve a user's requested advance and on what terms.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/protect/#protectcash_advancedecisioncreate" /></remarks>
	public Task<Protect.ProtectCashAdvanceDecisionCreateResponse> ProtectCashAdvanceDecisionCreateAsync(Protect.ProtectCashAdvanceDecisionCreateRequest request) =>
		PostAsync("/protect/cash_advance/decision/create", request)
			.ParseResponseAsync<Protect.ProtectCashAdvanceDecisionCreateResponse>();

	/// <summary>
	/// <para>Use this endpoint to record a cash-advance repayment as feedback. A repayment is a record paying back all or some of a previously-taken cash-advance.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/protect/#protectcash_advancerepaymentcreate" /></remarks>
	public Task<Protect.ProtectCashAdvanceRepaymentCreateResponse> ProtectCashAdvanceRepaymentCreateAsync(Protect.ProtectCashAdvanceRepaymentCreateRequest request) =>
		PostAsync("/protect/cash_advance/repayment/create", request)
			.ParseResponseAsync<Protect.ProtectCashAdvanceRepaymentCreateResponse>();

	/// <summary>
	/// <para>Upload a CSV file of cash advance decision or repayment feedback. Each row is equivalent to one call to <c>/protect/cash_advance/decision/create</c> or <c>/protect/cash_advance/repayment/create</c>. Send the request as <c>multipart/form-data</c> with <c>client_id</c> and <c>secret</c> in the <c>PLAID-CLIENT-ID</c> and <c>PLAID-SECRET</c> headers. The file is accepted for asynchronous processing; the response contains a <c>request_id</c> and an <c>upload_id</c> that identifies the upload.</para>
	/// <para>The file must pass all of the following validations:</para>
	/// <para>- The header row has exactly the columns for the file's <c>feedback_type</c>.</para>
	/// <para>- Every row has the same number of columns as the header row.</para>
	/// <para>- At least half of the rows pass validation.</para>
	/// <para>- At least one user in the first 50 valid rows has a linked Item.</para>
	/// <para>A file that fails any of these validations is rejected with an <c>INVALID_REQUEST</c> error. In an accepted file, any rows that fail validation are skipped. For the CSV columns, see <a href="https://plaid.com/docs/protect/cash-advance-index/#report-advance-outcomes">Report advance outcomes</a>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/protect/#protectcash_advancefeedbackupload" /></remarks>
	public Task<Protect.ProtectCashAdvanceFeedbackUploadResponse> ProtectCashAdvanceFeedbackUploadAsync(Protect.ProtectCashAdvanceFeedbackUploadRequest request) =>
		PostAsync("/protect/cash_advance/feedback/upload", request)
			.ParseResponseAsync<Protect.ProtectCashAdvanceFeedbackUploadResponse>();

	/// <summary>
	/// <para>Compute a Protect Trust Index score for a user. The model selected determines what is scored and what additional fields the response contains. For example, <c>ti-link-session-3-&lt;client&gt;</c> scores a completed Link session for fraud risk; <c>cash-advance-ongoing-&lt;client&gt;-1.0</c> scores repayment risk for a cash advance, additionally populating per-amount-bucket subscores. Cash-advance models require that the user have a Plaid Item with Transactions enabled, or an Assets Report, before scoring.</para>
	/// <para>For Trust Index Link session models, wait for the <c>PROTECT_USER_EVENT</c> webhook with <c>event_type</c> set to <c>PROTECT_RUN_FINISH</c>, then pass its <c>link_session_id</c> as <c>model_inputs.link.link_session_id</c>.</para>
	/// <para>If the request returns <a href="https://plaid.com/docs/errors/invalid-request/#session_not_ready"><c>SESSION_NOT_READY</c></a>, even after <c>PROTECT_RUN_FINISH</c>, retry with exponential backoff until you get a result or need to make your decision. If it returns <a href="https://plaid.com/docs/errors/invalid-request/#session_ineligible"><c>SESSION_INELIGIBLE</c></a>, the session can't be scored, so don't retry.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/protect/#protectcompute" /></remarks>
	public Task<Protect.ProtectComputeResponse> ProtectComputeAsync(Protect.ProtectComputeRequest request) =>
		PostAsync("/protect/compute", request)
			.ParseResponseAsync<Protect.ProtectComputeResponse>();

	/// <summary>
	/// <para>Send a new event to enrich user data and optionally get a Trust Index score for the event.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docsnone" /></remarks>
	public Task<Protect.ProtectEventSendResponse> ProtectEventSendAsync(Protect.ProtectEventSendRequest request) =>
		PostAsync("/protect/event/send", request)
			.ParseResponseAsync<Protect.ProtectEventSendResponse>();

	/// <summary>
	/// <para>Get information about a user event including Trust Index score and fraud attributes.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docsnone" /></remarks>
	public Task<Protect.ProtectEventGetResponse> ProtectEventGetAsync(Protect.ProtectEventGetRequest request) =>
		PostAsync("/protect/event/get", request)
			.ParseResponseAsync<Protect.ProtectEventGetResponse>();

}
