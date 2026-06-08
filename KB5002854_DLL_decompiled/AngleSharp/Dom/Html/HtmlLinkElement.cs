using System.Threading.Tasks;
using AngleSharp.Dom.Collections;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Html.LinkRels;
using AngleSharp.Network;
using AngleSharp.Services;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlLinkElement : HtmlElement, IHtmlLinkElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, ILinkStyle, ILinkImport, ILoadableElement
{
	private BaseLinkRelation _relation;

	private TokenList _relList;

	private SettableTokenList _sizes;

	internal bool IsVisited { get; set; }

	internal bool IsActive { get; set; }

	public IDownload CurrentDownload => ((_relation != null) ? _relation.Processor : null)?.Download;

	public string Href
	{
		get
		{
			return this.GetUrlAttribute(AttributeNames.Href);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Href, value);
		}
	}

	public string TargetLanguage
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.HrefLang);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.HrefLang, value);
		}
	}

	public string Charset
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Charset);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Charset, value);
		}
	}

	public string Relation
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Rel);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Rel, value);
		}
	}

	public ITokenList RelationList
	{
		get
		{
			if (_relList == null)
			{
				_relList = new TokenList(this.GetOwnAttribute(AttributeNames.Rel));
				_relList.Changed += delegate(string value)
				{
					UpdateAttribute(AttributeNames.Rel, value);
				};
			}
			return _relList;
		}
	}

	public ISettableTokenList Sizes
	{
		get
		{
			if (_sizes == null)
			{
				_sizes = new SettableTokenList(this.GetOwnAttribute(AttributeNames.Sizes));
				_sizes.Changed += delegate(string value)
				{
					UpdateAttribute(AttributeNames.Sizes, value);
				};
			}
			return _sizes;
		}
	}

	public string Rev
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Rev);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Rev, value);
		}
	}

	public bool IsDisabled
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Disabled).ToBoolean();
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Disabled, value ? string.Empty : null);
		}
	}

	public string Target
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Target);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Target, value);
		}
	}

	public string Media
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Media);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Media, value);
		}
	}

	public string Type
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Type);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Type, value);
		}
	}

	public IStyleSheet Sheet
	{
		get
		{
			if (!(_relation is StyleSheetLinkRelation styleSheetLinkRelation))
			{
				return null;
			}
			return styleSheetLinkRelation.Sheet;
		}
	}

	public IDocument Import
	{
		get
		{
			if (!(_relation is ImportLinkRelation importLinkRelation))
			{
				return null;
			}
			return importLinkRelation.Import;
		}
	}

	static HtmlLinkElement()
	{
		Element.RegisterCallback(AttributeNames.Sizes, delegate(HtmlLinkElement element, string value)
		{
			element.TryUpdate(element._sizes, value);
		});
		Element.RegisterCallback(AttributeNames.Media, delegate(HtmlLinkElement element, string value)
		{
			element.UpdateMedia(value);
		});
		Element.RegisterCallback(AttributeNames.Disabled, delegate(HtmlLinkElement element, string value)
		{
			element.UpdateDisabled(value);
		});
		Element.RegisterCallback(AttributeNames.Href, delegate(HtmlLinkElement element, string value)
		{
			element.UpdateSource(value);
		});
		Element.RegisterCallback(AttributeNames.Rel, delegate(HtmlLinkElement element, string value)
		{
			element.UpdateRelation(value);
		});
	}

	public HtmlLinkElement(Document owner, string prefix = null)
		: base(owner, TagNames.Link, prefix, NodeFlags.SelfClosing | NodeFlags.Special)
	{
	}

	internal override void SetupElement()
	{
		base.SetupElement();
		string ownAttribute = this.GetOwnAttribute(AttributeNames.Rel);
		if (ownAttribute != null)
		{
			UpdateRelation(ownAttribute);
		}
	}

	private void UpdateMedia(string value)
	{
		IStyleSheet sheet = Sheet;
		if (sheet != null)
		{
			sheet.Media.MediaText = value;
		}
	}

	private void UpdateDisabled(string value)
	{
		IStyleSheet sheet = Sheet;
		if (sheet != null)
		{
			sheet.IsDisabled = value != null;
		}
	}

	private void UpdateRelation(string value)
	{
		TryUpdate(_relList, value);
		_ = _relation;
		_relation = CreateFirstLegalRelation();
		UpdateSource(this.GetOwnAttribute(AttributeNames.Href));
	}

	private void UpdateSource(string value)
	{
		Document owner = base.Owner;
		if (_relation != null && owner != null)
		{
			Task task = _relation.LoadAsync();
			owner.DelayLoad(task);
		}
	}

	private BaseLinkRelation CreateFirstLegalRelation()
	{
		ITokenList relationList = RelationList;
		ILinkRelationFactory factory = base.Owner.Options.GetFactory<ILinkRelationFactory>();
		foreach (string item in relationList)
		{
			BaseLinkRelation baseLinkRelation = factory.Create(this, item);
			if (baseLinkRelation != null)
			{
				return baseLinkRelation;
			}
		}
		return null;
	}
}
