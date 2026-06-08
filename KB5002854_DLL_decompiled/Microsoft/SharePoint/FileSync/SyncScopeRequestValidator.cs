using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SyncScopeRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		if (string.IsNullOrWhiteSpace(base.SyncScopeID))
		{
			throw new ClientSyncBadRequestException("Sync scope id is null");
		}
		base.StatusCode = HttpStatusCode.OK;
		return true;
	}
}
