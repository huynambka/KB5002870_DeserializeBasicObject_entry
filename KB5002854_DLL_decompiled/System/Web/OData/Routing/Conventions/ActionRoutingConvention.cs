using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public class ActionRoutingConvention : NavigationSourceRoutingConvention
{
	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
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
		if (controllerContext.Request.Method == HttpMethod.Post)
		{
			switch (odataPath.PathTemplate)
			{
			case "~/entityset/key/cast/action":
			case "~/entityset/key/action":
			{
				string text = ((IEdmOperation)(object)GetAction(odataPath)).SelectAction(actionMap, isCollection: false);
				if (text != null)
				{
					KeySegment segment = (KeySegment)odataPath.Segments[1];
					controllerContext.AddKeyValueToRouteData(segment);
				}
				return text;
			}
			case "~/entityset/cast/action":
			case "~/entityset/action":
				return ((IEdmOperation)(object)GetAction(odataPath)).SelectAction(actionMap, isCollection: true);
			case "~/singleton/action":
			case "~/singleton/cast/action":
				return ((IEdmOperation)(object)GetAction(odataPath)).SelectAction(actionMap, isCollection: false);
			}
		}
		return null;
	}

	private static IEdmAction GetAction(ODataPath odataPath)
	{
		ODataPathSegment val = odataPath.Segments.Last();
		IEdmAction result = null;
		OperationSegment val2 = (OperationSegment)(object)((val is OperationSegment) ? val : null);
		if (val2 != null)
		{
			IEdmOperation obj = val2.Operations.First();
			result = (IEdmAction)(object)((obj is IEdmAction) ? obj : null);
		}
		return result;
	}
}
