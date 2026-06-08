using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace System.Web.OData.Routing.Conventions;

public class MetadataRoutingConvention : IODataRoutingConvention
{
	public string SelectController(ODataPath odataPath, HttpRequestMessage request)
	{
		if (odataPath == null)
		{
			throw Error.ArgumentNull("odataPath");
		}
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (odataPath.PathTemplate == "~" || odataPath.PathTemplate == "~/$metadata")
		{
			return "Metadata";
		}
		return null;
	}

	public string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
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
		if (odataPath.PathTemplate == "~")
		{
			return "GetServiceDocument";
		}
		if (odataPath.PathTemplate == "~/$metadata")
		{
			return "GetMetadata";
		}
		return null;
	}
}
