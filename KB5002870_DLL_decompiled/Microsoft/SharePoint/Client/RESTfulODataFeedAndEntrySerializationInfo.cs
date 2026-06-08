namespace Microsoft.SharePoint.Client;

internal class RESTfulODataFeedAndEntrySerializationInfo
{
	public string ExpectedTypeName { get; set; }

	public bool IsFromCollection { get; set; }

	public string NavigationSourceEntityTypeName { get; set; }

	public RESTfulNavigationSourceKind NavigationSourceKind { get; set; }

	public string NavigationSourceName { get; set; }
}
