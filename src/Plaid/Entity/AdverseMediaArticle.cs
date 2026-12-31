namespace Going.Plaid.Entity;

/// <summary>
/// <para>A news article that mentions the person or business matched by an adverse media hit.</para>
/// </summary>
public record AdverseMediaArticle
{
	/// <summary>
	/// <para>The article's URL.</para>
	/// </summary>
	[JsonPropertyName("url")]
	public string Url { get; init; } = default!;

	/// <summary>
	/// <para>The article's headline, or <c>null</c> when it is not available.</para>
	/// </summary>
	[JsonPropertyName("title")]
	public string? Title { get; init; } = default!;

	/// <summary>
	/// <para>When the article was published, as an ISO 8601 timestamp in UTC, or <c>null</c> when it is not available.</para>
	/// </summary>
	[JsonPropertyName("published_at")]
	public DateTimeOffset? PublishedAt { get; init; } = default!;

	/// <summary>
	/// <para>Excerpts of the article that mention the matched person or business. May be empty.</para>
	/// </summary>
	[JsonPropertyName("snippets")]
	public IReadOnlyList<string> Snippets { get; init; } = default!;

}
