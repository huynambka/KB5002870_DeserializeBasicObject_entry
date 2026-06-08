using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Dom.Media;

namespace AngleSharp.Dom.Html;

[DomName("HTMLTrackElement")]
public interface IHtmlTrackElement : IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	[DomName("kind")]
	string Kind { get; set; }

	[DomName("src")]
	string Source { get; set; }

	[DomName("srclang")]
	string SourceLanguage { get; set; }

	[DomName("label")]
	string Label { get; set; }

	[DomName("default")]
	bool IsDefault { get; set; }

	[DomName("readyState")]
	TrackReadyState ReadyState { get; }

	[DomName("track")]
	ITextTrack Track { get; }
}
