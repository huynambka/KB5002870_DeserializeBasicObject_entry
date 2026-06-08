using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Network;
using AngleSharp.Network.RequestProcessors;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlImageElement : HtmlElement, IHtmlImageElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, ILoadableElement
{
	private readonly ImageRequestProcessor _request;

	public IDownload CurrentDownload
	{
		get
		{
			if (_request == null)
			{
				return null;
			}
			return _request.Download;
		}
	}

	public string ActualSource
	{
		get
		{
			if (!IsCompleted)
			{
				return string.Empty;
			}
			return _request.Source;
		}
	}

	public string SourceSet
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.SrcSet);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.SrcSet, value);
		}
	}

	public string Sizes
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Sizes);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Sizes, value);
		}
	}

	public string Source
	{
		get
		{
			return this.GetUrlAttribute(AttributeNames.Src);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Src, value);
		}
	}

	public string AlternativeText
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Alt);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Alt, value);
		}
	}

	public string CrossOrigin
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.CrossOrigin);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.CrossOrigin, value);
		}
	}

	public string UseMap
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.UseMap);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.UseMap, value);
		}
	}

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
			if (_request == null)
			{
				return 0;
			}
			return _request.Width;
		}
	}

	public int OriginalHeight
	{
		get
		{
			if (_request == null)
			{
				return 0;
			}
			return _request.Height;
		}
	}

	public bool IsCompleted
	{
		get
		{
			if (_request != null)
			{
				return _request.IsReady;
			}
			return false;
		}
	}

	public bool IsMap
	{
		get
		{
			return this.HasOwnAttribute(AttributeNames.IsMap);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.IsMap, value ? string.Empty : null);
		}
	}

	static HtmlImageElement()
	{
		Element.RegisterCallback(AttributeNames.Src, delegate(HtmlImageElement element, string value)
		{
			element.UpdateSource();
		});
		Element.RegisterCallback(AttributeNames.SrcSet, delegate(HtmlImageElement element, string value)
		{
			element.UpdateSource();
		});
		Element.RegisterCallback(AttributeNames.Sizes, delegate(HtmlImageElement element, string value)
		{
			element.UpdateSource();
		});
		Element.RegisterCallback(AttributeNames.CrossOrigin, delegate(HtmlImageElement element, string value)
		{
			element.UpdateSource();
		});
	}

	public HtmlImageElement(Document owner, string prefix = null)
		: base(owner, TagNames.Img, prefix, NodeFlags.SelfClosing | NodeFlags.Special)
	{
		_request = ImageRequestProcessor.Create(this);
	}

	internal override void SetupElement()
	{
		base.SetupElement();
		UpdateSource();
	}

	private void UpdateSource()
	{
		Url imageCandidate = this.GetImageCandidate();
		this.Process(_request, imageCandidate);
	}
}
