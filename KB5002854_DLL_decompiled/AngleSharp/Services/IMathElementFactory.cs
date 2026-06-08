using AngleSharp.Dom;
using AngleSharp.Dom.Mathml;

namespace AngleSharp.Services;

internal interface IMathElementFactory
{
	MathElement Create(Document document, string localName, string prefix = null);
}
