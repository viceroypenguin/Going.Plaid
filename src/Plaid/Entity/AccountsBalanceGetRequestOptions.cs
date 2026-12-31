namespace Going.Plaid.Entity;

/// <summary>
/// <para>Optional parameters to <c>/accounts/balance/get</c>.</para>
/// </summary>
public class AccountsBalanceGetRequestOptions
{
	/// <summary>
	/// <para>A list of <c>account_ids</c> to retrieve for the Item. The default value is <c>null</c>.</para>
	/// <para>Note: An error will be returned if a provided <c>account_id</c> is not associated with the Item.</para>
	/// </summary>
	[JsonPropertyName("account_ids")]
	public IReadOnlyList<string>? AccountIds { get; set; } = default!;

	/// <summary>
	/// <para>Timestamp in <a href="https://wikipedia.org/wiki/ISO_8601">ISO 8601</a> format (<c>YYYY-MM-DDTHH:mm:ssZ</c>) indicating the oldest acceptable balance when making a request to <c>/accounts/balance/get</c>.</para>
	/// <para>This field is necessary for some Items at <c>ins_128026</c> (Capital One) that have one or more non-depository accounts (such as a credit card), even if <c>account_ids</c> requests only depository accounts, as those Items do not provide real-time balance for non-depository accounts. Capital One Items that were created or went through update mode since May 18, 2026 provide real-time balance for all accounts and ignore this field. Customers who may have Capital One Items from before that date should always include this field when requesting balances for a Capital One Item with non-depository accounts. It is also necessary for all accounts when the institution is <c>ins_136439</c> (Apple Card), which provides only cached balances. In these cases, a value must be provided or an <c>INVALID_REQUEST</c> error with the code of <c>INVALID_FIELD</c> will be returned. For all other institutions, as well as for depository accounts at Capital One (including all checking and savings accounts) this field is ignored and real-time balance information will be fetched.</para>
	/// <para>If this field is not ignored, and no acceptable balance is available, an <c>INVALID_RESULT</c> error with the code <c>LAST_UPDATED_DATETIME_OUT_OF_RANGE</c> will be returned.</para>
	/// </summary>
	[JsonPropertyName("min_last_updated_datetime")]
	public DateTimeOffset? MinLastUpdatedDatetime { get; set; } = default!;

}
