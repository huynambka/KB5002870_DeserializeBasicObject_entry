using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal static class ReaderUtils
{
	internal static EdmTypeKind GetExpectedTypeKind(IEdmTypeReference expectedTypeReference, bool enablePrimitiveTypeConversion)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		IEdmType definition;
		if (expectedTypeReference == null || (definition = expectedTypeReference.Definition) == null)
		{
			return (EdmTypeKind)0;
		}
		EdmTypeKind typeKind = definition.TypeKind;
		if (!enablePrimitiveTypeConversion && (int)typeKind == 1 && !definition.IsStream())
		{
			return (EdmTypeKind)0;
		}
		return typeKind;
	}

	internal static ODataResource CreateNewResource()
	{
		ODataResource oDataResource = new ODataResource();
		oDataResource.Properties = new ReadOnlyEnumerable<ODataProperty>();
		return oDataResource;
	}

	internal static void CheckForDuplicateNestedResourceInfoNameAndSetAssociationLink(PropertyAndAnnotationCollector propertyAndAnnotationCollector, ODataNestedResourceInfo nestedResourceInfo)
	{
		Uri uri = propertyAndAnnotationCollector.ValidatePropertyUniquenessAndGetAssociationLink(nestedResourceInfo);
		if (uri != null && nestedResourceInfo.AssociationLinkUrl == null)
		{
			nestedResourceInfo.AssociationLinkUrl = uri;
		}
	}

	internal static void CheckForDuplicateAssociationLinkAndUpdateNestedResourceInfo(PropertyAndAnnotationCollector propertyAndAnnotationCollector, string associationLinkName, Uri associationLinkUrl)
	{
		ODataNestedResourceInfo oDataNestedResourceInfo = propertyAndAnnotationCollector.ValidatePropertyOpenForAssociationLinkAndGetNestedResourceInfo(associationLinkName, associationLinkUrl);
		if (oDataNestedResourceInfo != null && oDataNestedResourceInfo.AssociationLinkUrl == null && associationLinkUrl != null)
		{
			oDataNestedResourceInfo.AssociationLinkUrl = associationLinkUrl;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "Ignoring violation because of Debug.Assert.")]
	internal static string GetExpectedPropertyName(IEdmStructuralProperty expectedProperty)
	{
		if (expectedProperty == null)
		{
			return null;
		}
		return ((IEdmNamedElement)expectedProperty).Name;
	}

	internal static string RemovePrefixOfTypeName(string typeName)
	{
		string result = typeName;
		if (!string.IsNullOrEmpty(typeName) && typeName.StartsWith("#", StringComparison.Ordinal))
		{
			result = typeName.Substring("#".Length);
		}
		return result;
	}

	internal static string AddEdmPrefixOfTypeName(string typeName)
	{
		if (!string.IsNullOrEmpty(typeName))
		{
			string collectionItemTypeName = EdmLibraryExtensions.GetCollectionItemTypeName(typeName);
			if (collectionItemTypeName == null)
			{
				IEdmSchemaType val = EdmLibraryExtensions.ResolvePrimitiveTypeName(typeName);
				if (val != null)
				{
					return ExtensionMethods.FullName((IEdmSchemaElement)(object)val);
				}
			}
			else
			{
				IEdmSchemaType val2 = EdmLibraryExtensions.ResolvePrimitiveTypeName(collectionItemTypeName);
				if (val2 != null)
				{
					return EdmLibraryExtensions.GetCollectionTypeName(ExtensionMethods.FullName((IEdmSchemaElement)(object)val2));
				}
			}
		}
		return typeName;
	}
}
