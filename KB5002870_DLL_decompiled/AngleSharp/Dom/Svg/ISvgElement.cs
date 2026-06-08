using AngleSharp.Attributes;
using AngleSharp.Dom.Css;

namespace AngleSharp.Dom.Svg;

[DomName("SVGElement")]
public interface ISvgElement : IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle
{
}
