namespace Going.Plaid.Entity;

/// <summary>
/// <para>Inputs for link session Trust Index models.</para>
/// </summary>
public class ProtectLinkModelInputs
{
	/// <summary>
	/// <para>A unique identifier for the Link session, used to compute a Trust Index score and fraud attributes.</para>
	/// </summary>
	[JsonPropertyName("link_session_id")]
	public string LinkSessionId { get; set; } = default!;

	/// <summary>
	/// <para>Deprecated. For Trust Index Link session models, Plaid ignores this field.</para>
	/// </summary>
	[JsonPropertyName("require_extracted_data")]
	public bool? RequireExtractedData { get; set; } = default!;

}
