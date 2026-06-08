using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public class EntityRoutingConvention : NavigationSourceRoutingConvention
{
	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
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
		if (odataPath.PathTemplate == "~/entityset/key" || odataPath.PathTemplate == "~/entityset/key/cast")
		{
			HttpMethod method = controllerContext.Request.Method;
			string text;
			switch (method.ToString().ToUpperInvariant())
			{
			case "GET":
				text = "Get";
				break;
			case "PUT":
				text = "Put";
				break;
			case "PATCH":
			case "MERGE":
				text = "Patch";
				break;
			case "DELETE":
				text = "Delete";
				break;
			default:
				return null;
			}
			IEdmEntityType val = (IEdmEntityType)odataPath.EdmType;
			string text2 = actionMap.FindMatchingAction(text + ((IEdmNamedElement)val).Name, text);
			if (text2 != null)
			{
				KeySegment segment = (KeySegment)odataPath.Segments[1];
				controllerContext.AddKeyValueToRouteData(segment);
				return text2;
			}
		}
		return null;
	}
}
