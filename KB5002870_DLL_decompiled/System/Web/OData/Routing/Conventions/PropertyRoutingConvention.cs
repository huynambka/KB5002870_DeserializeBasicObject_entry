using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public class PropertyRoutingConvention : NavigationSourceRoutingConvention
{
	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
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
		string prefix;
		TypeSegment cast;
		IEdmProperty property = GetProperty(odataPath, controllerContext.Request.Method, out prefix, out cast);
		IEdmEntityType val = (IEdmEntityType)((property == null) ? null : /*isinst with value type is only supported in some contexts*/);
		if (val != null)
		{
			string text;
			if (cast == null)
			{
				text = actionMap.FindMatchingAction(prefix + ((IEdmNamedElement)property).Name + "From" + ((IEdmNamedElement)val).Name, prefix + ((IEdmNamedElement)property).Name);
			}
			else
			{
				IEdmComplexType val2 = (IEdmComplexType)(((int)((ODataPathSegment)cast).EdmType.TypeKind != 4) ? ((object)(IEdmComplexType)((ODataPathSegment)cast).EdmType) : ((object)ExtensionMethods.ComplexDefinition(EdmTypeSemantics.AsComplex(((IEdmCollectionType)((ODataPathSegment)cast).EdmType).ElementType))));
				text = actionMap.FindMatchingAction(prefix + ((IEdmNamedElement)property).Name + "Of" + ((IEdmNamedElement)val2).Name + "From" + ((IEdmNamedElement)val).Name, prefix + ((IEdmNamedElement)property).Name + "Of" + ((IEdmNamedElement)val2).Name);
			}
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
		return null;
	}

	private static IEdmProperty GetProperty(ODataPath odataPath, HttpMethod method, out string prefix, out TypeSegment cast)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		prefix = string.Empty;
		cast = null;
		PropertySegment val = null;
		if (odataPath.PathTemplate == "~/entityset/key/property" || odataPath.PathTemplate == "~/entityset/key/cast/property" || odataPath.PathTemplate == "~/singleton/property" || odataPath.PathTemplate == "~/singleton/cast/property")
		{
			PropertySegment val2 = (PropertySegment)odataPath.Segments[odataPath.Segments.Count - 1];
			switch (method.Method.ToUpperInvariant())
			{
			case "GET":
				prefix = "Get";
				val = val2;
				break;
			case "PUT":
				prefix = "PutTo";
				val = val2;
				break;
			case "PATCH":
				if (!EdmTypeSemantics.IsCollection(((IEdmProperty)val2.Property).Type))
				{
					prefix = "PatchTo";
					val = val2;
				}
				break;
			case "DELETE":
				if (((IEdmProperty)val2.Property).Type.IsNullable)
				{
					prefix = "DeleteTo";
					val = val2;
				}
				break;
			}
		}
		else if (odataPath.PathTemplate == "~/entityset/key/property/cast" || odataPath.PathTemplate == "~/entityset/key/cast/property/cast" || odataPath.PathTemplate == "~/singleton/property/cast" || odataPath.PathTemplate == "~/singleton/cast/property/cast")
		{
			PropertySegment val3 = (PropertySegment)odataPath.Segments[odataPath.Segments.Count - 2];
			TypeSegment val4 = (TypeSegment)odataPath.Segments.Last();
			switch (method.Method.ToUpperInvariant())
			{
			case "GET":
				prefix = "Get";
				val = val3;
				cast = val4;
				break;
			case "PUT":
				prefix = "PutTo";
				val = val3;
				cast = val4;
				break;
			case "PATCH":
				if (!EdmTypeSemantics.IsCollection(((IEdmProperty)val3.Property).Type))
				{
					prefix = "PatchTo";
					val = val3;
					cast = val4;
				}
				break;
			}
		}
		else if (odataPath.PathTemplate == "~/entityset/key/property/$value" || odataPath.PathTemplate == "~/entityset/key/cast/property/$value" || odataPath.PathTemplate == "~/singleton/property/$value" || odataPath.PathTemplate == "~/singleton/cast/property/$value" || odataPath.PathTemplate == "~/entityset/key/property/$count" || odataPath.PathTemplate == "~/entityset/key/cast/property/$count" || odataPath.PathTemplate == "~/singleton/property/$count" || odataPath.PathTemplate == "~/singleton/cast/property/$count")
		{
			PropertySegment val5 = (PropertySegment)odataPath.Segments[odataPath.Segments.Count - 2];
			string text;
			if ((text = method.Method.ToUpperInvariant()) != null && text == "GET")
			{
				prefix = "Get";
				val = val5;
			}
		}
		if (val != null)
		{
			return (IEdmProperty)(object)val.Property;
		}
		return null;
	}
}
