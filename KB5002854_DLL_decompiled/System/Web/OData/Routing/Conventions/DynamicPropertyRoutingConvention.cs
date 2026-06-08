using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public class DynamicPropertyRoutingConvention : NavigationSourceRoutingConvention
{
	private readonly string _actionName = "DynamicProperty";

	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected O, but got Unknown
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
		string text = null;
		DynamicPathSegment val = null;
		switch (odataPath.PathTemplate)
		{
		case "~/entityset/key/dynamicproperty":
		case "~/entityset/key/cast/dynamicproperty":
		case "~/singleton/dynamicproperty":
		case "~/singleton/cast/dynamicproperty":
		{
			ODataPathSegment obj3 = odataPath.Segments.Last();
			val = (DynamicPathSegment)(object)((obj3 is DynamicPathSegment) ? obj3 : null);
			if (val == null)
			{
				return null;
			}
			if (controllerContext.Request.Method == HttpMethod.Get)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "Get{0}", new object[1] { _actionName });
				text = actionMap.FindMatchingAction(text3);
			}
			break;
		}
		case "~/entityset/key/property/dynamicproperty":
		case "~/entityset/key/cast/property/dynamicproperty":
		case "~/singleton/property/dynamicproperty":
		case "~/singleton/cast/property/dynamicproperty":
		{
			ODataPathSegment obj = odataPath.Segments.Last();
			val = (DynamicPathSegment)(object)((obj is DynamicPathSegment) ? obj : null);
			if (val == null)
			{
				return null;
			}
			ODataPathSegment obj2 = odataPath.Segments[odataPath.Segments.Count - 2];
			PropertySegment val2 = (PropertySegment)(object)((obj2 is PropertySegment) ? obj2 : null);
			if (val2 == null)
			{
				return null;
			}
			IEdmType definition = ((IEdmProperty)val2.Property).Type.Definition;
			EdmComplexType val3 = (EdmComplexType)(object)((definition is EdmComplexType) ? definition : null);
			if (val3 == null)
			{
				return null;
			}
			if (controllerContext.Request.Method == HttpMethod.Get)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Get{0}", new object[1] { _actionName });
				text = actionMap.FindMatchingAction(text2 + "From" + ((IEdmNamedElement)val2.Property).Name);
			}
			break;
		}
		}
		if (text != null)
		{
			if (odataPath.PathTemplate.StartsWith("~/entityset/key", StringComparison.Ordinal))
			{
				KeySegment segment = (KeySegment)odataPath.Segments[1];
				controllerContext.AddKeyValueToRouteData(segment);
			}
			controllerContext.RouteData.Values[ODataRouteConstants.DynamicProperty] = ((ODataPathSegment)val).Identifier;
			string key = "DF908045-6922-46A0-82F2-2F6E7F43D1B1_" + ODataRouteConstants.DynamicProperty;
			ODataParameterValue value = new ODataParameterValue(((ODataPathSegment)val).Identifier, (IEdmTypeReference)(object)EdmLibHelpers.GetEdmPrimitiveTypeReferenceOrNull(typeof(string)));
			controllerContext.RouteData.Values[key] = value;
			controllerContext.Request.ODataProperties().RoutingConventionsStore[key] = value;
			return text;
		}
		return null;
	}
}
