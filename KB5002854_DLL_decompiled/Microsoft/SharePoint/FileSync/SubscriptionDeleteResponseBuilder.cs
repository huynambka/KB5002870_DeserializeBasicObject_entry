using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionDeleteResponseBuilder : SyncResponseBuilderBase<bool>
{
	protected override HttpStatusCode GetHttpStatusCode(bool bSuccess)
	{
		if (bSuccess)
		{
			return HttpStatusCode.NoContent;
		}
		return HttpStatusCode.BadRequest;
	}

	protected override string GetContentType()
	{
		return "Application/Web3s+xml";
	}

	protected override Stream GetResponseContentStream(bool responseData)
	{
		return null;
	}
}
