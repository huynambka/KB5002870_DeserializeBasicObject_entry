using System;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A01 RID: 6657
	internal interface IRemotePreviewService
	{
		// Token: 0x06010C3D RID: 68669
		SPChunkedStream GetPreview(HttpContext httpContext, SPFile spFile, out string mimeType, params string[] args);
	}
}
