using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public class SingletonRoutingConvention : NavigationSourceRoutingConvention
{
	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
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
		if (odataPath.PathTemplate == "~/singleton")
		{
			SingletonSegment val = (SingletonSegment)odataPath.Segments[0];
			string actionNamePrefix = GetActionNamePrefix(controllerContext.Request.Method);
			if (actionNamePrefix != null)
			{
				return actionMap.FindMatchingAction(actionNamePrefix + ((IEdmNamedElement)val.Singleton).Name, actionNamePrefix);
			}
		}
		else if (odataPath.PathTemplate == "~/singleton/cast")
		{
			SingletonSegment val2 = (SingletonSegment)odataPath.Segments[0];
			IEdmEntityType val3 = (IEdmEntityType)odataPath.EdmType;
			string actionNamePrefix2 = GetActionNamePrefix(controllerContext.Request.Method);
			if (actionNamePrefix2 != null)
			{
				return actionMap.FindMatchingAction(actionNamePrefix2 + ((IEdmNamedElement)val2.Singleton).Name + "From" + ((IEdmNamedElement)val3).Name, actionNamePrefix2 + "From" + ((IEdmNamedElement)val3).Name);
			}
		}
		return null;
	}

	private static string GetActionNamePrefix(HttpMethod method)
	{
		switch (method.Method.ToUpperInvariant())
		{
		case "GET":
			return "Get";
		case "PUT":
			return "Put";
		case "PATCH":
		case "MERGE":
			return "Patch";
		default:
			return null;
		}
	}
}
