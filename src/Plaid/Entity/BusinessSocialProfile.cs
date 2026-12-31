namespace Going.Plaid.Entity;

/// <summary>
/// <para>A social media profile the data provider found for the business.</para>
/// </summary>
public record BusinessSocialProfile
{
	/// <summary>
	/// <para>The platform the profile is on. <c>linkedin_personal</c> is a personal LinkedIn profile and <c>linkedin_company</c> is a LinkedIn company page. <c>x</c> includes profiles on twitter.com.</para>
	/// </summary>
	[JsonPropertyName("platform")]
	public Entity.BusinessSocialPlatform Platform { get; init; } = default!;

	/// <summary>
	/// <para>The URL of the profile. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("url")]
	public string? Url { get; init; } = default!;

	/// <summary>
	/// <para>The profile's username on the platform. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("username")]
	public string? Username { get; init; } = default!;

	/// <summary>
	/// <para>The data provider's confidence level, <c>high</c>, <c>medium</c>, or <c>low</c>. <c>null</c> when not available.</para>
	/// </summary>
	[JsonPropertyName("confidence")]
	public Entity.BusinessConfidence? Confidence { get; init; } = default!;

}
