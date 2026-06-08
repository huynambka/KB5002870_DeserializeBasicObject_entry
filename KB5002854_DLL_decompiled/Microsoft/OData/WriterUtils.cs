using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal static class WriterUtils
{
	internal static string RemoveEdmPrefixFromTypeName(string typeName)
	{
		if (!string.IsNullOrEmpty(typeName))
		{
			string collectionItemTypeName = EdmLibraryExtensions.GetCollectionItemTypeName(typeName);
			if (collectionItemTypeName == null)
			{
				IEdmSchemaType val = EdmLibraryExtensions.ResolvePrimitiveTypeName(typeName);
				if (val != null)
				{
					return ExtensionMethods.ShortQualifiedName((IEdmSchemaElement)(object)val);
				}
			}
			else
			{
				IEdmSchemaType val2 = EdmLibraryExtensions.ResolvePrimitiveTypeName(collectionItemTypeName);
				if (val2 != null)
				{
					return EdmLibraryExtensions.GetCollectionTypeName(ExtensionMethods.ShortQualifiedName((IEdmSchemaElement)(object)val2));
				}
			}
		}
		return typeName;
	}
}
