namespace Going.Plaid.Entity;

/// <summary>
/// <para>A set of fields describing the balance for an account, including margin loan information for investment accounts.</para>
/// </summary>
public record InvestmentAccountBalance
{
	/// <summary>
	/// <para>The amount of funds available to be withdrawn from the account, as determined by the financial institution. If an institution reports only one balance, Plaid may return that value as both <c>available</c> and <c>current</c>.</para>
	/// <para>For <c>credit</c>-type accounts, the <c>available</c> balance typically equals the <c>limit</c> less the <c>current</c> balance, less any pending outflows plus any pending inflows.</para>
	/// <para>For <c>depository</c>-type accounts, the <c>available</c> balance typically equals the <c>current</c> balance less any pending outflows plus any pending inflows. For <c>depository</c>-type accounts, the <c>available</c> balance does not include the overdraft limit.</para>
	/// <para>For <c>investment</c>-type accounts (or <c>brokerage</c>-type accounts for API versions 2018-05-22 and earlier), the <c>available</c> balance is the total cash available to withdraw as presented by the institution.</para>
	/// <para>Note that not all institutions calculate the <c>available</c>  balance. In the event that <c>available</c> balance is unavailable, Plaid will return an <c>available</c> balance value of <c>null</c>.</para>
	/// <para>Available balance may be cached and is not guaranteed to be up-to-date in real-time unless the value was returned by <c>/accounts/balance/get</c>, or by <c>/signal/evaluate</c> with a Balance-only ruleset.</para>
	/// <para>If <c>current</c> is <c>null</c> this field is guaranteed not to be <c>null</c>, unless you have opted into enabling <a href="https://plaid.com/docs/auth/#enabling-limited-purpose-checking-accounts">limited-purpose checking accounts</a>, which always have <c>null</c> values for both <c>available</c> and <c>current</c> balance.</para>
	/// </summary>
	[JsonPropertyName("available")]
	public decimal? Available { get; init; } = default!;

	/// <summary>
	/// <para>The total amount of funds in or owed by the account. If an institution reports only one balance, Plaid may return that value as both <c>available</c> and <c>current</c>.</para>
	/// <para>For <c>credit</c>-type accounts, a positive balance indicates the amount owed; a negative amount indicates the lender owing the account holder.</para>
	/// <para>For <c>loan</c>-type accounts, the current balance is the principal remaining on the loan, except in the case of student loan accounts at Sallie Mae (<c>ins_116944</c>). For Sallie Mae student loans, the account's balance includes both principal and any outstanding interest. Similar to <c>credit</c>-type accounts, a positive balance is typically expected, while a negative amount indicates the lender owing the account holder.</para>
	/// <para>For <c>investment</c>-type accounts (or <c>brokerage</c>-type accounts for API versions 2018-05-22 and earlier), the current balance is the total value of assets as presented by the institution.</para>
	/// <para>Note that balance information may be cached unless the value was returned by <c>/accounts/balance/get</c> or by <c>/signal/evaluate</c> with a Balance-only ruleset; if the Item is enabled for Transactions, the balance will be at least as recent as the most recent Transaction update. If you require real-time balance information, use the <c>available</c> balance as provided by <c>/accounts/balance/get</c> or <c>/signal/evaluate</c> called with a Balance-only <c>ruleset_key</c>.</para>
	/// <para>When returned by <c>/accounts/balance/get</c>, this field may be <c>null</c>. When this happens, <c>available</c> is guaranteed not to be <c>null</c>, unless you have opted into enabling <a href="https://plaid.com/docs/auth/#enabling-limited-purpose-checking-accounts">limited-purpose checking accounts</a>, which always have <c>null</c> values for both <c>available</c> and <c>current</c> balance.</para>
	/// </summary>
	[JsonPropertyName("current")]
	public decimal? Current { get; init; } = default!;

	/// <summary>
	/// <para>For <c>credit</c>-type accounts, this represents the credit limit.</para>
	/// <para>For <c>depository</c>-type accounts, this represents the pre-arranged overdraft limit, which is common for current (checking) accounts in Europe.</para>
	/// <para>In North America, this field is typically only available for <c>credit</c>-type accounts.</para>
	/// </summary>
	[JsonPropertyName("limit")]
	public decimal? Limit { get; init; } = default!;

	/// <summary>
	/// <para>The ISO-4217 currency code of the balance. Always null if <c>unofficial_currency_code</c> is non-null.</para>
	/// </summary>
	[JsonPropertyName("iso_currency_code")]
	public string? IsoCurrencyCode { get; init; } = default!;

	/// <summary>
	/// <para>The unofficial currency code associated with the balance. Always null if <c>iso_currency_code</c> is non-null. Unofficial currency codes are used for currencies that do not have official ISO currency codes, such as cryptocurrencies and the currencies of certain countries.</para>
	/// <para>See the <a href="https://plaid.com/docs/api/accounts#currency-code-schema">currency code schema</a> for a full listing of supported <c>unofficial_currency_code</c>s.</para>
	/// </summary>
	[JsonPropertyName("unofficial_currency_code")]
	public string? UnofficialCurrencyCode { get; init; } = default!;

	/// <summary>
	/// <para>Timestamp in <a href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</a> format (<c>YYYY-MM-DDTHH:mm:ssZ</c>) indicating the last time the balance was updated.</para>
	/// <para>This field is returned only when the institution is <c>ins_136439</c> (Apple Card).</para>
	/// </summary>
	[JsonPropertyName("last_updated_datetime")]
	public DateTimeOffset? LastUpdatedDatetime { get; init; } = default!;

	/// <summary>
	/// <para>The total amount of borrowed funds in the account, as determined by the financial institution.</para>
	/// <para>For investment-type accounts, the margin balance is the total value of borrowed assets in the account, as presented by the institution.</para>
	/// <para>This is commonly referred to as margin or a loan.</para>
	/// </summary>
	[JsonPropertyName("margin_loan_amount")]
	public decimal? MarginLoanAmount { get; init; } = default!;

}
