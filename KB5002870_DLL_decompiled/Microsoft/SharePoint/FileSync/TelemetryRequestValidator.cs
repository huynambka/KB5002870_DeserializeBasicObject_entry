using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class TelemetryRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		base.StatusCode = HttpStatusCode.NotImplemented;
		return true;
	}
}
