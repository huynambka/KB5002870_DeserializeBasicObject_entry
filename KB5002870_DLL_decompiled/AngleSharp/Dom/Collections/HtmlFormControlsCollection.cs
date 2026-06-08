using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AngleSharp.Dom.Html;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Collections;

internal sealed class HtmlFormControlsCollection : IHtmlFormControlsCollection, IHtmlCollection<IHtmlElement>, IEnumerable<IHtmlElement>, IEnumerable
{
	private readonly IEnumerable<HtmlFormControlElement> _elements;

	public int Length => _elements.Count();

	public HtmlFormControlElement this[int index] => _elements.GetItemByIndex(index);

	public HtmlFormControlElement this[string id] => _elements.GetElementById(id);

	IHtmlElement IHtmlCollection<IHtmlElement>.this[int index] => this[index];

	IHtmlElement IHtmlCollection<IHtmlElement>.this[string id] => this[id];

	public HtmlFormControlsCollection(IElement form, IElement root = null)
	{
		if (root == null)
		{
			root = form.Owner.DocumentElement;
		}
		_elements = from m in root.GetElements<HtmlFormControlElement>()
			where (m.Form == form && (!(m is IHtmlInputElement htmlInputElement) || !htmlInputElement.Type.Is(InputTypeNames.Image))) ? true : false
			select m;
	}

	public IEnumerator<HtmlFormControlElement> GetEnumerator()
	{
		return _elements.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _elements.GetEnumerator();
	}

	IEnumerator<IHtmlElement> IEnumerable<IHtmlElement>.GetEnumerator()
	{
		return _elements.GetEnumerator();
	}
}
