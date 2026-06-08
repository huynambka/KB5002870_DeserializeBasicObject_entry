using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal interface IRemotePreviewService
{
	SPChunkedStream GetPreview(HttpContext httpContext, SPFile spFile, out string mimeType, params string[] args);
}
