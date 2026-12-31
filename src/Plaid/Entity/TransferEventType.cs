namespace Going.Plaid.Entity;

/// <summary>
/// <para>The type of event that this transfer represents. Event types with prefix <c>sweep</c> represent events for Plaid Ledger sweeps.</para>
/// </summary>
public enum TransferEventType
{
	/// <summary>
	/// <para>A new transfer was created; it is in the pending state.</para>
	/// </summary>
	[EnumMember(Value = "pending")]
	Pending,

	/// <summary>
	/// <para>The transfer was cancelled by the client.</para>
	/// </summary>
	[EnumMember(Value = "cancelled")]
	Cancelled,

	/// <summary>
	/// <para>The transfer failed, no funds were moved.</para>
	/// </summary>
	[EnumMember(Value = "failed")]
	Failed,

	/// <summary>
	/// <para>The transfer has been successfully submitted to the payment network.</para>
	/// </summary>
	[EnumMember(Value = "posted")]
	Posted,

	/// <summary>
	/// <para>The transfer has been successfully completed by the payment network.</para>
	/// </summary>
	[EnumMember(Value = "settled")]
	Settled,

	/// <summary>
	/// <para>Funds from the transfer have been released from hold and applied to the ledger's available balance. (Only applicable to ACH debits.)</para>
	/// </summary>
	[EnumMember(Value = "funds_available")]
	FundsAvailable,

	/// <summary>
	/// <para>The transfer has been fully guaranteed by Plaid.</para>
	/// </summary>
	[EnumMember(Value = "guaranteed")]
	Guaranteed,

	/// <summary>
	/// <para>A posted transfer was returned.</para>
	/// </summary>
	[EnumMember(Value = "returned")]
	Returned,

	/// <summary>
	/// <para>An adjustment was made to the transfer due to rare activity, such as a dishonor. Refer to <c>event_amount</c> for the amount adjusted: a positive amount means funds are credited to the ledger, and a negative amount means funds are debited from the ledger. <c>failure_reason.description</c> describes the reason for the adjustment.</para>
	/// </summary>
	[EnumMember(Value = "adjustment")]
	Adjustment,

	/// <summary>
	/// <para>Plaid reimbursed the client for the loss on a returned guaranteed transfer. The <c>event_amount</c> is the reimbursed amount.</para>
	/// </summary>
	[EnumMember(Value = "guarantee_reimbursed")]
	GuaranteeReimbursed,

	/// <summary>
	/// <para>The client reported recovering the loss on a returned transfer, and Plaid debited the recovered amount from the client's ledger. The <c>event_amount</c> is the recovered amount.</para>
	/// </summary>
	[EnumMember(Value = "client_return_recovered")]
	ClientReturnRecovered,

	/// <summary>
	/// <para>Plaid recovered the loss on a returned transfer by successfully reinitiating it. The <c>event_amount</c> is the original transfer amount. Plaid credits the client's ledger with the total of the recoveries the client had reported. Client should stop their return recovery effort.</para>
	/// </summary>
	[EnumMember(Value = "plaid_return_recovered")]
	PlaidReturnRecovered,

	/// <summary>
	/// <para>The transfer was swept to / from the sweep account.</para>
	/// </summary>
	[EnumMember(Value = "swept")]
	Swept,

	/// <summary>
	/// <para>Credits are available to be withdrawn or debits have been deducted from the customer's business checking account.</para>
	/// </summary>
	[EnumMember(Value = "swept_settled")]
	SweptSettled,

	/// <summary>
	/// <para>Due to the transfer being returned, funds were pulled from or pushed back to the sweep account.</para>
	/// </summary>
	[EnumMember(Value = "return_swept")]
	ReturnSwept,

	/// <summary>
	/// <para>A new ledger sweep was created; it is in the pending state.</para>
	/// </summary>
	[EnumMember(Value = "sweep.pending")]
	SweepPending,

	/// <summary>
	/// <para>The ledger sweep has been successfully submitted to the payment network.</para>
	/// </summary>
	[EnumMember(Value = "sweep.posted")]
	SweepPosted,

	/// <summary>
	/// <para>The transaction has settled in the funding account. This means that funds withdrawn from Plaid Ledger balance have reached the funding account, or funds to be deposited into the Plaid Ledger Balance have been pulled, and the hold period has begun.</para>
	/// </summary>
	[EnumMember(Value = "sweep.settled")]
	SweepSettled,

	/// <summary>
	/// <para>A posted ledger sweep was returned.</para>
	/// </summary>
	[EnumMember(Value = "sweep.returned")]
	SweepReturned,

	/// <summary>
	/// <para>The ledger sweep failed, no funds were moved.</para>
	/// </summary>
	[EnumMember(Value = "sweep.failed")]
	SweepFailed,

	/// <summary>
	/// <para>Funds from the ledger sweep have been released from hold and applied to the ledger's available balance. This is only applicable to debits.</para>
	/// </summary>
	[EnumMember(Value = "sweep.funds_available")]
	SweepFundsAvailable,

	/// <summary>
	/// <para>A new refund was created; it is in the pending state.</para>
	/// </summary>
	[EnumMember(Value = "refund.pending")]
	RefundPending,

	/// <summary>
	/// <para>The refund was cancelled.</para>
	/// </summary>
	[EnumMember(Value = "refund.cancelled")]
	RefundCancelled,

	/// <summary>
	/// <para>The refund failed, no funds were moved.</para>
	/// </summary>
	[EnumMember(Value = "refund.failed")]
	RefundFailed,

	/// <summary>
	/// <para>The refund has been successfully submitted to the payment network.</para>
	/// </summary>
	[EnumMember(Value = "refund.posted")]
	RefundPosted,

	/// <summary>
	/// <para>The refund transaction has settled in the Plaid linked account.</para>
	/// </summary>
	[EnumMember(Value = "refund.settled")]
	RefundSettled,

	/// <summary>
	/// <para>A posted refund was returned.</para>
	/// </summary>
	[EnumMember(Value = "refund.returned")]
	RefundReturned,

	/// <summary>
	/// <para>The refund was swept from the sweep account.</para>
	/// </summary>
	[EnumMember(Value = "refund.swept")]
	RefundSwept,

	/// <summary>
	/// <para>Due to the refund being returned, funds were pushed back to the sweep account.</para>
	/// </summary>
	[EnumMember(Value = "refund.return_swept")]
	RefundReturnSwept,

	/// <summary>
	/// <para>Catch-all for unknown values returned by Plaid. If you encounter this, please check if there is a later version of the Going.Plaid library.</para>
	/// </summary>
	[EnumMember(Value = "undefined")]
	Undefined,

}
