using System.Linq;

namespace System.Web.Http.Controllers;

public interface IHttpActionSelector
{
	HttpActionDescriptor SelectAction(HttpControllerContext controllerContext);

	ILookup<string, HttpActionDescriptor> GetActionMapping(HttpControllerDescriptor controllerDescriptor);
}
