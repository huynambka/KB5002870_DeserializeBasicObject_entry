using AngleSharp.Attributes;
using AngleSharp.Dom.Css;

namespace AngleSharp.Dom;

[DomName("StyleSheet")]
public interface IStyleSheet : IStyleFormattable
{
	[DomName("type")]
	string Type { get; }

	[DomName("href")]
	string Href { get; }

	[DomName("ownerNode")]
	IElement OwnerNode { get; }

	[DomName("title")]
	string Title { get; }

	[DomName("media")]
	[DomPutForwards("mediaText")]
	IMediaList Media { get; }

	[DomName("disabled")]
	bool IsDisabled { get; set; }
}
