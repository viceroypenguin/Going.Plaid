namespace Going.Plaid.PaymentInitiation;

/// <summary>
/// <para>PaymentInitiationPaymentReverseRequest defines the request schema for <c>/payment_initiation/payment/reverse</c></para>
/// </summary>
public partial class PaymentInitiationPaymentReverseRequest : RequestBase
{
	/// <summary>
	/// <para>The ID of the payment to reverse</para>
	/// </summary>
	[JsonPropertyName("payment_id")]
	public string PaymentId { get; set; } = default!;

	/// <summary>
	/// <para>A random key provided by the client, per unique wallet transaction. Maximum of 128 characters.</para>
	/// <para>The API supports idempotency for safely retrying requests without accidentally performing the same operation twice. If a request to execute a wallet transaction fails due to a network connection error, then after a minimum delay of one minute, you can retry the request with the same idempotency key to guarantee that only a single wallet transaction is created. If the request was successfully processed, it will prevent any transaction that uses the same idempotency key, and was received within 48 hours of the first request, from being processed.</para>
	/// </summary>
	[JsonPropertyName("idempotency_key")]
	public string IdempotencyKey { get; set; } = default!;

	/// <summary>
	/// <para>A reference for the refund. This must be a string of 6 to 18 characters containing only letters, numbers, and spaces. The characters must not all be the same.</para>
	/// </summary>
	[JsonPropertyName("reference")]
	public string Reference { get; set; } = default!;

	/// <summary>
	/// <para>The amount and currency of a payment</para>
	/// </summary>
	[JsonPropertyName("amount")]
	public Entity.PaymentAmountToRefund? Amount { get; set; } = default!;

	/// <summary>
	/// <para>The counterparty's birthdate, in <a href="https://wikipedia.org/wiki/ISO_8601">ISO 8601</a> (YYYY-MM-DD) format.</para>
	/// </summary>
	[JsonPropertyName("counterparty_date_of_birth")]
	public DateOnly? CounterpartyDateOfBirth { get; set; } = default!;

	/// <summary>
	/// <para>The optional address of the payment recipient's bank account. Required by most institutions outside of the UK.</para>
	/// </summary>
	[JsonPropertyName("counterparty_address")]
	public Entity.PaymentInitiationAddress? CounterpartyAddress { get; set; } = default!;

}
