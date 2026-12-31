namespace Going.Plaid.BusinessVerification;

/// <summary>
/// <para>Request input for fetching a business verification</para>
/// </summary>
public partial class BusinessVerificationGetRequest : RequestBase
{
	/// <summary>
	/// <para>ID of the associated business verification. Returned as <c>id</c> by <c>/business_verification/create</c>; pass this value as <c>business_verification_id</c> to <c>/business_verification/get</c> to retrieve its current status and results.</para>
	/// </summary>
	[JsonPropertyName("business_verification_id")]
	public string BusinessVerificationId { get; set; } = default!;

}
