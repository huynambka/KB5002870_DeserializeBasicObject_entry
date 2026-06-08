using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

internal static class CollectionDeserializationHelpers
{
	private static readonly Type[] _emptyTypeArray = new Type[0];

	private static readonly object[] _emptyObjectArray = new object[0];

	private static readonly MethodInfo _toArrayMethodInfo = typeof(Enumerable).GetMethod("ToArray");

	public static void AddToCollection(this IEnumerable items, IEnumerable collection, Type elementType, Type resourceType, string propertyName, Type propertyType)
	{
		MethodInfo methodInfo = null;
		IList list = collection as IList;
		if (list == null)
		{
			methodInfo = collection.GetType().GetMethod("Add", new Type[1] { elementType });
			if (methodInfo == null)
			{
				string message = Error.Format(SRResources.CollectionShouldHaveAddMethod, propertyType.FullName, propertyName, resourceType.FullName);
				throw new SerializationException(message);
			}
		}
		else if (list.GetType().IsArray)
		{
			string message2 = Error.Format(SRResources.GetOnlyCollectionCannotBeArray, propertyName, resourceType.FullName);
			throw new SerializationException(message2);
		}
		items.AddToCollectionCore(collection, elementType, list, methodInfo);
	}

	public static void AddToCollection(this IEnumerable items, IEnumerable collection, Type elementType, string paramName, Type paramType)
	{
		MethodInfo methodInfo = null;
		IList list = collection as IList;
		if (list == null)
		{
			methodInfo = collection.GetType().GetMethod("Add", new Type[1] { elementType });
			if (methodInfo == null)
			{
				string message = Error.Format(SRResources.CollectionParameterShouldHaveAddMethod, paramType, paramName);
				throw new SerializationException(message);
			}
		}
		items.AddToCollectionCore(collection, elementType, list, methodInfo);
	}

	private static void AddToCollectionCore(this IEnumerable items, IEnumerable collection, Type elementType, IList list, MethodInfo addMethod)
	{
		EdmLibHelpers.IsNonstandardEdmPrimitive(elementType, out var isNonstandardEdmPrimitive);
		foreach (object item in items)
		{
			object obj = item;
			if (isNonstandardEdmPrimitive && obj != null)
			{
				obj = EdmPrimitiveHelpers.ConvertPrimitiveValue(obj, elementType);
			}
			if (list != null)
			{
				list.Add(obj);
				continue;
			}
			addMethod.Invoke(collection, new object[1] { obj });
		}
	}

	public static void Clear(this IEnumerable collection, string propertyName, Type resourceType)
	{
		MethodInfo method = collection.GetType().GetMethod("Clear", _emptyTypeArray);
		if (method == null)
		{
			string message = Error.Format(SRResources.CollectionShouldHaveClearMethod, collection.GetType().FullName, propertyName, resourceType.FullName);
			throw new SerializationException(message);
		}
		method.Invoke(collection, _emptyObjectArray);
	}

	public static bool TryCreateInstance(Type collectionType, IEdmCollectionTypeReference edmCollectionType, Type elementType, out IEnumerable instance)
	{
		if (collectionType == typeof(EdmComplexObjectCollection))
		{
			instance = new EdmComplexObjectCollection(edmCollectionType);
			return true;
		}
		if (collectionType == typeof(EdmEntityObjectCollection))
		{
			instance = new EdmEntityObjectCollection(edmCollectionType);
			return true;
		}
		if (collectionType == typeof(EdmEnumObjectCollection))
		{
			instance = new EdmEnumObjectCollection(edmCollectionType);
			return true;
		}
		if (collectionType.IsGenericType)
		{
			Type genericTypeDefinition = collectionType.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(IEnumerable<>) || genericTypeDefinition == typeof(ICollection<>) || genericTypeDefinition == typeof(IList<>))
			{
				instance = Activator.CreateInstance(typeof(List<>).MakeGenericType(elementType)) as IEnumerable;
				return true;
			}
		}
		if (collectionType.IsArray)
		{
			instance = Activator.CreateInstance(typeof(List<>).MakeGenericType(elementType)) as IEnumerable;
			return true;
		}
		if (collectionType.GetConstructor(Type.EmptyTypes) != null && !collectionType.IsAbstract)
		{
			instance = Activator.CreateInstance(collectionType) as IEnumerable;
			return true;
		}
		instance = null;
		return false;
	}

	public static IEnumerable ToArray(IEnumerable value, Type elementType)
	{
		return _toArrayMethodInfo.MakeGenericMethod(elementType).Invoke(null, new object[1] { value }) as IEnumerable;
	}
}
