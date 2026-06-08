using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Collections;

internal sealed class HtmlAllCollection : IHtmlAllCollection, IHtmlCollection<IElement>, IEnumerable<IElement>, IEnumerable
{
	private readonly IEnumerable<IElement> _elements;

	public IElement this[int index] => _elements.GetItemByIndex(index);

	public IElement this[string id] => _elements.GetElementById(id);

	public int Length => _elements.Count();

	public HtmlAllCollection(IDocument document)
	{
		_elements = document.GetElements<IElement>();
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
