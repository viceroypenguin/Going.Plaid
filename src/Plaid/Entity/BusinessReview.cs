namespace Going.Plaid.Entity;

/// <summary>
/// <para>A listing for the business on a review site, as the data provider found it.</para>
/// </summary>
public record BusinessReview
{
	/// <summary>
	/// <para>The review site the listing is on. <c>other</c> is a site not listed here.</para>
	/// </summary>
	[JsonPropertyName("source")]
	public Entity.BusinessReviewSource Source { get; init; } = default!;

	/// <summary>
	/// <para>The URL of the listing. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("url")]
	public string? Url { get; init; } = default!;

	/// <summary>
	/// <para>The data provider's confidence level, <c>high</c>, <c>medium</c>, or <c>low</c>. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("confidence")]
	public Entity.BusinessConfidence? Confidence { get; init; } = default!;

	/// <summary>
	/// <para>The business's rating on the review site, from 0 to 5. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("rating")]
	public decimal? Rating { get; init; } = default!;

	/// <summary>
	/// <para>The number of reviews the business has on the review site. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("review_count")]
	public int? ReviewCount { get; init; } = default!;

	/// <summary>
	/// <para>The data provider's summary of the reviews. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("summary")]
	public string? Summary { get; init; } = default!;

	/// <summary>
	/// <para>The phone number on the listing. <c>null</c> when the listing has no valid phone number.</para>
	/// </summary>
	[JsonPropertyName("listed_phone_number")]
	public Entity.BusinessReviewPhoneNumber? ListedPhoneNumber { get; init; } = default!;

	/// <summary>
	/// <para>The address on the listing. <c>null</c> when the listing has no address.</para>
	/// </summary>
	[JsonPropertyName("listed_address")]
	public Entity.BusinessReviewAddress? ListedAddress { get; init; } = default!;

	/// <summary>
	/// <para>The website on the listing, as written there, which may not be a full URL. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("listed_website")]
	public string? ListedWebsite { get; init; } = default!;

}
