namespace Microsoft.SharePoint.DocumentPreview;

public interface IPreviewImageMetadataProcessor
{
	void OnPreviewAvailable(SPServiceContext serviceContext, PreviewMetadataDocumentInfo documentInfo, PreviewMetadataInfo previewMetadataInfo);
}
