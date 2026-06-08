using System.Collections;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter;

internal static class EdmObjectHelper
{
	public static IEdmObject ConvertToEdmObject(this IEnumerable enumerable, IEdmCollectionTypeReference collectionType)
	{
		IEdmTypeReference val = ExtensionMethods.ElementType(collectionType);
		if (EdmTypeSemantics.IsEntity(val))
		{
			EdmEntityObjectCollection edmEntityObjectCollection = new EdmEntityObjectCollection(collectionType);
			{
				foreach (EdmEntityObject item4 in enumerable)
				{
					edmEntityObjectCollection.Add(item4);
				}
				return edmEntityObjectCollection;
			}
		}
		if (EdmTypeSemantics.IsComplex(val))
		{
			EdmComplexObjectCollection edmComplexObjectCollection = new EdmComplexObjectCollection(collectionType);
			{
				foreach (EdmComplexObject item5 in enumerable)
				{
					edmComplexObjectCollection.Add(item5);
				}
				return edmComplexObjectCollection;
			}
		}
		if (EdmTypeSemantics.IsEnum(val))
		{
			EdmEnumObjectCollection edmEnumObjectCollection = new EdmEnumObjectCollection(collectionType);
			{
				foreach (EdmEnumObject item6 in enumerable)
				{
					edmEnumObjectCollection.Add(item6);
				}
				return edmEnumObjectCollection;
			}
		}
		return null;
	}
}
