using System.Linq;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace System.Web.OData.Routing.Conventions;

public class UnmappedRequestRoutingConvention : NavigationSourceRoutingConvention
{
	private const string UnmappedRequestActionName = "HandleUnmappedRequest";

	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		if (odataPath == null)
		{
			throw Error.ArgumentNull("odataPath");
		}
		if (controllerContext == null)
		{
			throw Error.ArgumentNull("controllerContext");
		}
		if (actionMap == null)
		{
			throw Error.ArgumentNull("actionMap");
		}
		if (actionMap.Contains("HandleUnmappedRequest"))
		{
			return "HandleUnmappedRequest";
		}
		return null;
	}
}
