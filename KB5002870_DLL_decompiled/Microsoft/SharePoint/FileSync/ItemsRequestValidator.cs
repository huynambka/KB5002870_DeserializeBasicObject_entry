using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class ItemsRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		if (!ContainsInvalidQueryString() && IsItemDepth())
		{
			GetItemWeb3sPaging();
			base.StatusCode = HttpStatusCode.OK;
			if (base.RequestHeaders.ContainsKey(HeaderType.IfMatch))
			{
				base.ETagToMatch = base.RequestHeaders[HeaderType.IfMatch];
			}
			return true;
		}
		throw new ClientSyncBadRequestException(base.ErrorMessage);
	}
}
