namespace Going.Plaid.Entity;

/// <summary>
/// <para>The business information that was used to perform the verification search</para>
/// </summary>
public record BusinessSearchTerms
{
	/// <summary>
	/// <para>The name of the business. Must have at least one character and a maximum length of 500 characters.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; } = default!;

	/// <summary>
	/// <para>Alternative business names that were submitted as search inputs.</para>
	/// </summary>
	[JsonPropertyName("alternative_names")]
	public IReadOnlyList<string> AlternativeNames { get; init; } = default!;

	/// <summary>
	/// <para>Physical address of a business. Used for response schemas.</para>
	/// </summary>
	[JsonPropertyName("address")]
	public Entity.ResponseBusinessAddress Address { get; init; } = default!;

	/// <summary>
	/// <para>An 'http' or 'https' URL (must begin with either of those).</para>
	/// </summary>
	[JsonPropertyName("website")]
	public string? Website { get; init; } = default!;

	/// <summary>
	/// <para>A phone number in E.164 format.</para>
	/// </summary>
	[JsonPropertyName("phone_number")]
	public string? PhoneNumber { get; init; } = default!;

	/// <summary>
	/// <para>A valid email address. Must not have leading or trailing spaces and address must be RFC compliant. For more information, see <a href="https://datatracker.ietf.org/doc/html/rfc3696">RFC 3696</a>.</para>
	/// </summary>
	[JsonPropertyName("email_address")]
	public string? EmailAddress { get; init; } = default!;

	/// <summary>
	/// <para>The TIN that was submitted, as 9 digits without a dash. <c>null</c> if no TIN was submitted.</para>
	/// </summary>
	[JsonPropertyName("tin")]
	public string? Tin { get; init; } = default!;

	/// <summary>
	/// <para>The officers that were submitted.</para>
	/// </summary>
	[JsonPropertyName("officers")]
	public IReadOnlyList<Entity.BusinessOfficer> Officers { get; init; } = default!;

}
