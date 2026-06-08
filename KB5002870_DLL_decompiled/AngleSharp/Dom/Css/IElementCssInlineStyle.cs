using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("ElementCSSInlineStyle")]
[DomNoInterfaceObject]
public interface IElementCssInlineStyle
{
	[DomName("style")]
	[DomPutForwards("cssText")]
	ICssStyleDeclaration Style { get; }
}
