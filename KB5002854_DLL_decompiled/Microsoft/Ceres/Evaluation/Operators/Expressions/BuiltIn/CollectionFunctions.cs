using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class CollectionFunctions
{
	[FunctionInfo("Gets the number of elements in a list.")]
	[Groups("Collections")]
	public static int? Count<TElement>(IList<TElement> list)
	{
		return list?.Count;
	}

	[FunctionInfo("Gets the number of elements in a dictionary.")]
	[Groups("Collections")]
	public static int? DictionaryCount<TKey, TValue>(IDictionary<TKey, TValue> dictionary)
	{
		return dictionary?.Count;
	}

	[FunctionInfo("Gets the number of elements in a list.")]
	[Groups("Collections")]
	public static TElement Item<TElement>(IList<TElement> list, int? index)
	{
		if (list == null || !index.HasValue)
		{
			return default(TElement);
		}
		return list[index.Value];
	}

	[FunctionInfo("Add an element to a list.")]
	[Groups("Collections")]
	public static IList<TElement> Add<TElement>(IList<TElement> list, TElement element)
	{
		if (list == null)
		{
			list = new List<TElement>();
		}
		list.Add(element);
		return list;
	}

	[FunctionInfo("Add an element to a list.")]
	[Groups("Collections")]
	public static IList<TElement> Add<TElement>(IList list, TElement element)
	{
		return Add((IList<TElement>)list, element);
	}

	[FunctionInfo("Set an item in the list.")]
	[Groups("Collections")]
	public static IList<TElement> SetItem<TElement>(IList<TElement> list, int? index, TElement element)
	{
		if (list == null || !index.HasValue)
		{
			return null;
		}
		list[index.Value] = element;
		return list;
	}

	[FunctionInfo("Clear a list.")]
	[Groups("Collections")]
	public static IList<TElement> Clear<TElement>(IList<TElement> list)
	{
		if (list == null)
		{
			return null;
		}
		list.Clear();
		return list;
	}

	[FunctionInfo("Remove an element from a list.")]
	[Groups("Collections")]
	public static IList<TElement> Remove<TElement>(IList<TElement> list, int? item)
	{
		if (list == null || !item.HasValue)
		{
			return null;
		}
		list.RemoveAt(item.Value);
		return list;
	}

	[FunctionInfo("Create a list.")]
	[Groups("Collections")]
	public static IList CreateEmptyList(string elementType)
	{
		if (elementType == null)
		{
			return null;
		}
		ITypeDescriptor type = TypeRegistry.Singleton.GetType((Uri)null, elementType);
		Type typeFromHandle = typeof(List<>);
		Type type2 = typeFromHandle.MakeGenericType(type.ValueType);
		object obj = type2.GetConstructor(new Type[0]).Invoke(new object[0]);
		return (IList)obj;
	}

	[FunctionInfo("Create a list.")]
	[Groups("Collections")]
	public static IList<TElement> CreateList<TElement>(TElement value)
	{
		List<TElement> list = new List<TElement>();
		list.Add(value);
		return list;
	}

	[FunctionInfo("Create a list from a string.")]
	[Groups("Collections")]
	public static IList<string> ToList(string value, string delimiter)
	{
		if (value == null || string.IsNullOrEmpty(delimiter))
		{
			return null;
		}
		return new List<string>(value.Split(new string[1] { delimiter }, StringSplitOptions.None));
	}

	[FunctionInfo("Checks whether a list contains a given object.")]
	[Groups("Collections")]
	public static bool? ListContains<T>(IList<T> list, T obj)
	{
		return list?.Contains(obj);
	}

	[FunctionInfo("Update an item in the list.")]
	[Groups("Collections")]
	public static IList<TElement> Update<TElement>(IList<TElement> list, TElement oldValue, TElement newValue)
	{
		if (list == null)
		{
			return null;
		}
		if (list.Contains(oldValue))
		{
			list[list.IndexOf(oldValue)] = newValue;
		}
		return list;
	}

	[FunctionInfo("Remove duplicate entries in a list.")]
	[Groups("Collections")]
	public static IList<TElement> Distinct<TElement>(IList<TElement> list)
	{
		return list?.Distinct().ToList();
	}
}
