using System.Net;
using System.Net.Http;

namespace System.Web.Http.Controllers;

public class VoidResultConverter : IActionResultConverter
{
	public HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult)
	{
		if (controllerContext == null)
		{
			throw Error.ArgumentNull("controllerContext");
		}
		return HttpRequestMessageExtensions.CreateResponse(controllerContext.Request, HttpStatusCode.NoContent);
	}
}
