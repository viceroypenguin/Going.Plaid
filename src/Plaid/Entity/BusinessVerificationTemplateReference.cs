namespace Going.Plaid.Entity;

/// <summary>
/// <para>The resource ID and applied version number of the template configuring this Business Verification. Publishing a newer version does not change this reference.</para>
/// </summary>
public record BusinessVerificationTemplateReference
{
	/// <summary>
	/// <para>ID of the Business Verification template used to create this verification. Like all Plaid identifiers, this is case-sensitive.</para>
	/// </summary>
	[JsonPropertyName("id")]
	public string Id { get; init; } = default!;

	/// <summary>
	/// <para>The template version applied when this verification was created. Publishing a newer version does not change this value.</para>
	/// </summary>
	[JsonPropertyName("version")]
	public int Version { get; init; } = default!;

}
