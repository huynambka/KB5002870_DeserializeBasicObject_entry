using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSImportRule")]
public interface ICssImportRule : ICssRule, ICssNode, IStyleFormattable
{
	[DomName("href")]
	string Href { get; }

	[DomName("media")]
	[DomPutForwards("mediaText")]
	IMediaList Media { get; }

	[DomName("styleSheet")]
	ICssStyleSheet Sheet { get; }
}
