using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class ResourceRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		if (!ContainsInvalidQueryString() && IsContentType("Application/Xml"))
		{
			base.StatusCode = HttpStatusCode.OK;
			return true;
		}
		throw new ClientSyncBadRequestException(base.ErrorMessage);
	}
}
