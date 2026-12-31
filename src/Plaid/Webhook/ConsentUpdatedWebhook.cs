namespace Going.Plaid.Webhook;

/// <summary>
/// <para>Fired when the user changes the consent duration at their institution, and the change updates the Item's <c>consent_expiration_time</c>. The payload carries the new <c>consent_expiration_time</c> value. The <c>consent_expiration_time</c> can still be sourced from <c>/item/get</c>. <c>PENDING_DISCONNECT</c> will still be fired 7 days before the Item is scheduled to disconnect. Currently, it is fired only for Chase items.</para>
/// </summary>
public record ConsentUpdatedWebhook : WebhookBase
{
	/// <inheritdoc />
	[JsonPropertyName("webhook_type")]
	public override WebhookType WebhookType => WebhookType.Item;

	/// <inheritdoc />
	[JsonPropertyName("webhook_code")]
	public override WebhookCode WebhookCode => WebhookCode.ConsentUpdated;

	/// <summary>
	/// <para>The <c>item_id</c> of the Item associated with this webhook, warning, or error</para>
	/// </summary>
	[JsonPropertyName("item_id")]
	public string ItemId { get; init; } = default!;

	/// <summary>
	/// <para>The Plaid <c>user_id</c> of the User associated with this webhook, warning, or error.</para>
	/// </summary>
	[JsonPropertyName("user_id")]
	public string? UserId { get; init; } = default!;

	/// <summary>
	/// <para>The date and time at which the Item's access consent will expire, in <a href="https://wikipedia.org/wiki/ISO_8601">ISO 8601</a> format. <c>null</c> if the Item's consent no longer expires.</para>
	/// </summary>
	[JsonPropertyName("consent_expiration_time")]
	public DateTimeOffset? ConsentExpirationTime { get; init; } = default!;

}
