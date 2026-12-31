namespace Going.Plaid.Entity;

/// <summary>
/// <para>The risk types and news coverage behind an adverse media hit. Present only on hits whose <c>list_code</c> is <c>ADVERSE_MEDIA</c>. Unlike other hits, an adverse media hit's risk types and articles can change after it is confirmed or dismissed, as the news coverage behind it changes. When a reviewed hit gains an article, it goes back to <c>pending_review</c>, and its screening returns to <c>pending_review</c> unless the screening was rejected.</para>
/// </summary>
public record ScreeningHitAdverseMedia
{
	/// <summary>
	/// <para>The adverse media risk types the hit's coverage falls under.</para>
	/// </summary>
	[JsonPropertyName("risk_types")]
	public IReadOnlyList<Entity.AdverseMediaRiskType> RiskTypes { get; init; } = default!;

	/// <summary>
	/// <para>Up to 200 of the hit's articles, newest first. Articles without a publication date come last. Articles with the same URL are combined into one. When <c>article_count</c> is more than 200, only the first 200 in this order are returned.</para>
	/// </summary>
	[JsonPropertyName("articles")]
	public IReadOnlyList<Entity.AdverseMediaArticle> Articles { get; init; } = default!;

	/// <summary>
	/// <para>The total number of articles about the match that Plaid holds for the hit, including any not returned in <c>articles</c>. A hit holds at most the 2,000 newest articles. When newer articles push it past 2,000, the oldest are dropped.</para>
	/// </summary>
	[JsonPropertyName("article_count")]
	public int ArticleCount { get; init; } = default!;

}
