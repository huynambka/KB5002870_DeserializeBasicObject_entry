using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSPageRule")]
public interface ICssPageRule : ICssRule, ICssNode, IStyleFormattable
{
	[DomName("selectorText")]
	string SelectorText { get; set; }

	[DomName("style")]
	[DomPutForwards("cssText")]
	ICssStyleDeclaration Style { get; }
}
