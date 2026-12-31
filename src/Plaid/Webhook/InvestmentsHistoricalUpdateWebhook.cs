namespace Going.Plaid.Webhook;

/// <summary>
/// <para>Fired when an Item's historical investment transaction pull is completed and Plaid has prepared as much historical investment transaction data as possible for the Item. Once this webhook has been fired, the Item's full investment transaction history can be fetched using <c>/investments/transactions/get</c>.</para>
/// <para>This webhook will be fired even if no new investment transactions were found. If the historical pull is completed before <c>/item/public_token/exchange</c> is called, the webhook will be fired after the token exchange. A <c>HOLDINGS: DEFAULT_UPDATE</c> webhook may also be fired if holdings changed.</para>
/// <para>For details on when Plaid pulls investment transaction history asynchronously, see <a href="https://plaid.com/docs/investments/#investments-transactions-initialization-behavior">Investments transactions initialization behavior</a>.</para>
/// </summary>
public record InvestmentsHistoricalUpdateWebhook : WebhookBase
{
	/// <inheritdoc />
	[JsonPropertyName("webhook_type")]
	public override WebhookType WebhookType => WebhookType.InvestmentsTransactions;

	/// <inheritdoc />
	[JsonPropertyName("webhook_code")]
	public override WebhookCode WebhookCode => WebhookCode.HistoricalUpdate;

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
	/// <para>Errors are identified by <c>error_code</c> and categorized by <c>error_type</c>. Use these in preference to HTTP status codes to identify and handle specific errors. HTTP status codes are set and provide the broadest categorization of errors: 4xx codes are for developer- or user-related errors, and 5xx codes are for Plaid-related errors, and the status will be 2xx in non-error cases. An Item with a non-<c>null</c> error object will only be part of an API response when calling <c>/item/get</c> to view Item status. Otherwise, error fields will be <c>null</c> if no error has occurred; if an error has occurred, an error code will be returned instead.</para>
	/// </summary>
	[JsonPropertyName("error")]
	public Entity.PlaidError? Error { get; init; } = default!;

	/// <summary>
	/// <para>The number of new transactions reported since the last time this webhook was fired.</para>
	/// </summary>
	[JsonPropertyName("new_investments_transactions")]
	public decimal NewInvestmentsTransactions { get; init; } = default!;

	/// <summary>
	/// <para>The number of cancelled transactions reported since the last time this webhook was fired.</para>
	/// </summary>
	[JsonPropertyName("cancelled_investments_transactions")]
	public decimal CancelledInvestmentsTransactions { get; init; } = default!;

}
