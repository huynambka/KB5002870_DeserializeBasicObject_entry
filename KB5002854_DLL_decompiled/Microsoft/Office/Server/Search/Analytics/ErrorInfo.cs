using System.Net;

namespace Microsoft.Office.Server.Search.Analytics;

internal class ErrorInfo
{
	internal HttpStatusCode HttpCode { get; set; }

	internal string ErrorCode { get; set; }
}
