using System.Net.Http;

namespace System.Web.Http.Controllers;

public interface IActionResultConverter
{
	HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult);
}
