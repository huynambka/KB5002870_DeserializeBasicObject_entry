using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Builder.Conventions;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter;
using System.Web.OData.Formatter.Deserialization;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Builder;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class LinkGenerationHelpers
{
	public static Uri GenerateSelfLink(this ResourceContext resourceContext, bool includeCast)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		if (resourceContext.Url == null)
		{
			throw Error.Argument("resourceContext", SRResources.UrlHelperNull, typeof(ResourceContext).Name);
		}
		IList<ODataPathSegment> list = resourceContext.GenerateBaseODataPathSegments();
		bool flag = (object)resourceContext.StructuredType == ExtensionMethods.EntityType(resourceContext.NavigationSource);
		if (includeCast && !flag)
		{
			list.Add((ODataPathSegment)new TypeSegment((IEdmType)(object)resourceContext.StructuredType, (IEdmNavigationSource)null));
		}
		string text = resourceContext.Url.CreateODataLink(list);
		if (text == null)
		{
			return null;
		}
		return new Uri(text);
	}

	public static Uri GenerateNavigationPropertyLink(this ResourceContext resourceContext, IEdmNavigationProperty navigationProperty, bool includeCast)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		if (resourceContext.Url == null)
		{
			throw Error.Argument("resourceContext", SRResources.UrlHelperNull, typeof(ResourceContext).Name);
		}
		IList<ODataPathSegment> list = resourceContext.GenerateBaseODataPathSegments();
		if (includeCast)
		{
			list.Add((ODataPathSegment)new TypeSegment((IEdmType)(object)resourceContext.StructuredType, (IEdmNavigationSource)null));
		}
		list.Add((ODataPathSegment)new NavigationPropertySegment(navigationProperty, (IEdmNavigationSource)null));
		string text = resourceContext.Url.CreateODataLink(list);
		if (text == null)
		{
			return null;
		}
		return new Uri(text);
	}

	public static Uri GenerateActionLink(this ResourceSetContext resourceSetContext, IEdmOperation action)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (resourceSetContext == null)
		{
			throw Error.ArgumentNull("resourceSetContext");
		}
		if (action == null)
		{
			throw Error.ArgumentNull("action");
		}
		IEdmOperationParameter val = action.Parameters.FirstOrDefault();
		if (val == null || !EdmTypeSemantics.IsCollection(val.Type) || !EdmTypeSemantics.IsEntity(((IEdmCollectionType)val.Type.Definition).ElementType))
		{
			throw Error.Argument("action", SRResources.ActionNotBoundToCollectionOfEntity, ((IEdmNamedElement)action).Name);
		}
		return resourceSetContext.GenerateActionLink(val.Type, action);
	}

	internal static Uri GenerateActionLink(this ResourceSetContext feedContext, string bindingParameterType, string actionName)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (feedContext.EntitySetBase is IEdmContainedEntitySet)
		{
			return null;
		}
		if (feedContext.EdmModel == null)
		{
			return null;
		}
		IEdmModel edmModel = feedContext.EdmModel;
		string collectionElementTypeName = DeserializationHelpers.GetCollectionElementTypeName(bindingParameterType, isNested: false);
		IEdmTypeReference val = ((IEdmType)(object)edmModel.FindDeclaredType(collectionElementTypeName)).ToEdmTypeReference(isNullable: true);
		IEdmTypeReference bindingParameterType2 = (IEdmTypeReference)new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(val));
		IEdmOperation action = edmModel.FindDeclaredOperations(actionName).First();
		return feedContext.GenerateActionLink(bindingParameterType2, action);
	}

	internal static Uri GenerateActionLink(this ResourceSetContext resourceSetContext, IEdmTypeReference bindingParameterType, IEdmOperation action)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (resourceSetContext.EntitySetBase is IEdmContainedEntitySet)
		{
			return null;
		}
		IList<ODataPathSegment> list = new List<ODataPathSegment>();
		resourceSetContext.GenerateBaseODataPathSegmentsForFeed(list);
		if (ExtensionMethods.FullTypeName(((IEdmNavigationSource)resourceSetContext.EntitySetBase).Type) != ExtensionMethods.FullName(bindingParameterType))
		{
			list.Add((ODataPathSegment)new TypeSegment(bindingParameterType.Definition, (IEdmNavigationSource)(object)resourceSetContext.EntitySetBase));
		}
		OperationSegment item = new OperationSegment(action, (IEdmEntitySetBase)null);
		list.Add((ODataPathSegment)(object)item);
		string text = resourceSetContext.Url.CreateODataLink(list);
		if (text != null)
		{
			return new Uri(text);
		}
		return null;
	}

	public static Uri GenerateFunctionLink(this ResourceSetContext resourceSetContext, IEdmOperation function)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (resourceSetContext == null)
		{
			throw Error.ArgumentNull("resourceSetContext");
		}
		if (function == null)
		{
			throw Error.ArgumentNull("function");
		}
		IEdmOperationParameter val = function.Parameters.FirstOrDefault();
		if (val == null || !EdmTypeSemantics.IsCollection(val.Type) || !EdmTypeSemantics.IsEntity(((IEdmCollectionType)val.Type.Definition).ElementType))
		{
			throw Error.Argument("function", SRResources.FunctionNotBoundToCollectionOfEntity, ((IEdmNamedElement)function).Name);
		}
		return resourceSetContext.GenerateFunctionLink(val.Type, function, function.Parameters.Select((IEdmOperationParameter p) => ((IEdmNamedElement)p).Name));
	}

	internal static Uri GenerateFunctionLink(this ResourceSetContext resourceSetContext, IEdmTypeReference bindingParameterType, IEdmOperation functionImport, IEnumerable<string> parameterNames)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		if (resourceSetContext.EntitySetBase is IEdmContainedEntitySet)
		{
			return null;
		}
		IList<ODataPathSegment> list = new List<ODataPathSegment>();
		resourceSetContext.GenerateBaseODataPathSegmentsForFeed(list);
		if (ExtensionMethods.FullTypeName(((IEdmNavigationSource)resourceSetContext.EntitySetBase).Type) != ExtensionMethods.FullTypeName(bindingParameterType.Definition))
		{
			list.Add((ODataPathSegment)new TypeSegment(bindingParameterType.Definition, (IEdmNavigationSource)null));
		}
		IList<OperationSegmentParameter> list2 = new List<OperationSegmentParameter>();
		foreach (string item2 in parameterNames.Skip(1))
		{
			string text = "@" + item2;
			list2.Add(new OperationSegmentParameter(item2, (object)new ConstantNode((object)text, text)));
		}
		OperationSegment item = new OperationSegment((IEnumerable<IEdmOperation>)(object)new IEdmOperation[1] { functionImport }, (IEnumerable<OperationSegmentParameter>)list2, (IEdmEntitySetBase)null);
		list.Add((ODataPathSegment)(object)item);
		string text2 = resourceSetContext.Url.CreateODataLink(list);
		if (text2 != null)
		{
			return new Uri(text2);
		}
		return null;
	}

	internal static Uri GenerateFunctionLink(this ResourceSetContext feedContext, string bindingParameterType, string functionName, IEnumerable<string> parameterNames)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (feedContext.EntitySetBase is IEdmContainedEntitySet)
		{
			return null;
		}
		if (feedContext.EdmModel == null)
		{
			return null;
		}
		IEdmModel edmModel = feedContext.EdmModel;
		string collectionElementTypeName = DeserializationHelpers.GetCollectionElementTypeName(bindingParameterType, isNested: false);
		IEdmTypeReference val = ((IEdmType)(object)edmModel.FindDeclaredType(collectionElementTypeName)).ToEdmTypeReference(isNullable: true);
		IEdmTypeReference bindingParameterType2 = (IEdmTypeReference)new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(val));
		IEdmOperation functionImport = edmModel.FindDeclaredOperations(functionName).First();
		return feedContext.GenerateFunctionLink(bindingParameterType2, functionImport, parameterNames);
	}

	public static Uri GenerateActionLink(this ResourceContext resourceContext, IEdmOperation action)
	{
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		if (action == null)
		{
			throw Error.ArgumentNull("action");
		}
		IEdmOperationParameter val = action.Parameters.FirstOrDefault();
		if (val == null || !EdmTypeSemantics.IsEntity(val.Type))
		{
			throw Error.Argument("action", SRResources.ActionNotBoundToEntity, ((IEdmNamedElement)action).Name);
		}
		return resourceContext.GenerateActionLink(val.Type, action);
	}

	internal static Uri GenerateActionLink(this ResourceContext resourceContext, IEdmTypeReference bindingParameterType, IEdmOperation action)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (resourceContext.NavigationSource is IEdmContainedEntitySet)
		{
			return null;
		}
		IList<ODataPathSegment> list = resourceContext.GenerateBaseODataPathSegments();
		if ((object)ExtensionMethods.EntityType(resourceContext.NavigationSource) != bindingParameterType.Definition)
		{
			list.Add((ODataPathSegment)new TypeSegment((IEdmType)(IEdmEntityType)bindingParameterType.Definition, (IEdmNavigationSource)null));
		}
		OperationSegment item = new OperationSegment((IEnumerable<IEdmOperation>)(object)new IEdmOperation[1] { action }, (IEdmEntitySetBase)null);
		list.Add((ODataPathSegment)(object)item);
		string text = resourceContext.Url.CreateODataLink(list);
		if (text != null)
		{
			return new Uri(text);
		}
		return null;
	}

	internal static Uri GenerateActionLink(this ResourceContext resourceContext, string bindingParameterType, string actionName)
	{
		if (resourceContext.NavigationSource is IEdmContainedEntitySet)
		{
			return null;
		}
		if (resourceContext.EdmModel == null)
		{
			return null;
		}
		IEdmModel edmModel = resourceContext.EdmModel;
		IEdmTypeReference bindingParameterType2 = ((IEdmType)(object)edmModel.FindDeclaredType(bindingParameterType)).ToEdmTypeReference(isNullable: true);
		IEdmOperation action = edmModel.FindDeclaredOperations(actionName).First();
		return resourceContext.GenerateActionLink(bindingParameterType2, action);
	}

	public static Uri GenerateFunctionLink(this ResourceContext resourceContext, IEdmOperation function)
	{
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		if (function == null)
		{
			throw Error.ArgumentNull("function");
		}
		IEdmOperationParameter val = function.Parameters.FirstOrDefault();
		if (val == null || !EdmTypeSemantics.IsEntity(val.Type))
		{
			throw Error.Argument("function", SRResources.FunctionNotBoundToEntity, ((IEdmNamedElement)function).Name);
		}
		return resourceContext.GenerateFunctionLink(ExtensionMethods.FullName(val.Type), ExtensionMethods.FullName((IEdmSchemaElement)(object)function), function.Parameters.Select((IEdmOperationParameter p) => ((IEdmNamedElement)p).Name));
	}

	internal static Uri GenerateFunctionLink(this ResourceContext resourceContext, IEdmTypeReference bindingParameterType, IEdmOperation function, IEnumerable<string> parameterNames)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		IList<ODataPathSegment> list = resourceContext.GenerateBaseODataPathSegments();
		if ((object)ExtensionMethods.EntityType(resourceContext.NavigationSource) != bindingParameterType.Definition)
		{
			list.Add((ODataPathSegment)new TypeSegment(bindingParameterType.Definition, (IEdmNavigationSource)null));
		}
		IList<OperationSegmentParameter> list2 = new List<OperationSegmentParameter>();
		foreach (string item2 in parameterNames.Skip(1))
		{
			string text = "@" + item2;
			list2.Add(new OperationSegmentParameter(item2, (object)new ConstantNode((object)text, text)));
		}
		OperationSegment item = new OperationSegment((IEnumerable<IEdmOperation>)(object)new IEdmOperation[1] { function }, (IEnumerable<OperationSegmentParameter>)list2, (IEdmEntitySetBase)null);
		list.Add((ODataPathSegment)(object)item);
		string text2 = resourceContext.Url.CreateODataLink(list);
		if (text2 != null)
		{
			return new Uri(text2);
		}
		return null;
	}

	internal static Uri GenerateFunctionLink(this ResourceContext resourceContext, string bindingParameterType, string functionName, IEnumerable<string> parameterNames)
	{
		if (resourceContext.EdmModel == null)
		{
			return null;
		}
		IEdmModel edmModel = resourceContext.EdmModel;
		IEdmTypeReference bindingParameterType2 = ((IEdmType)(object)edmModel.FindDeclaredType(bindingParameterType)).ToEdmTypeReference(isNullable: true);
		IEdmOperation function = edmModel.FindDeclaredOperations(functionName).First();
		return resourceContext.GenerateFunctionLink(bindingParameterType2, function, parameterNames);
	}

	internal static IList<ODataPathSegment> GenerateBaseODataPathSegments(this ResourceContext resourceContext)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		IList<ODataPathSegment> list = new List<ODataPathSegment>();
		if ((int)ExtensionMethods.NavigationSourceKind(resourceContext.NavigationSource) == 2)
		{
			list.Add((ODataPathSegment)new SingletonSegment((IEdmSingleton)resourceContext.NavigationSource));
		}
		else
		{
			resourceContext.GenerateBaseODataPathSegmentsForEntity(list);
		}
		return list;
	}

	private static void GenerateBaseODataPathSegmentsForNonSingletons(ODataPath path, IEdmNavigationSource navigationSource, IList<ODataPathSegment> odataPath)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		bool flag = false;
		bool flag2 = false;
		if (path != null)
		{
			ReadOnlyCollection<ODataPathSegment> segments = path.Segments;
			int count = segments.Count;
			int num = -1;
			for (int i = 0; i < count; i++)
			{
				ODataPathSegment val = segments[i];
				IEdmNavigationSource val2 = null;
				EntitySetSegment val3 = (EntitySetSegment)(object)((val is EntitySetSegment) ? val : null);
				if (val3 != null)
				{
					val2 = (IEdmNavigationSource)(object)val3.EntitySet;
				}
				NavigationPropertySegment val4 = (NavigationPropertySegment)(object)((val is NavigationPropertySegment) ? val : null);
				if (val4 != null)
				{
					val2 = val4.NavigationSource;
				}
				if (flag2)
				{
					odataPath.Add(val);
				}
				else if (val4 != null && val4.NavigationProperty.ContainsTarget)
				{
					flag2 = true;
					if (num != -1)
					{
						for (int j = num; j <= i; j++)
						{
							odataPath.Add(segments[j]);
						}
					}
				}
				if (val2 != null)
				{
					num = i;
					if (val2 == navigationSource)
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag || !flag2)
		{
			odataPath.Clear();
			IEdmContainedEntitySet val5 = (IEdmContainedEntitySet)(object)((navigationSource is IEdmContainedEntitySet) ? navigationSource : null);
			if (val5 != null)
			{
				EdmEntityContainer val6 = new EdmEntityContainer("NS", "Default");
				IEdmEntitySet val7 = (IEdmEntitySet)new EdmEntitySet((IEdmEntityContainer)(object)val6, ((IEdmNamedElement)navigationSource).Name, ExtensionMethods.EntityType(navigationSource));
				odataPath.Add((ODataPathSegment)new EntitySetSegment(val7));
			}
			else
			{
				odataPath.Add((ODataPathSegment)new EntitySetSegment((IEdmEntitySet)navigationSource));
			}
		}
	}

	private static void GenerateBaseODataPathSegmentsForEntity(this ResourceContext resourceContext, IList<ODataPathSegment> odataPath)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		GenerateBaseODataPathSegmentsForNonSingletons(resourceContext.SerializerContext.Path, resourceContext.NavigationSource, odataPath);
		IEnumerable<KeyValuePair<string, object>> entityKey = ConventionsHelpers.GetEntityKey(resourceContext);
		IEdmStructuredType structuredType = resourceContext.StructuredType;
		odataPath.Add((ODataPathSegment)new KeySegment(entityKey, (IEdmEntityType)(object)((structuredType is IEdmEntityType) ? structuredType : null), (IEdmNavigationSource)null));
	}

	private static void GenerateBaseODataPathSegmentsForFeed(this ResourceSetContext feedContext, IList<ODataPathSegment> odataPath)
	{
		GenerateBaseODataPathSegmentsForNonSingletons(feedContext.Request.ODataProperties().Path, (IEdmNavigationSource)(object)feedContext.EntitySetBase, odataPath);
	}
}
