using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlLegendElement : HtmlElement, IHtmlLegendElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public IHtmlFormElement Form
	{
		get
		{
			if (base.Parent is HtmlFieldSetElement htmlFieldSetElement)
			{
				return htmlFieldSetElement.Form;
			}
			return null;
		}
	}

	public HtmlLegendElement(Document owner, string prefix = null)
		: base(owner, TagNames.Legend, prefix)
	{
	}
}
