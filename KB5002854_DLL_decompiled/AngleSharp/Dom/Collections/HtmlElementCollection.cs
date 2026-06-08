using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Collections;

internal sealed class HtmlElementCollection : IHtmlCollection<IElement>, IEnumerable<IElement>, IEnumerable
{
	private readonly IEnumerable<IElement> _elements;

	public IElement this[int index] => _elements.GetItemByIndex(index);

	public IElement this[string id] => _elements.GetElementById(id);

	public int Length => _elements.Count();

	public HtmlElementCollection(INode parent, bool deep = true, Predicate<IElement> predicate = null)
	{
		_elements = parent.GetElements(deep, predicate);
	}

	public HtmlElementCollection(IEnumerable<IElement> elements)
	{
		_elements = elements;
	}

	public IEnumerator<IElement> GetEnumerator()
	{
		return _elements.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _elements.GetEnumerator();
	}
}
