using System.Runtime.Serialization;
using System.Web;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "HttpContext", Namespace = "System.Web")]
internal class HttpContext
{
	[DataMember(Name = "Request")]
	public HttpRequest Request { get; set; }

	[DataMember(Name = "Response")]
	public HttpResponse Response { get; set; }

	public HttpContext()
	{
		Request = new HttpRequest();
		Response = new HttpResponse();
	}

	public HttpContext(System.Web.HttpContext httpContext)
	{
		if (httpContext != null)
		{
			Request = new HttpRequest(httpContext.Request);
			Response = new HttpResponse(httpContext.Response);
		}
		else
		{
			Request = new HttpRequest();
			Response = new HttpResponse();
		}
	}
}
