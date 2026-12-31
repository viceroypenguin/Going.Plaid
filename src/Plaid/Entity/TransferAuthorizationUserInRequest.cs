namespace Going.Plaid.Entity;

/// <summary>
/// <para>The legal name and other information for the account holder.  If the account has multiple account holders, provide the information for the account holder on whose behalf the authorization is being requested. The <c>user.legal_name</c> field is required. Other fields are optional (for <c>rfp</c> transfers, <c>address</c> is required, including <c>street</c>, <c>city</c>, <c>region</c>, <c>postal_code</c>, and <c>country</c>), but if provided, they must be validly formatted and may be used in Plaid's risk evaluation.</para>
/// </summary>
public class TransferAuthorizationUserInRequest
{
	/// <summary>
	/// <para>The user's legal name. If the user is a business, provide the business name.</para>
	/// </summary>
	[JsonPropertyName("legal_name")]
	public string LegalName { get; set; } = default!;

	/// <summary>
	/// <para>The user's phone number.</para>
	/// </summary>
	[JsonPropertyName("phone_number")]
	public string? PhoneNumber { get; set; } = default!;

	/// <summary>
	/// <para>The user's email address.</para>
	/// </summary>
	[JsonPropertyName("email_address")]
	public string? EmailAddress { get; set; } = default!;

	/// <summary>
	/// <para>The address associated with the account holder.</para>
	/// </summary>
	[JsonPropertyName("address")]
	public Entity.TransferUserAddressInRequest? Address { get; set; } = default!;

}
