namespace Going.Plaid.Entity;

/// <summary>
/// <para>The payee to check. <c>holder_category</c> is required when <c>numbers.bacs</c> is set.</para>
/// </summary>
public class WalletPayeeVerificationCreateCounterparty
{
	/// <summary>
	/// <para>The name of the payee</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string Name { get; set; } = default!;

	/// <summary>
	/// <para>Whether the counterparty is a personal or a business account holder. Payee verification schemes match a different set of identifiers for a natural person and a legal entity.</para>
	/// </summary>
	[JsonPropertyName("holder_category")]
	public Entity.WalletTransactionCounterpartyHolderCategory? HolderCategory { get; set; } = default!;

	/// <summary>
	/// <para>The counterparty's bank account numbers. Exactly one of IBAN or Bacs data is required.</para>
	/// </summary>
	[JsonPropertyName("numbers")]
	public Entity.WalletTransactionCounterpartyNumbers Numbers { get; set; } = default!;

}
