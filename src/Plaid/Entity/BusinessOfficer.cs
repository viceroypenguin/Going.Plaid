namespace Going.Plaid.Entity;

/// <summary>
/// <para>An officer of the business.</para>
/// </summary>
public class BusinessOfficer
{
	/// <summary>
	/// <para>The officer's full name. Must have at least one character and a maximum length of 500 characters.</para>
	/// </summary>
	[JsonPropertyName("name")]
	public string Name { get; set; } = default!;

}
