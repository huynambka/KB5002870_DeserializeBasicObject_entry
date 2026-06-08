using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType]
public enum LogAppErrorResult
{
	Success = 0,
	ErrorsThrottled = -1,
	AccessDenied = -2
}
