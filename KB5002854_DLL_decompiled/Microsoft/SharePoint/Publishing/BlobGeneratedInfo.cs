using System;
using System.IO;
using System.Web;

namespace Microsoft.SharePoint.Publishing;

internal abstract class BlobGeneratedInfo
{
	internal static BlobGeneratedInfo GetGeneratedRequestInfo(BlobCache cache, HttpContext context, Guid currentSiteId)
	{
		BlobGeneratedInfo result = null;
		if (context != null)
		{
			result = ImageRenditionGeneratedInfo.GetImageRenditionInfo(cache, context, currentSiteId);
		}
		return result;
	}

	internal abstract string GenerateLocalPath(string requestLocalPath);

	internal abstract Stream GenerateFile(SPFile file);

	internal abstract string GetMimeType();

	internal abstract string GenerateEtag(string fileEtag);

	internal abstract bool IsValidFile(SPFile file);

	internal abstract string GetObjectUrl(Uri requestUri);
}
