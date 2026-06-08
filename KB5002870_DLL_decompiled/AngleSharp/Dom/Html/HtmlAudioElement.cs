using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Dom.Media;
using AngleSharp.Html;
using AngleSharp.Services.Media;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlAudioElement : HtmlMediaElement<IAudioInfo>, IHtmlAudioElement, IHtmlMediaElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IMediaController, ILoadableElement
{
	private IAudioTrackList _audios;

	public override IAudioTrackList AudioTracks => _audios;

	public HtmlAudioElement(Document owner, string prefix = null)
		: base(owner, TagNames.Audio, prefix)
	{
		_audios = null;
	}
}
