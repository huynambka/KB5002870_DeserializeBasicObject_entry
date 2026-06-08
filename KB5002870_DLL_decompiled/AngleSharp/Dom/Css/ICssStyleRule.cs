using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSStyleRule")]
public interface ICssStyleRule : ICssRule, ICssNode, IStyleFormattable
{
	[DomName("selectorText")]
	string SelectorText { get; set; }

	[DomName("style")]
	[DomPutForwards("cssText")]
	ICssStyleDeclaration Style { get; }

	ISelector Selector { get; set; }
}
