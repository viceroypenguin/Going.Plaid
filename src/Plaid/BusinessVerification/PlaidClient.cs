namespace Going.Plaid;

public sealed partial class PlaidClient
{
	/// <summary>
	/// <para>Retrieve the current status and results of a business verification. After receiving a <c>BUSINESS_VERIFICATION</c> webhook with <c>webhook_code: STATUS_UPDATED</c>, pass the payload's <c>business_verification_id</c> and call this endpoint in the Plaid environment specified in the payload.</para>
	/// <para>If you haven't received a webhook with a final status, poll this endpoint in the same environment as <c>/business_verification/create</c>, using the <c>id</c> from that response as <c>business_verification_id</c>. Stop polling when the top-level <c>status</c> is <c>success</c> or <c>failed</c>. A verification in <c>pending_review</c> stays there until your team reviews its screening hits in the Plaid Dashboard, so it can remain in that state much longer than automated checks take.</para>
	/// <para>Result objects can be <c>null</c> while checks are processing or when no result is available. Read the overall <c>status</c> and individual check results to determine the outcome.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/business-verification/#businessverificationget" /></remarks>
	public Task<BusinessVerification.BusinessVerificationGetResponse> BusinessVerificationGetAsync(BusinessVerification.BusinessVerificationGetRequest request) =>
		PostAsync("/business_verification/get", request)
			.ParseResponseAsync<BusinessVerification.BusinessVerificationGetResponse>();

	/// <summary>
	/// <para>Create a business verification to check a business's identity and risk profile. Provide a published <c>template_id</c>, <c>client_user_id</c>, business name, and complete US business address. Plaid applies the active published version of the template in the requested environment. The template configures the checks, including optional website analysis and industry classification. The response identifies the applied template and version and includes <c>requested_checks</c> for the selected optional checks.</para>
	/// <para>Verification processing is asynchronous. A newly created verification initially has <c>status: active</c>. Save the returned <c>id</c> to look up the verification. If you subscribe to the Business Verification status event, Plaid sends a <c>BUSINESS_VERIFICATION</c> webhook with <c>webhook_code: STATUS_UPDATED</c> whenever the verification's status changes, including when it moves to <c>pending_review</c> and when it reaches <c>success</c> or <c>failed</c>. Call <c>/business_verification/get</c> to retrieve the current status and results.</para>
	/// <para>A duplicate create for the same client, <c>client_user_id</c>, and logical <c>template_id</c> returns HTTP 400 by default, regardless of template version. Set <c>is_idempotent</c> to <c>true</c> to return the existing verification and its originally applied template version. Schema-valid input differences are ignored; inputs are not updated and checks are not rerun. If the existing verification was started through a hosted Business Verification flow and hasn't been submitted yet, the request returns HTTP 400 even when <c>is_idempotent</c> is <c>true</c>.</para>
	/// </summary>
	/// <remarks><see href="https://plaid.com/docs/api/products/business-verification/#businessverificationcreate" /></remarks>
	public Task<BusinessVerification.BusinessVerificationCreateResponse> BusinessVerificationCreateAsync(BusinessVerification.BusinessVerificationCreateRequest request) =>
		PostAsync("/business_verification/create", request)
			.ParseResponseAsync<BusinessVerification.BusinessVerificationCreateResponse>();

}
