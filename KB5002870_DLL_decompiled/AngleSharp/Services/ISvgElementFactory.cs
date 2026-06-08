using AngleSharp.Dom;
using AngleSharp.Dom.Svg;

namespace AngleSharp.Services;

internal interface ISvgElementFactory
{
	SvgElement Create(Document document, string localName, string prefix = null);
}
