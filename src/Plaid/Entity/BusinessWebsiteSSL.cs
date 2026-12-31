namespace Going.Plaid.Entity;

/// <summary>
/// <para>Whether the website's SSL certificate is reported as valid and active. <c>is_valid</c> uses <c>yes</c> for true, <c>no</c> for false, and <c>no_data</c> when a result is unavailable. SSL validity does not establish the business's legitimacy.</para>
/// </summary>
public record BusinessWebsiteSSL
{
	/// <summary>
	/// <para>Tri-state boolean status. <c>yes</c> means true, <c>no</c> means false, and <c>no_data</c> means the check could not determine a value.</para>
	/// </summary>
	[JsonPropertyName("is_valid")]
	public Entity.BusinessCheckBooleanStatus IsValid { get; init; } = default!;

}
