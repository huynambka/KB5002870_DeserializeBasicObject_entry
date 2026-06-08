namespace Microsoft.SharePoint.SoapServer;

public class RemoteSPFileJSONPayload
{
	public string WebId { get; set; }

	public string SiteId { get; set; }

	public string UniqueId { get; set; }

	public string ListId { get; set; }

	public string Title { get; set; }

	public string Name { get; set; }

	public string ServerRelativeUrl { get; set; }

	public string Description { get; set; }

	public string ServerRedirectedEmbedUrl { get; set; }
}
