using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal static class UriEdmHelpers
{
	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Uri Parser does not need to go through the ODL behavior knob.")]
	public static IEdmSchemaType FindTypeFromModel(IEdmModel model, string qualifiedName, ODataUriResolver resolver)
	{
		return resolver.ResolveType(model, qualifiedName);
	}

	public static IEdmEnumType FindEnumTypeFromModel(IEdmModel model, string qualifiedName)
	{
		IEdmSchemaType obj = FindTypeFromModel(model, qualifiedName, ODataUriResolver.GetUriResolver(null));
		return (IEdmEnumType)(object)((obj is IEdmEnumType) ? obj : null);
	}

	public static void CheckRelatedTo(IEdmType parentType, IEdmType childType)
	{
		if (!IsRelatedTo(parentType, childType))
		{
			string p = ((parentType != null) ? ExtensionMethods.FullTypeName(parentType) : "<null>");
			throw new ODataException(Strings.MetadataBinder_HierarchyNotFollowed(ExtensionMethods.FullTypeName(childType), p));
		}
	}

	public static bool IsRelatedTo(IEdmType first, IEdmType second)
	{
		if (!EdmTypeSemantics.IsOrInheritsFrom(second, first))
		{
			return EdmTypeSemantics.IsOrInheritsFrom(first, second);
		}
		return true;
	}

	public static IEdmNavigationProperty GetNavigationPropertyFromExpandPath(ODataPath path)
	{
		NavigationPropertySegment navigationPropertySegment = null;
		foreach (ODataPathSegment item in path)
		{
			TypeSegment typeSegment = item as TypeSegment;
			navigationPropertySegment = item as NavigationPropertySegment;
			if (typeSegment == null && navigationPropertySegment == null)
			{
				throw new ODataException(Strings.ExpandItemBinder_TypeSegmentNotFollowedByPath);
			}
		}
		if (navigationPropertySegment == null)
		{
			throw new ODataException(Strings.ExpandItemBinder_TypeSegmentNotFollowedByPath);
		}
		return navigationPropertySegment.NavigationProperty;
	}

	public static IEdmType GetMostDerivedTypeFromPath(ODataPath path, IEdmType startingType)
	{
		IEdmType val = startingType;
		foreach (ODataPathSegment item in path)
		{
			if (item is TypeSegment typeSegment && EdmTypeSemantics.IsOrInheritsFrom(typeSegment.EdmType, val))
			{
				val = typeSegment.EdmType;
			}
		}
		return val;
	}

	public static bool IsStructuredCollection(this IEdmTypeReference type)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(type, "type");
		IEdmCollectionTypeReference val = (IEdmCollectionTypeReference)(object)((type is IEdmCollectionTypeReference) ? type : null);
		if (val != null)
		{
			return EdmTypeSemantics.IsStructured(ExtensionMethods.ElementType(val));
		}
		return false;
	}

	public static IEdmStructuredTypeReference GetTypeReference(this IEdmStructuredType structuredType)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		IEdmEntityType val = (IEdmEntityType)(object)((structuredType is IEdmEntityType) ? structuredType : null);
		if (val != null)
		{
			return (IEdmStructuredTypeReference)new EdmEntityTypeReference(val, false);
		}
		return (IEdmStructuredTypeReference)new EdmComplexTypeReference((IEdmComplexType)(object)((structuredType is IEdmComplexType) ? structuredType : null), false);
	}

	public static bool IsBindingTypeValid(IEdmType bindingType)
	{
		if (bindingType != null && !bindingType.IsEntityOrEntityCollectionType())
		{
			return bindingType.IsODataComplexTypeKind();
		}
		return true;
	}
}
