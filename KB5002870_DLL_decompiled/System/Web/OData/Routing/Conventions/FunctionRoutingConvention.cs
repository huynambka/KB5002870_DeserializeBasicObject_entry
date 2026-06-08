using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public class FunctionRoutingConvention : NavigationSourceRoutingConvention
{
	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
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
		if (controllerContext.Request.Method == HttpMethod.Get)
		{
			string text = null;
			OperationSegment val = null;
			switch (odataPath.PathTemplate)
			{
			case "~/entityset/key/cast/function":
			case "~/entityset/key/function":
			{
				ODataPathSegment obj6 = odataPath.Segments.Last();
				val = (OperationSegment)(object)((obj6 is OperationSegment) ? obj6 : null);
				text = ((IEdmOperation)(object)GetFunction(val)).SelectAction(actionMap, isCollection: false);
				if (text != null)
				{
					controllerContext.AddKeyValueToRouteData((KeySegment)odataPath.Segments[1]);
				}
				break;
			}
			case "~/entityset/key/cast/function/$count":
			case "~/entityset/key/function/$count":
			{
				ODataPathSegment obj5 = odataPath.Segments[odataPath.Segments.Count - 2];
				val = (OperationSegment)(object)((obj5 is OperationSegment) ? obj5 : null);
				text = ((IEdmOperation)(object)GetFunction(val)).SelectAction(actionMap, isCollection: false);
				if (text != null)
				{
					controllerContext.AddKeyValueToRouteData((KeySegment)odataPath.Segments[1]);
				}
				break;
			}
			case "~/entityset/cast/function":
			case "~/entityset/function":
			{
				ODataPathSegment obj4 = odataPath.Segments.Last();
				val = (OperationSegment)(object)((obj4 is OperationSegment) ? obj4 : null);
				text = ((IEdmOperation)(object)GetFunction(val)).SelectAction(actionMap, isCollection: true);
				break;
			}
			case "~/entityset/cast/function/$count":
			case "~/entityset/function/$count":
			{
				ODataPathSegment obj3 = odataPath.Segments[odataPath.Segments.Count - 2];
				val = (OperationSegment)(object)((obj3 is OperationSegment) ? obj3 : null);
				text = ((IEdmOperation)(object)GetFunction(val)).SelectAction(actionMap, isCollection: true);
				break;
			}
			case "~/singleton/function":
			case "~/singleton/cast/function":
			{
				ODataPathSegment obj2 = odataPath.Segments.Last();
				val = (OperationSegment)(object)((obj2 is OperationSegment) ? obj2 : null);
				text = ((IEdmOperation)(object)GetFunction(val)).SelectAction(actionMap, isCollection: false);
				break;
			}
			case "~/singleton/function/$count":
			case "~/singleton/cast/function/$count":
			{
				ODataPathSegment obj = odataPath.Segments[odataPath.Segments.Count - 2];
				val = (OperationSegment)(object)((obj is OperationSegment) ? obj : null);
				text = ((IEdmOperation)(object)GetFunction(val)).SelectAction(actionMap, isCollection: false);
				break;
			}
			}
			if (text != null)
			{
				controllerContext.AddFunctionParameterToRouteData(val);
				return text;
			}
		}
		return null;
	}

	private static IEdmFunction GetFunction(OperationSegment segment)
	{
		if (segment != null)
		{
			IEdmOperation obj = segment.Operations.First();
			return (IEdmFunction)(object)((obj is IEdmFunction) ? obj : null);
		}
		return null;
	}
}
