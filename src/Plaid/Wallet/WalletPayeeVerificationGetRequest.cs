namespace Going.Plaid.Wallet;

/// <summary>
/// <para>WalletPayeeVerificationGetRequest defines the request schema for <c>/wallet/payee/verification/get</c></para>
/// </summary>
public partial class WalletPayeeVerificationGetRequest : RequestBase
{
	/// <summary>
	/// <para>The ID of the payee verification, as returned by <c>/wallet/payee/verification/create</c></para>
	/// </summary>
	[JsonPropertyName("payee_verification_id")]
	public string PayeeVerificationId { get; set; } = default!;

}
