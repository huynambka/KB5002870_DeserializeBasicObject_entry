using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Collections;

internal sealed class HtmlCollection<T> : IHtmlCollection<T>, IEnumerable<T>, IEnumerable where T : class, IElement
{
	private readonly IEnumerable<T> _elements;

	public T this[int index] => _elements.GetItemByIndex(index);

	public T this[string id] => _elements.GetElementById(id);

	public int Length => _elements.Count();

	public HtmlCollection(IEnumerable<T> elements)
	{
		_elements = elements;
	}

	public HtmlCollection(INode parent, bool deep = true, Predicate<T> predicate = null)
	{
		_elements = parent.GetElements(deep, predicate);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _elements.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _elements.GetEnumerator();
	}
}
