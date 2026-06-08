using AngleSharp.Dom.Collections;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlFieldSetElement : HtmlFormControlElement, IHtmlFieldSetElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IValidation
{
	private HtmlFormControlsCollection _elements;

	public string Type => TagNames.Fieldset;

	public IHtmlFormControlsCollection Elements => _elements ?? (_elements = new HtmlFormControlsCollection(base.Form, this));

	public HtmlFieldSetElement(Document owner, string prefix = null)
		: base(owner, TagNames.Fieldset, prefix)
	{
	}

	protected override bool IsFieldsetDisabled()
	{
		return false;
	}

	protected override bool CanBeValidated()
	{
		return true;
	}
}
