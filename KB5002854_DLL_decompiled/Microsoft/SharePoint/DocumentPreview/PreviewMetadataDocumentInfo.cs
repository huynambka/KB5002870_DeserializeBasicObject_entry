using System;

namespace Microsoft.SharePoint.DocumentPreview;

public sealed class PreviewMetadataDocumentInfo
{
	public Guid TenantId { get; private set; }

	public Guid DocumentId { get; private set; }

	public Guid WebId { get; private set; }

	public Guid SiteId { get; private set; }

	public Guid ListId { get; private set; }

	public string CrawlUrl { get; private set; }

	public long SearchDocumentId { get; private set; }

	public PreviewMetadataDocumentInfo(Guid tenantId, Guid documentId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocumentId)
	{
		TenantId = tenantId;
		DocumentId = documentId;
		WebId = webId;
		SiteId = siteId;
		ListId = listId;
		CrawlUrl = crawlUrl;
		SearchDocumentId = searchDocumentId;
	}
}
