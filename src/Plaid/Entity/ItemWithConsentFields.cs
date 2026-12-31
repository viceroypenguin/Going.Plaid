namespace Going.Plaid.Entity;

/// <summary>
/// <para>Metadata about the Item</para>
/// </summary>
public record ItemWithConsentFields
{
	/// <summary>
	/// <para>The Plaid Item ID. The <c>item_id</c> is always unique; linking the same account at the same institution twice will result in two Items with different <c>item_id</c> values. Like all Plaid identifiers, the <c>item_id</c> is case-sensitive.</para>
	/// </summary>
	[JsonPropertyName("item_id")]
	public string? ItemId { get; init; } = default!;

	/// <summary>
	/// <para>The Plaid Institution ID associated with the Item. Field is omitted for Items created without an institution connection, such as Items created via Same-Day Micro-deposits.</para>
	/// </summary>
	[JsonPropertyName("institution_id")]
	public string? InstitutionId { get; init; } = default!;

	/// <summary>
	/// <para>The name of the institution associated with the Item. Field is omitted for Items created without an institution connection, such as Items created via Same-Day Micro-deposits.</para>
	/// </summary>
	[JsonPropertyName("institution_name")]
	public string? InstitutionName { get; init; } = default!;

	/// <summary>
	/// <para>The URL registered to receive webhooks for the Item. Empty string if no webhook is set.</para>
	/// </summary>
	[JsonPropertyName("webhook")]
	public string? Webhook { get; init; } = default!;

	/// <summary>
	/// <para>The method used to populate Auth data for the Item. This field is only populated for Items that have had Auth numbers data set on at least one of their accounts, and will be omitted otherwise. For info about the various flows, see our <a href="https://plaid.com/docs/auth/coverage/">Auth coverage documentation</a>.</para>
	/// </summary>
	[JsonPropertyName("auth_method")]
	public Entity.ItemAuthMethod? AuthMethod { get; init; } = default!;

	/// <summary>
	/// <para>Errors are identified by <c>error_code</c> and categorized by <c>error_type</c>. Use these in preference to HTTP status codes to identify and handle specific errors. HTTP status codes are set and provide the broadest categorization of errors: 4xx codes are for developer- or user-related errors, and 5xx codes are for Plaid-related errors, and the status will be 2xx in non-error cases. An Item with a non-<c>null</c> error object will only be part of an API response when calling <c>/item/get</c> to view Item status. Otherwise, error fields will be <c>null</c> if no error has occurred; if an error has occurred, an error code will be returned instead.</para>
	/// </summary>
	[JsonPropertyName("error")]
	public Entity.PlaidError? Error { get; init; } = default!;

	/// <summary>
	/// <para>A list of products available for the Item that have not yet been accessed. The contents of this array will be mutually exclusive with <c>billed_products</c>.</para>
	/// </summary>
	[JsonPropertyName("available_products")]
	public IReadOnlyList<Entity.Products>? AvailableProducts { get; init; } = default!;

	/// <summary>
	/// <para>A list of products that have been billed for the Item. The contents of this array will be mutually exclusive with <c>available_products</c>. Note - <c>billed_products</c> is populated in all environments but only requests in Production are billed. Also note that products that are billed on a pay-per-call basis rather than a pay-per-Item basis, such as <c>balance</c>, will not appear here.</para>
	/// </summary>
	[JsonPropertyName("billed_products")]
	public IReadOnlyList<Entity.Products>? BilledProducts { get; init; } = default!;

	/// <summary>
	/// <para>A list of products added to the Item. In almost all cases, this will be the same as the <c>billed_products</c> field. For some products, it is possible for the product to be added to an Item but not yet billed (e.g. Assets, before <c>/asset_report/create</c> has been called, or Auth or Identity when added as Optional Products but before their endpoints have been called), in which case the product may appear in <c>products</c> but not in <c>billed_products</c>.</para>
	/// </summary>
	[JsonPropertyName("products")]
	public IReadOnlyList<Entity.Products>? Products { get; init; } = default!;

	/// <summary>
	/// <para>A list of products that the user has consented to for the Item via <a href="https://plaid.com/docs/link/data-transparency-messaging-migration-guide">Data Transparency Messaging</a>. This will consist of all products where both of the following are true: the user has consented to the required data scopes for that product and you have Production access for that product.</para>
	/// </summary>
	[JsonPropertyName("consented_products")]
	public IReadOnlyList<Entity.Products>? ConsentedProducts { get; init; } = default!;

	/// <summary>
	/// <para>The date and time at which the Item's access consent will expire, in <a href="https://wikipedia.org/wiki/ISO_8601">ISO 8601</a> format. If the Item does not have consent expiration scheduled, this field will be <c>null</c>. Currently, only institutions in Europe and a small number of institutions in the US have expiring consent. For a list of US institutions that currently expire consent, see the <a href="https://plaid.com/docs/link/oauth/#refreshing-item-consent">OAuth Guide</a>.</para>
	/// </summary>
	[JsonPropertyName("consent_expiration_time")]
	public DateTimeOffset? ConsentExpirationTime { get; init; } = default!;

	/// <summary>
	/// <para>Indicates whether an Item requires user interaction to be updated, which can be the case for Items with some forms of two-factor authentication.</para>
	/// </summary>
	[JsonPropertyName("update_type")]
	public Entity.ItemWithConsentFieldsUpdateTypeEnum? UpdateType { get; init; } = default!;

	/// <summary>
	/// <para>The <c>item_id</c> of the Item paired with this one. This is either the Item created alongside it when a single Link session used both Plaid Inc and Plaid Check products, or the Plaid Check Item created when Plaid Check products were added to an existing Plaid Inc Item through update mode (see <a href="https://plaid.com/docs/check/add-to-app/#using-plaid-check-products-alongside-plaid-products">Using Plaid Check products alongside Plaid products</a>). For a Plaid Inc Item, this is the paired Plaid Check Item, and the reverse for a Plaid Check Item. The field is omitted for Items that have no paired Item. It is also omitted if Plaid cannot look up the paired Item at request time, so do not treat its absence as proof that an Item is unpaired.</para>
	/// </summary>
	[JsonPropertyName("paired_item_id")]
	public string? PairedItemId { get; init; } = default!;

	/// <summary>
	/// <para>The date and time when the Item was created, in <a href="https://wikipedia.org/wiki/ISO_8601">ISO 8601</a> format. This field is omitted if your Plaid client is not enabled to receive the <c>consented_use_cases</c> and <c>consented_data_scopes</c> fields on <c>/item/get</c>.</para>
	/// </summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; } = default!;

	/// <summary>
	/// <para>A list of use cases that the user has consented to for the Item via <a href="https://plaid.com/docs/link/data-transparency-messaging-migration-guide">Data Transparency Messaging</a>.</para>
	/// <para>You can see the full list of use cases or update the list of use cases to request at any time via the Link Customization section of the <a href="https://dashboard.plaid.com/link/data-transparency-v5">Plaid Dashboard</a>.</para>
	/// </summary>
	[JsonPropertyName("consented_use_cases")]
	public IReadOnlyList<string>? ConsentedUseCases { get; init; } = default!;

	/// <summary>
	/// <para>A list of data scopes that the user has consented to for the Item via <a href="https://plaid.com/docs/link/data-transparency-messaging-migration-guide">Data Transparency Messaging</a>. These are based on the <c>consented_products</c>; see the <a href="https://plaid.com/docs/link/data-transparency-messaging-migration-guide/#data-scopes-by-product">full mapping</a> of data scopes and products.</para>
	/// </summary>
	[JsonPropertyName("consented_data_scopes")]
	public IReadOnlyList<Entity.ConsentedDataScope>? ConsentedDataScopes { get; init; } = default!;

}
