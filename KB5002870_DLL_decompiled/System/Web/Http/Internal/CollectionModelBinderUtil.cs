using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.Internal;

internal static class CollectionModelBinderUtil
{
	internal static void CreateOrReplaceCollection<TElement>(ModelBindingContext bindingContext, IEnumerable<TElement> incomingElements, Func<ICollection<TElement>> creator)
	{
		ICollection<TElement> collection = bindingContext.Model as ICollection<TElement>;
		if (collection == null || collection.IsReadOnly)
		{
			collection = (ICollection<TElement>)(bindingContext.Model = creator());
		}
		collection.Clear();
		foreach (TElement incomingElement in incomingElements)
		{
			collection.Add(incomingElement);
		}
	}

	internal static void CreateOrReplaceDictionary<TKey, TValue>(ModelBindingContext bindingContext, IEnumerable<KeyValuePair<TKey, TValue>> incomingElements, Func<IDictionary<TKey, TValue>> creator)
	{
		IDictionary<TKey, TValue> dictionary = bindingContext.Model as IDictionary<TKey, TValue>;
		if (dictionary == null || dictionary.IsReadOnly)
		{
			dictionary = (IDictionary<TKey, TValue>)(bindingContext.Model = creator());
		}
		dictionary.Clear();
		foreach (KeyValuePair<TKey, TValue> incomingElement in incomingElements)
		{
			if (incomingElement.Key != null)
			{
				dictionary[incomingElement.Key] = incomingElement.Value;
			}
		}
	}

	internal static IModelBinder GetGenericBinder(Type supportedInterfaceType, Type newInstanceType, Type openBinderType, Type modelType)
	{
		Type[] genericBinderTypeArgs = GetGenericBinderTypeArgs(supportedInterfaceType, modelType);
		if (genericBinderTypeArgs == null)
		{
			return null;
		}
		Type c = newInstanceType.MakeGenericType(genericBinderTypeArgs);
		if (!modelType.IsAssignableFrom(c))
		{
			return null;
		}
		Type type = openBinderType.MakeGenericType(genericBinderTypeArgs);
		return (IModelBinder)Activator.CreateInstance(type);
	}

	internal static Type[] GetGenericBinderTypeArgs(Type supportedInterfaceType, Type modelType)
	{
		if (!modelType.IsGenericType || modelType.IsGenericTypeDefinition)
		{
			return null;
		}
		Type[] genericArguments = modelType.GetGenericArguments();
		if (genericArguments.Length != supportedInterfaceType.GetGenericArguments().Length)
		{
			return null;
		}
		return genericArguments;
	}

	internal static IEnumerable<string> GetIndexNamesFromValueProviderResult(ValueProviderResult valueProviderResultIndex)
	{
		IEnumerable<string> result = null;
		if (valueProviderResultIndex != null)
		{
			string[] array = (string[])valueProviderResultIndex.ConvertTo(typeof(string[]));
			if (array != null && array.Length > 0)
			{
				result = array;
			}
		}
		return result;
	}

	internal static IEnumerable<string> GetZeroBasedIndexes()
	{
		int i = 0;
		while (true)
		{
			yield return i.ToString(CultureInfo.InvariantCulture);
			i++;
		}
	}
}
