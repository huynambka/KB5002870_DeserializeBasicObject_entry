using System.Net;
using System.Net.Http;
using System.Web.Http.Properties;

namespace System.Web.Http;

public class HttpResponseException : Exception
{
	public HttpResponseMessage Response { get; private set; }

	public HttpResponseException(HttpStatusCode statusCode)
		: this(new HttpResponseMessage(statusCode))
	{
	}

	public HttpResponseException(HttpResponseMessage response)
		: base(SRResources.HttpResponseExceptionMessage)
	{
		if (response == null)
		{
			throw Error.ArgumentNull("response");
		}
		Response = response;
	}
}
