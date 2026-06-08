using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class CollabVectorClockRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		if (string.IsNullOrWhiteSpace(base.ResourceID))
		{
			throw new ClientSyncBadRequestException("Resource id is null");
		}
		base.StatusCode = HttpStatusCode.OK;
		return true;
	}
}
