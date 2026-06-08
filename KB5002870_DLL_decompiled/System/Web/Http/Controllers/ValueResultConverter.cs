using System.Net;
using System.Net.Http;

namespace System.Web.Http.Controllers;

public class ValueResultConverter<T> : IActionResultConverter
{
	public HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult)
	{
		if (controllerContext == null)
		{
			throw Error.ArgumentNull("controllerContext");
		}
		if (actionResult is HttpResponseMessage httpResponseMessage)
		{
			httpResponseMessage.EnsureResponseHasRequest(controllerContext.Request);
			return httpResponseMessage;
		}
		T value = (T)actionResult;
		return controllerContext.Request.CreateResponse(HttpStatusCode.OK, value, controllerContext.Configuration);
	}
}
