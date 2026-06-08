using System.Net;

namespace Microsoft.Office.Web.Common.BingApi;

public interface IBingApiResponse
{
	bool WasSuccessful { get; }

	string ResponseText { get; }

	HttpStatusCode HttpStatusCode { get; }
}
