using System;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019F8 RID: 6648
	public interface IPreviewImageMetadataProcessor
	{
		// Token: 0x06010C1D RID: 68637
		void OnPreviewAvailable(SPServiceContext serviceContext, PreviewMetadataDocumentInfo documentInfo, PreviewMetadataInfo previewMetadataInfo);
	}
}
