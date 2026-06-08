using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public class EntitySetRoutingConvention : NavigationSourceRoutingConvention
{
	public override string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected O, but got Unknown
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Expected O, but got Unknown
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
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
		if (odataPath.PathTemplate == "~/entityset")
		{
			EntitySetSegment val = (EntitySetSegment)odataPath.Segments[0];
			IEdmEntitySetBase entitySet = (IEdmEntitySetBase)(object)val.EntitySet;
			HttpMethod method = controllerContext.Request.Method;
			if (method == HttpMethod.Get)
			{
				return actionMap.FindMatchingAction("Get" + ((IEdmNamedElement)entitySet).Name, "Get");
			}
			if (method == HttpMethod.Post)
			{
				return actionMap.FindMatchingAction("Post" + ((IEdmNamedElement)ExtensionMethods.EntityType((IEdmNavigationSource)(object)entitySet)).Name, "Post");
			}
		}
		else
		{
			if (odataPath.PathTemplate == "~/entityset/$count" && controllerContext.Request.Method == HttpMethod.Get)
			{
				EntitySetSegment val2 = (EntitySetSegment)odataPath.Segments[0];
				IEdmEntitySetBase entitySet2 = (IEdmEntitySetBase)(object)val2.EntitySet;
				return actionMap.FindMatchingAction("Get" + ((IEdmNamedElement)entitySet2).Name, "Get");
			}
			if (odataPath.PathTemplate == "~/entityset/cast")
			{
				EntitySetSegment val3 = (EntitySetSegment)odataPath.Segments[0];
				IEdmEntitySetBase entitySet3 = (IEdmEntitySetBase)(object)val3.EntitySet;
				IEdmCollectionType val4 = (IEdmCollectionType)odataPath.EdmType;
				IEdmEntityType val5 = (IEdmEntityType)val4.ElementType.Definition;
				HttpMethod method2 = controllerContext.Request.Method;
				if (method2 == HttpMethod.Get)
				{
					return actionMap.FindMatchingAction("Get" + ((IEdmNamedElement)entitySet3).Name + "From" + ((IEdmNamedElement)val5).Name, "GetFrom" + ((IEdmNamedElement)val5).Name);
				}
				if (method2 == HttpMethod.Post)
				{
					return actionMap.FindMatchingAction("Post" + ((IEdmNamedElement)ExtensionMethods.EntityType((IEdmNavigationSource)(object)entitySet3)).Name + "From" + ((IEdmNamedElement)val5).Name, "PostFrom" + ((IEdmNamedElement)val5).Name);
				}
			}
			else if (odataPath.PathTemplate == "~/entityset/cast/$count" && controllerContext.Request.Method == HttpMethod.Get)
			{
				EntitySetSegment val6 = (EntitySetSegment)odataPath.Segments[0];
				IEdmEntitySetBase entitySet4 = (IEdmEntitySetBase)(object)val6.EntitySet;
				IEdmCollectionType val7 = (IEdmCollectionType)odataPath.Segments[1].EdmType;
				IEdmEntityType val8 = (IEdmEntityType)val7.ElementType.Definition;
				return actionMap.FindMatchingAction("Get" + ((IEdmNamedElement)entitySet4).Name + "From" + ((IEdmNamedElement)val8).Name, "GetFrom" + ((IEdmNamedElement)val8).Name);
			}
		}
		return null;
	}
}
