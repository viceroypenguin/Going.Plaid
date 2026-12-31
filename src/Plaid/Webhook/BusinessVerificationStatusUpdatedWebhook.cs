namespace Going.Plaid.Webhook;

/// <summary>
/// <para>Sent when the status of a business verification changes: when it moves to <c>pending_review</c> because watchlist screening hits need review, when it reaches a final status of <c>success</c> or <c>failed</c>, and if it returns to <c>active</c> after a review while other checks are still running. To subscribe, configure a webhook receiver in the <a href="https://dashboard.plaid.com/developers/webhooks">Plaid Dashboard</a> and select **Business verification status updated**.</para>
/// <para>Use the payload's <c>business_verification_id</c> to call <c>/business_verification/get</c> in the Plaid environment specified by <c>environment</c> and retrieve the current status and results. Plaid can send more than one webhook for a verification, and webhooks can arrive more than once or out of order, so always read the status from <c>/business_verification/get</c> rather than inferring it from the webhook. When the status is <c>pending_review</c>, the verification's <c>watchlist_screening</c> gives the screening's status and the <c>entity_watchlist_screening_id</c> to review.</para>
/// </summary>
public record BusinessVerificationStatusUpdatedWebhook : WebhookBase
{
	/// <inheritdoc />
	[JsonPropertyName("webhook_type")]
	public override WebhookType WebhookType => WebhookType.BusinessVerification;

	/// <inheritdoc />
	[JsonPropertyName("webhook_code")]
	public override WebhookCode WebhookCode => WebhookCode.StatusUpdated;

	/// <summary>
	/// <para>The ID of the associated Business Verification attempt.</para>
	/// </summary>
	[JsonPropertyName("business_verification_id")]
	public string BusinessVerificationId { get; init; } = default!;

}
