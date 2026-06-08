using System;
using System.Collections.Generic;
using System.Diagnostics;
using AngleSharp.Dom;
using AngleSharp.Html;

namespace AngleSharp.Extensions;

[DebuggerStepThrough]
internal static class CollectionExtensions
{
	public static IEnumerable<T> Concat<T>(this IEnumerable<T> items, T element)
	{
		foreach (T item in items)
		{
			yield return item;
		}
		yield return element;
	}

	public static IEnumerable<T> GetElements<T>(this INode parent, bool deep = true, Predicate<T> predicate = null) where T : class, INode
	{
		predicate = predicate ?? ((Predicate<T>)((T m) => true));
		if (!deep)
		{
			return parent.GetDescendendElements(predicate);
		}
		return parent.GetAllElements(predicate);
	}

	public static T GetItemByIndex<T>(this IEnumerable<T> items, int index)
	{
		if (index >= 0)
		{
			int num = 0;
			foreach (T item in items)
			{
				if (num++ == index)
				{
					return item;
				}
			}
		}
		throw new ArgumentOutOfRangeException("index");
	}

	public static IElement GetElementById(this INodeList children, string id)
	{
		for (int i = 0; i < children.Length; i++)
		{
			if (children[i] is IElement element)
			{
				if (element.Id.Is(id))
				{
					return element;
				}
				IElement elementById = element.ChildNodes.GetElementById(id);
				if (elementById != null)
				{
					return elementById;
				}
			}
		}
		return null;
	}

	public static void GetElementsByName(this INodeList children, string name, List<IElement> result)
	{
		for (int i = 0; i < children.Length; i++)
		{
			if (children[i] is IElement element)
			{
				if (element.GetAttribute(null, AttributeNames.Name).Is(name))
				{
					result.Add(element);
				}
				element.ChildNodes.GetElementsByName(name, result);
			}
		}
	}

	public static bool Accepts(this FilterSettings filter, INode node)
	{
		return node.NodeType switch
		{
			NodeType.Attribute => filter.HasFlag(FilterSettings.Attribute), 
			NodeType.CharacterData => filter.HasFlag(FilterSettings.CharacterData), 
			NodeType.Comment => filter.HasFlag(FilterSettings.Comment), 
			NodeType.Document => filter.HasFlag(FilterSettings.Document), 
			NodeType.DocumentFragment => filter.HasFlag(FilterSettings.DocumentFragment), 
			NodeType.DocumentType => filter.HasFlag(FilterSettings.DocumentType), 
			NodeType.Element => filter.HasFlag(FilterSettings.Element), 
			NodeType.Entity => filter.HasFlag(FilterSettings.Entity), 
			NodeType.EntityReference => filter.HasFlag(FilterSettings.EntityReference), 
			NodeType.ProcessingInstruction => filter.HasFlag(FilterSettings.ProcessingInstruction), 
			NodeType.Notation => filter.HasFlag(FilterSettings.Notation), 
			NodeType.Text => filter.HasFlag(FilterSettings.Text), 
			_ => filter == FilterSettings.All, 
		};
	}

	public static IEnumerable<T> GetElements<T>(this INode parent, FilterSettings filter) where T : class, INode
	{
		return parent.GetElements(deep: true, (T node) => filter.Accepts(node));
	}

	public static T GetElementById<T>(this IEnumerable<T> elements, string id) where T : class, IElement
	{
		foreach (T element in elements)
		{
			if (element.Id.Is(id))
			{
				return element;
			}
		}
		foreach (T element2 in elements)
		{
			if (element2.GetAttribute(null, AttributeNames.Name).Is(id))
			{
				return element2;
			}
		}
		return null;
	}

	private static IEnumerable<T> GetAllElements<T>(this INode parent, Predicate<T> predicate) where T : class, INode
	{
		for (int i = 0; i < parent.ChildNodes.Length; i++)
		{
			if (parent.ChildNodes[i] is T val && predicate(val))
			{
				yield return val;
			}
			foreach (T allElement in parent.ChildNodes[i].GetAllElements(predicate))
			{
				yield return allElement;
			}
		}
	}

	private static IEnumerable<T> GetDescendendElements<T>(this INode parent, Predicate<T> predicate) where T : class, INode
	{
		for (int i = 0; i < parent.ChildNodes.Length; i++)
		{
			if (parent.ChildNodes[i] is T val && predicate(val))
			{
				yield return val;
			}
		}
	}
}
