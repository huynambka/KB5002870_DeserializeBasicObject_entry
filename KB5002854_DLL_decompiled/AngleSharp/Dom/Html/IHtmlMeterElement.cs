using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Html;

[DomName("HTMLMeterElement")]
public interface IHtmlMeterElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, ILabelabelElement
{
	[DomName("value")]
	double Value { get; set; }

	[DomName("min")]
	double Minimum { get; set; }

	[DomName("max")]
	double Maximum { get; set; }

	[DomName("low")]
	double Low { get; set; }

	[DomName("high")]
	double High { get; set; }

	[DomName("optimum")]
	double Optimum { get; set; }
}
