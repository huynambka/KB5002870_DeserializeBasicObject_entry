using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSMarginRule")]
public interface ICssMarginRule : ICssRule, ICssNode, IStyleFormattable
{
	[DomName("name")]
	string Name { get; }

	[DomName("style")]
	[DomPutForwards("cssText")]
	ICssStyleDeclaration Style { get; }
}
