namespace Going.Plaid.Entity;

/// <summary>
/// <para>Information about a Protect event including Trust Index score and fraud attributes.</para>
/// </summary>
public record IDVProtectEvent
{
	/// <summary>
	/// <para>The event ID.</para>
	/// </summary>
	[JsonPropertyName("event_id")]
	public string EventId { get; init; } = default!;

	/// <summary>
	/// <para>The timestamp of the event, in <a href="https://wikipedia.org/wiki/ISO_8601">ISO 8601</a> format, e.g. <c>"2017-09-14T14:42:19.350Z"</c></para>
	/// </summary>
	[JsonPropertyName("timestamp")]
	public DateTimeOffset Timestamp { get; init; } = default!;

	/// <summary>
	/// <para>Represents a calculated Trust Index Score.</para>
	/// </summary>
	[JsonPropertyName("trust_index")]
	public Entity.TrustIndex? TrustIndex { get; init; } = default!;

	/// <summary>
	/// <para>Event fraud attributes as an arbitrary set of key-value pairs. The set of attributes returned varies by model.</para>
	/// </summary>
	[JsonPropertyName("fraud_attributes")]
	public IReadOnlyDictionary<string, Entity.IDVProtectEventFraudAttributesObject>? FraudAttributes { get; init; } = default!;

}
