namespace Going.Plaid.Webhook;

/// <summary>
/// <para>Fired when there has been a new user event. The webhook payload contains limited information about the event.</para>
/// </summary>
public record ProtectUserEventWebhook : WebhookBase
{
	/// <inheritdoc />
	[JsonPropertyName("webhook_type")]
	public override WebhookType WebhookType => WebhookType.Protect;

	/// <inheritdoc />
	[JsonPropertyName("webhook_code")]
	public override WebhookCode WebhookCode => WebhookCode.ProtectUserEvent;

	/// <summary>
	/// <para>The event ID of the user event that occurred.</para>
	/// </summary>
	[JsonPropertyName("event_id")]
	public string EventId { get; init; } = default!;

	/// <summary>
	/// <para>The type of user event that occurred. For Trust Index Link session models, use <c>PROTECT_RUN_FINISH</c> as the trigger to call <c>/protect/compute</c>. If transaction extraction is required, <c>PROTECT_RUN_FINISH</c> may arrive 30 seconds or more after Link completion. <c>LINK_COMPLETE</c> is deprecated and still delivered for eligible Link sessions. It signals that Link finished, but scoring inputs may still be pending. Do not use it as a scoring trigger.</para>
	/// </summary>
	[JsonPropertyName("event_type")]
	public string EventType { get; init; } = default!;

	/// <summary>
	/// <para>The timestamp of the event, in <a href="https://wikipedia.org/wiki/ISO_8601">ISO 8601</a> format, e.g. <c>"2017-09-14T14:42:19.350Z"</c></para>
	/// </summary>
	[JsonPropertyName("timestamp")]
	public DateTimeOffset Timestamp { get; init; } = default!;

	/// <summary>
	/// <para>The Plaid User ID.</para>
	/// </summary>
	[JsonPropertyName("user_id")]
	public string? UserId { get; init; } = default!;

	/// <summary>
	/// <para>The <c>client_user_id</c> provided by the client when the user was created via <c>/user/create</c> or Link.</para>
	/// </summary>
	[JsonPropertyName("client_user_id")]
	public string? ClientUserId { get; init; } = default!;

	/// <summary>
	/// <para>An identifier for the Link session this event occurred in</para>
	/// </summary>
	[JsonPropertyName("link_session_id")]
	public string? LinkSessionId { get; init; } = default!;

}
