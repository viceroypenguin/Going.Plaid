namespace Going.Plaid.Entity;

/// <summary>
/// <para>Deprecated. Configured Modular Link, which is no longer supported.</para>
/// </summary>
public class LinkTokenEUConfig
{
	/// <summary>
	/// <para>Deprecated. Opened Link in Modular Link mode, without an initial UI. Modular Link is no longer supported.</para>
	/// </summary>
	[JsonPropertyName("headless")]
	[Obsolete]
	public bool? Headless { get; set; } = default!;

}
