using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public class RefRoutingConvention : NavigationSourceRoutingConvention
{
	private const string DeleteRefActionNamePrefix = "DeleteRef";

	private const string CreateRefActionNamePrefix = "CreateRef";

	private const string GetRefActionNamePrefix = "GetRef";

	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected O, but got Unknown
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
		HttpMethod method = controllerContext.Request.Method;
		IHttpRouteData routeData = controllerContext.RouteData;
		if (!IsSupportedRequestMethod(method))
		{
			return null;
		}
		if (odataPath.PathTemplate == "~/entityset/key/navigation/$ref" || odataPath.PathTemplate == "~/entityset/key/cast/navigation/$ref" || odataPath.PathTemplate == "~/singleton/navigation/$ref" || odataPath.PathTemplate == "~/singleton/cast/navigation/$ref")
		{
			NavigationPropertyLinkSegment val = (NavigationPropertyLinkSegment)odataPath.Segments.Last();
			IEdmNavigationProperty navigationProperty = val.NavigationProperty;
			IEdmEntityType declaringType = ExtensionMethods.DeclaringEntityType(navigationProperty);
			string text = FindRefActionName(actionMap, navigationProperty, declaringType, method);
			if (text != null)
			{
				if (odataPath.PathTemplate.StartsWith("~/entityset/key", StringComparison.Ordinal))
				{
					controllerContext.AddKeyValueToRouteData((KeySegment)odataPath.Segments[1]);
				}
				routeData.Values[ODataRouteConstants.NavigationProperty] = ((IEdmNamedElement)val.NavigationProperty).Name;
				return text;
			}
		}
		else if (method == HttpMethod.Delete && (odataPath.PathTemplate == "~/entityset/key/navigation/key/$ref" || odataPath.PathTemplate == "~/entityset/key/cast/navigation/key/$ref" || odataPath.PathTemplate == "~/singleton/navigation/key/$ref" || odataPath.PathTemplate == "~/singleton/cast/navigation/key/$ref"))
		{
			NavigationPropertyLinkSegment val2 = (NavigationPropertyLinkSegment)odataPath.Segments[odataPath.Segments.Count - 2];
			IEdmNavigationProperty navigationProperty2 = val2.NavigationProperty;
			IEdmEntityType declaringType2 = ExtensionMethods.DeclaringEntityType(navigationProperty2);
			string text2 = FindRefActionName(actionMap, navigationProperty2, declaringType2, method);
			if (text2 != null)
			{
				if (odataPath.PathTemplate.StartsWith("~/entityset/key", StringComparison.Ordinal))
				{
					controllerContext.AddKeyValueToRouteData((KeySegment)odataPath.Segments[1]);
				}
				routeData.Values[ODataRouteConstants.NavigationProperty] = ((IEdmNamedElement)val2.NavigationProperty).Name;
				controllerContext.AddKeyValueToRouteData((KeySegment)odataPath.Segments.Last((ODataPathSegment e) => e is KeySegment), ODataRouteConstants.RelatedKey);
				return text2;
			}
		}
		return null;
	}

	private static string FindRefActionName(ILookup<string, HttpActionDescriptor> actionMap, IEdmNavigationProperty navigationProperty, IEdmEntityType declaringType, HttpMethod method)
	{
		string text = ((method == HttpMethod.Delete) ? "DeleteRef" : ((!(method == HttpMethod.Get)) ? "CreateRef" : "GetRef"));
		return actionMap.FindMatchingAction(text + "To" + ((IEdmNamedElement)navigationProperty).Name + "From" + ((IEdmNamedElement)declaringType).Name, text + "To" + ((IEdmNamedElement)navigationProperty).Name, text);
	}

	private static bool IsSupportedRequestMethod(HttpMethod method)
	{
		if (!(method == HttpMethod.Delete) && !(method == HttpMethod.Put) && !(method == HttpMethod.Post))
		{
			return method == HttpMethod.Get;
		}
		return true;
	}
}
