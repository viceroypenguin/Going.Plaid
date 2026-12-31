namespace Going.Plaid.BusinessVerification;

/// <summary>
/// <para>Request input for creating a business verification</para>
/// </summary>
public partial class BusinessVerificationCreateRequest : RequestBase
{
	/// <summary>
	/// <para>Logical ID of the Business Verification template to apply. The server selects its active published version in this environment. Do not supply a template version.</para>
	/// </summary>
	[JsonPropertyName("template_id")]
	public string TemplateId { get; set; } = default!;

	/// <summary>
	/// <para>A unique ID that identifies the end user in your system. This ID can also be used to associate user-specific data from other Plaid products. Financial Account Matching requires this field and the <c>/link/token/create</c> <c>client_user_id</c> to be consistent. Personally identifiable information, such as an email address or phone number, should not be used in the <c>client_user_id</c>.</para>
	/// </summary>
	[JsonPropertyName("client_user_id")]
	public string ClientUserId { get; set; } = default!;

	/// <summary>
	/// <para>Business information provided in the verification request. Provide the business name and a complete US address, including a valid state or region and five-digit ZIP code. Also provide any of <c>tin</c>, <c>email_address</c>, <c>phone_number</c>, and <c>website</c> that the template marks as required. If a required field is missing, the request returns HTTP 400.</para>
	/// </summary>
	[JsonPropertyName("business")]
	public Entity.BusinessVerificationCreateRequestBusiness Business { get; set; } = default!;

	/// <summary>
	/// <para>An optional flag specifying how to handle attempts to create a Business Verification when one already exists for this client, <c>client_user_id</c>, and logical <c>template_id</c>, regardless of template version. Applies only to <c>/business_verification/create</c>.</para>
	/// <para>If true, return the existing Business Verification with HTTP 200, including its current results and originally applied template version. Schema-valid input differences are ignored; inputs are not updated and checks are not rerun. If the existing verification was started through a hosted Business Verification flow and hasn't been submitted yet, the request returns HTTP 400 even when <c>is_idempotent</c> is <c>true</c>.</para>
	/// <para>If omitted, null, or false, reject a duplicate create with HTTP 400. Setting this flag to false does not start a new verification attempt.</para>
	/// </summary>
	[JsonPropertyName("is_idempotent")]
	public bool? IsIdempotent { get; set; } = default!;

}
