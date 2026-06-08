using AngleSharp.Dom;
using AngleSharp.Dom.Html;

namespace AngleSharp.Services;

internal interface IHtmlElementFactory
{
	HtmlElement Create(Document document, string localName, string prefix = null);
}
