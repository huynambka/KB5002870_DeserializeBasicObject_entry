using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.DocumentPreview;

[PreviewImageMetadataProcessor]
internal sealed class DocumentPreviewImageMetadataSubmitterProxy : IPreviewImageMetadataProcessor
{
	private const string ULSPrefix = "DocumentPreviewImageMetadataSubmitterProxy::";

	public void OnPreviewAvailable(SPServiceContext serviceContext, PreviewMetadataDocumentInfo documentInfo, PreviewMetadataInfo previewMetadataInfo)
	{
		ULS.SendTraceTag(4796428u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocumentPreviewImageMetadataSubmitterProxy::Processing preview metadata for document:{0}", documentInfo.DocumentId);
		SearchServiceApplicationProxy searchServiceApplicationProxy = serviceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) as SearchServiceApplicationProxy;
		if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(4796429u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DocumentPreviewImageMetadataSubmitterProxy::Could not get SSA proxy from SPServiceContext");
		}
		else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SearchDocVizUseScs))
		{
			searchServiceApplicationProxy.SubmitDocumentPreviewMetadataEx(documentInfo.TenantId, documentInfo.DocumentId, documentInfo.WebId, documentInfo.SiteId, documentInfo.ListId, documentInfo.CrawlUrl, documentInfo.SearchDocumentId, previewMetadataInfo);
		}
		else
		{
			searchServiceApplicationProxy.SubmitDocumentPreviewMetadata(documentInfo.TenantId, documentInfo.DocumentId, documentInfo.SearchDocumentId, previewMetadataInfo);
		}
	}
}
