namespace Going.Plaid.Protect;

/// <summary>
/// <para>Response object for /protect/event/send</para>
/// </summary>
public record ProtectEventSendResponse : ResponseBase
{
	/// <summary>
	/// <para>The id of the recorded event.</para>
	/// </summary>
	[JsonPropertyName("event_id")]
	public string EventId { get; init; } = default!;

	/// <summary>
	/// <para>Represents a calculated Trust Index Score.</para>
	/// </summary>
	[JsonPropertyName("trust_index")]
	public Entity.TrustIndex? TrustIndex { get; init; } = default!;

	/// <summary>
	/// <para>Event fraud attributes as an arbitrary set of key-value pairs. The set of attributes returned varies by model.</para>
	/// </summary>
	[JsonPropertyName("fraud_attributes")]
	public IReadOnlyDictionary<string, Entity.ProtectEventSendResponseFraudAttributesObject>? FraudAttributes { get; init; } = default!;

}
