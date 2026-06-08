using System.Linq;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.OData.Routing.Conventions;

public interface IODataRoutingConvention
{
	string SelectController(ODataPath odataPath, HttpRequestMessage request);

	string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap);
}
