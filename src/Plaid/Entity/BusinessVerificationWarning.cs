namespace Going.Plaid.Entity;

/// <summary>
/// <para>A warning about unavailable or incomplete verification data.</para>
/// </summary>
public record BusinessVerificationWarning
{
	/// <summary>
	/// <para>The type of warning.</para>
	/// </summary>
	[JsonPropertyName("warning_code")]
	public Entity.BusinessVerificationWarningCode WarningCode { get; init; } = default!;

}
