using AngleSharp.Attributes;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Dom.Media;

namespace AngleSharp.Dom.Html;

[DomName("HTMLVideoElement")]
public interface IHtmlVideoElement : IHtmlMediaElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IMediaController, ILoadableElement
{
	[DomName("width")]
	int DisplayWidth { get; set; }

	[DomName("height")]
	int DisplayHeight { get; set; }

	[DomName("videoWidth")]
	int OriginalWidth { get; }

	[DomName("videoHeight")]
	int OriginalHeight { get; }

	[DomName("poster")]
	string Poster { get; set; }
}
