namespace Going.Plaid.Credit;

/// <summary>
/// <para>CreditAuditCopyTokenUpdateRequest defines the request schema for <c>/credit/audit_copy_token/update</c></para>
/// </summary>
public partial class CreditAuditCopyTokenUpdateRequest : RequestBase
{
	/// <summary>
	/// <para>The <c>audit_copy_token</c> you would like to update.</para>
	/// </summary>
	[JsonPropertyName("audit_copy_token")]
	public string AuditCopyToken { get; set; } = default!;

	/// <summary>
	/// <para>Asset Report tokens used to update the specified Audit Copy Token. You can provide at most one standard (VOA) Asset Report token and one VOE Asset Report token.</para>
	/// </summary>
	[JsonPropertyName("report_tokens")]
	public IReadOnlyList<string> ReportTokens { get; set; } = default!;

}
