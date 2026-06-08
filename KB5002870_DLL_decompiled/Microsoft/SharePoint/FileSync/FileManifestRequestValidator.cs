using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class FileManifestRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		base.StatusCode = HttpStatusCode.OK;
		return true;
	}
}
