using System.Net.Http;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers;

public class ResponseMessageResultConverter : IActionResultConverter
{
	public HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult)
	{
		if (controllerContext == null)
		{
			throw Error.ArgumentNull("controllerContext");
		}
		HttpResponseMessage httpResponseMessage = (HttpResponseMessage)actionResult;
		if (httpResponseMessage == null)
		{
			throw Error.InvalidOperation(SRResources.ResponseMessageResultConverter_NullHttpResponseMessage);
		}
		httpResponseMessage.EnsureResponseHasRequest(controllerContext.Request);
		return httpResponseMessage;
	}
}
