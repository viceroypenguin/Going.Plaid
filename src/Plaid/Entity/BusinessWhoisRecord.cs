namespace Going.Plaid.Entity;

/// <summary>
/// <para>Domain registration information for the business website. <c>domain_created_at</c> is when the domain was first registered, <c>domain_updated_at</c> is when the registration record was last updated, and <c>domain_expires_at</c> is its expiration date. These dates describe the domain's history.</para>
/// </summary>
public record BusinessWhoisRecord
{
	/// <summary>
	/// <para>An ISO8601 formatted timestamp.</para>
	/// </summary>
	[JsonPropertyName("domain_created_at")]
	public DateTimeOffset? DomainCreatedAt { get; init; } = default!;

	/// <summary>
	/// <para>An ISO8601 formatted timestamp.</para>
	/// </summary>
	[JsonPropertyName("domain_updated_at")]
	public DateTimeOffset? DomainUpdatedAt { get; init; } = default!;

	/// <summary>
	/// <para>An ISO8601 formatted timestamp.</para>
	/// </summary>
	[JsonPropertyName("domain_expires_at")]
	public DateTimeOffset? DomainExpiresAt { get; init; } = default!;

	/// <summary>
	/// <para>Domain registrar.</para>
	/// </summary>
	[JsonPropertyName("registrar")]
	public string? Registrar { get; init; } = default!;

}
