using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("MediaQueryList")]
public interface IMediaQueryList : IEventTarget
{
	[DomName("media")]
	string MediaText { get; }

	IMediaList Media { get; }

	[DomName("matches")]
	bool IsMatched { get; }

	[DomName("onchange")]
	event DomEventHandler Changed;
}
