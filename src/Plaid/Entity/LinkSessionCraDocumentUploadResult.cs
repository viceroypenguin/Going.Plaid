namespace Going.Plaid.Entity;

/// <summary>
/// <para>Deprecated. The details of a document upload CRA session in Link. The CRA document upload flow was never released, so this field is always <c>null</c>.</para>
/// </summary>
public record LinkSessionCraDocumentUploadResult
{
	/// <summary>
	/// <para>The number of bank statements uploaded by the user.</para>
	/// </summary>
	[JsonPropertyName("num_bank_statements_uploaded")]
	public int NumBankStatementsUploaded { get; init; } = default!;

}
