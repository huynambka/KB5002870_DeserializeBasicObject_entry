using System.Web;

namespace Microsoft.Office.Server.Search.Administration;

internal class PageParametersReader
{
	public HttpRequest Request { get; set; }

	public PageParametersReader(HttpRequest request)
	{
		DataVerification.ThrowIfNull(request, "request");
		Request = request;
		InitializeReader();
	}

	protected virtual void InitializeReader()
	{
	}
}
