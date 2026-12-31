namespace Going.Plaid.Entity;

/// <summary>
/// <para>A registration of the business with a US state, as the data provider reported it. <c>issue_date</c>, <c>inactive_date</c>, and <c>dissolution_date</c> are each <c>null</c> when not available.</para>
/// </summary>
public record BusinessRegistration
{
	/// <summary>
	/// <para>The business name on the registration. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; } = default!;

	/// <summary>
	/// <para>The file number the state assigned to the registration. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("file_number")]
	public string? FileNumber { get; init; } = default!;

	/// <summary>
	/// <para>The US state of the registration, as a subdivision code such as <c>IN</c>. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("jurisdiction")]
	public string? Jurisdiction { get; init; } = default!;

	/// <summary>
	/// <para>Whether the registration is <c>domestic</c>, in the state where the business was first registered, or <c>foreign</c>, in another state where it registered to operate. <c>unknown</c> means the data provider could not tell. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("type")]
	public Entity.BusinessRegistrationType? Type { get; init; } = default!;

	/// <summary>
	/// <para>Whether the registration is <c>active</c> or <c>inactive</c>, as the data provider normalized the state's standing. <c>unknown</c> means the provider could not tell. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("status")]
	public Entity.BusinessRegistrationStatus? Status { get; init; } = default!;

	/// <summary>
	/// <para>The registration's standing in the state's own words, such as <c>In Good Standing</c>. The wording varies by state; read <c>status</c> for a normalized value. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("standing")]
	public string? Standing { get; init; } = default!;

	/// <summary>
	/// <para>A date in the format YYYY-MM-DD (RFC 3339 Section 5.6).</para>
	/// </summary>
	[JsonPropertyName("issue_date")]
	public DateOnly? IssueDate { get; init; } = default!;

	/// <summary>
	/// <para>A date in the format YYYY-MM-DD (RFC 3339 Section 5.6).</para>
	/// </summary>
	[JsonPropertyName("inactive_date")]
	public DateOnly? InactiveDate { get; init; } = default!;

	/// <summary>
	/// <para>A date in the format YYYY-MM-DD (RFC 3339 Section 5.6).</para>
	/// </summary>
	[JsonPropertyName("dissolution_date")]
	public DateOnly? DissolutionDate { get; init; } = default!;

	/// <summary>
	/// <para>An address the data provider listed on a registration, for the registration itself or for its registered agent. <c>null</c> when the provider listed none. The provider returns a single street line, so <c>street2</c> is always <c>null</c>. <c>country</c> is always <c>US</c>.</para>
	/// </summary>
	[JsonPropertyName("address")]
	public Entity.BusinessRegistrationAddressNullable? Address { get; init; } = default!;

	/// <summary>
	/// <para>The registered agent the data provider listed on the registration. <c>null</c> when the provider listed none.</para>
	/// </summary>
	[JsonPropertyName("registered_agent")]
	public Entity.BusinessRegisteredAgent? RegisteredAgent { get; init; } = default!;

	/// <summary>
	/// <para>The officers listed on the registration.</para>
	/// </summary>
	[JsonPropertyName("officers")]
	public IReadOnlyList<Entity.BusinessRegistrationOfficer> Officers { get; init; } = default!;

}
