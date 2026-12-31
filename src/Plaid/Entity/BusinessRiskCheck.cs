namespace Going.Plaid.Entity;

/// <summary>
/// <para>Results from the business risk assessment check. Returned from creation. <c>score</c> is <c>null</c> until the check finishes (<c>status</c> is <c>waiting_for_prerequisite</c> or <c>active</c>), and for a sole proprietor, where the check doesn't apply (<c>status</c> is <c>not_applicable</c>). Missing risk evidence isn't treated as a failure, so when neither the business search nor website analysis returned risk evidence, <c>status</c> is <c>success</c> and <c>score</c> is <c>null</c>.</para>
/// </summary>
public record BusinessRiskCheck
{
	/// <summary>
	/// <para>Status of the business risk assessment check. The overall verification can fail even when this check reports <c>success</c>.</para>
	/// </summary>
	[JsonPropertyName("status")]
	public Entity.BusinessVerificationStatus Status { get; init; } = default!;

	/// <summary>
	/// <para>Business risk score from 0 to 100. Higher scores indicate lower assessed risk. The score is the one behind <c>status</c>: the website risk score when the website risk rating alone failed the check or the business search found no business, a combined score when the business search and website risk scores were weighed together, and otherwise the business search risk score. Interpret the score with the check status and field-level results; it is not a percentage probability. Use <c>status</c> to determine the check outcome. <c>null</c> means unavailable, not zero: the check hasn't finished or doesn't apply, or neither the business search nor website analysis returned risk evidence.</para>
	/// </summary>
	[JsonPropertyName("score")]
	public int? Score { get; init; } = default!;

}
