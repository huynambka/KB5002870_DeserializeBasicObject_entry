using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Dom.Media;
using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Services.Media;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlVideoElement : HtmlMediaElement<IVideoInfo>, IHtmlVideoElement, IHtmlMediaElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, IMediaController, ILoadableElement
{
	private IVideoTrackList _videos;

	public override IVideoTrackList VideoTracks => _videos;

	public int DisplayWidth
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Width).ToInteger(OriginalWidth);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Width, value.ToString());
		}
	}

	public int DisplayHeight
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Height).ToInteger(OriginalHeight);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Height, value.ToString());
		}
	}

	public int OriginalWidth
	{
		get
		{
			if (base.Media == null)
			{
				return 0;
			}
			return base.Media.Width;
		}
	}

	public int OriginalHeight
	{
		get
		{
			if (base.Media == null)
			{
				return 0;
			}
			return base.Media.Height;
		}
	}

	public string Poster
	{
		get
		{
			return this.GetUrlAttribute(AttributeNames.Poster);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Poster, value);
		}
	}

	public HtmlVideoElement(Document owner, string prefix = null)
		: base(owner, TagNames.Video, prefix)
	{
		_videos = null;
	}
}
