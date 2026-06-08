namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.OfficeGraph;

internal sealed class OfficeGraphSharePointFileExtension : OfficeGraphItem
{
	public ulong DocId { get; set; }

	public string DocLibUrl { get; set; }

	public string SiteTitle { get; set; }

	public string SitePath { get; set; }

	public string UniqueId { get; set; }

	public string SiteId { get; set; }

	public string WebId { get; set; }

	public string ListId { get; set; }

	public string ListItemId { get; set; }

	public string ContentTypeId { get; set; }

	public int MediaDuration { get; set; }

	public string DefaultEncodingUrl { get; set; }

	public string ContentClass { get; set; }

	public string ServerRedirectedUrl { get; set; }
}
