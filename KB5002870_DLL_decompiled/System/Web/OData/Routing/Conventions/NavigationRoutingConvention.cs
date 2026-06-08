using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public class NavigationRoutingConvention : NavigationSourceRoutingConvention
{
	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Invalid comparison between Unknown and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Invalid comparison between Unknown and I4
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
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
		string actionMethodPrefix = GetActionMethodPrefix(method);
		if (actionMethodPrefix == null)
		{
			return null;
		}
		if (odataPath.PathTemplate == "~/entityset/key/navigation" || odataPath.PathTemplate == "~/entityset/key/navigation/$count" || odataPath.PathTemplate == "~/entityset/key/cast/navigation" || odataPath.PathTemplate == "~/entityset/key/cast/navigation/$count" || odataPath.PathTemplate == "~/singleton/navigation" || odataPath.PathTemplate == "~/singleton/navigation/$count" || odataPath.PathTemplate == "~/singleton/cast/navigation" || odataPath.PathTemplate == "~/singleton/cast/navigation/$count")
		{
			ODataPathSegment obj = odataPath.Segments.Last();
			NavigationPropertySegment val = (NavigationPropertySegment)(((object)((obj is NavigationPropertySegment) ? obj : null)) ?? ((object)/*isinst with value type is only supported in some contexts*/));
			IEdmNavigationProperty navigationProperty = val.NavigationProperty;
			IEdmStructuredType declaringType = ((IEdmProperty)navigationProperty).DeclaringType;
			IEdmEntityType val2 = (IEdmEntityType)(object)((declaringType is IEdmEntityType) ? declaringType : null);
			if ((int)ExtensionMethods.TargetMultiplicity(navigationProperty) != 3 && method == HttpMethod.Post)
			{
				return null;
			}
			if ((int)ExtensionMethods.TargetMultiplicity(navigationProperty) == 3 && (method == HttpMethod.Put || "PATCH" == method.Method.ToUpperInvariant()))
			{
				return null;
			}
			if (odataPath.Segments.Last() is CountSegment && method != HttpMethod.Get)
			{
				return null;
			}
			if (val2 != null)
			{
				string text = actionMap.FindMatchingAction(actionMethodPrefix + ((IEdmNamedElement)navigationProperty).Name + "From" + ((IEdmNamedElement)val2).Name, actionMethodPrefix + ((IEdmNamedElement)navigationProperty).Name);
				if (text != null)
				{
					if (odataPath.PathTemplate.StartsWith("~/entityset/key", StringComparison.Ordinal))
					{
						KeySegment segment = (KeySegment)odataPath.Segments[1];
						controllerContext.AddKeyValueToRouteData(segment);
					}
					return text;
				}
			}
		}
		return null;
	}

	private static string GetActionMethodPrefix(HttpMethod method)
	{
		return method.Method.ToUpperInvariant() switch
		{
			"GET" => "Get", 
			"POST" => "PostTo", 
			"PUT" => "PutTo", 
			"PATCH" => "PatchTo", 
			_ => null, 
		};
	}
}
