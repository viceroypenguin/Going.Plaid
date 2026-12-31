namespace Going.Plaid.Entity;

/// <summary>
/// <para>Business information provided in the verification request. Provide the business name and a complete US address, including a valid state or region and five-digit ZIP code. Also provide any of <c>tin</c>, <c>email_address</c>, <c>phone_number</c>, and <c>website</c> that the template marks as required. If a required field is missing, the request returns HTTP 400.</para>
/// </summary>
public class BusinessVerificationCreateRequestBusiness
{
	/// <summary>
	/// <para>The name of the business. Must have at least one character and a maximum length of 500 characters.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string Name { get; set; } = default!;

	/// <summary>
	/// <para>The name of the business. Must have at least one character and a maximum length of 500 characters.</para>
	/// </summary>
	[JsonPropertyName("alternative_name")]
	public string? AlternativeName { get; set; } = default!;

	/// <summary>
	/// <para>Physical address of a business. Used for input requests.</para>
	/// </summary>
	[JsonPropertyName("address")]
	public Entity.RequestBusinessAddress Address { get; set; } = default!;

	/// <summary>
	/// <para>An 'http' or 'https' URL (must begin with either of those).</para>
	/// </summary>
	[JsonPropertyName("website")]
	public string? Website { get; set; } = default!;

	/// <summary>
	/// <para>A phone number in E.164 format.</para>
	/// </summary>
	[JsonPropertyName("phone_number")]
	public string? PhoneNumber { get; set; } = default!;

	/// <summary>
	/// <para>A valid email address. Must not have leading or trailing spaces and address must be RFC compliant. For more information, see <a href="https://datatracker.ietf.org/doc/html/rfc3696">RFC 3696</a>.</para>
	/// </summary>
	[JsonPropertyName("email_address")]
	public string? EmailAddress { get; set; } = default!;

	/// <summary>
	/// <para>The business's Taxpayer Identification Number (TIN), used with the business name to check IRS records. Provide 9 digits. An Employer Identification Number (EIN) may include a dash after the first two digits, such as <c>12-3456789</c>.</para>
	/// </summary>
	[JsonPropertyName("tin")]
	public string? Tin { get; set; } = default!;

	/// <summary>
	/// <para>Officers of the business, used to match the submitted names against officer and registered-agent records for the business. Submit at most 10 officers. A single summary is returned for all submitted officer names; individual-officer match results are not returned.</para>
	/// </summary>
	[JsonPropertyName("officers")]
	public IReadOnlyList<Entity.BusinessOfficer>? Officers { get; set; } = default!;

}
