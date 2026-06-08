using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class StatsRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		base.StatusCode = HttpStatusCode.NotImplemented;
		return true;
	}
}
