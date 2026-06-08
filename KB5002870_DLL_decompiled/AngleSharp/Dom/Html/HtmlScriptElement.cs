using System;
using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Network;
using AngleSharp.Network.RequestProcessors;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlScriptElement : HtmlElement, IHtmlScriptElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, ILoadableElement
{
	private readonly bool _parserInserted;

	private readonly ScriptRequestProcessor _request;

	private bool _started;

	private bool _forceAsync;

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

	public string Source
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Src);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Src, value);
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

	public string CharacterSet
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

	public string Text
	{
		get
		{
			return TextContent;
		}
		set
		{
			TextContent = value;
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

	public bool IsDeferred
	{
		get
		{
			return this.HasOwnAttribute(AttributeNames.Defer);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Defer, value ? string.Empty : null);
		}
	}

	public bool IsAsync
	{
		get
		{
			return this.HasOwnAttribute(AttributeNames.Async);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Async, value ? string.Empty : null);
		}
	}

	public HtmlScriptElement(Document owner, string prefix = null, bool parserInserted = false, bool started = false)
		: base(owner, TagNames.Script, prefix, NodeFlags.Special | NodeFlags.LiteralText)
	{
		_forceAsync = false;
		_started = started;
		_parserInserted = parserInserted;
		_request = ScriptRequestProcessor.Create(this);
	}

	protected override void OnParentChanged()
	{
		base.OnParentChanged();
		if (!_parserInserted && Prepare(base.Owner))
		{
			RunAsync(CancellationToken.None);
		}
	}

	internal Task RunAsync(CancellationToken cancel)
	{
		if (_request != null)
		{
			return _request.RunAsync(cancel);
		}
		return null;
	}

	internal bool Prepare(Document document)
	{
		_ = document.Options;
		string ownAttribute = this.GetOwnAttribute(AttributeNames.Event);
		string ownAttribute2 = this.GetOwnAttribute(AttributeNames.For);
		string source = Source;
		bool parserInserted = _parserInserted;
		if (_started)
		{
			return false;
		}
		if (parserInserted)
		{
			_forceAsync = !IsAsync;
		}
		if (string.IsNullOrEmpty(source) && string.IsNullOrEmpty(Text))
		{
			return false;
		}
		if (_request.Engine == null)
		{
			return false;
		}
		if (parserInserted)
		{
			_forceAsync = false;
		}
		_started = true;
		if (!string.IsNullOrEmpty(ownAttribute) && !string.IsNullOrEmpty(ownAttribute2))
		{
			ownAttribute = ownAttribute.Trim();
			ownAttribute2 = ownAttribute2.Trim();
			if (ownAttribute.EndsWith("()"))
			{
				ownAttribute = ownAttribute.Substring(0, ownAttribute.Length - 2);
			}
			bool num = ownAttribute2.Equals(AttributeNames.Window, StringComparison.OrdinalIgnoreCase);
			bool flag = ownAttribute.Equals("onload", StringComparison.OrdinalIgnoreCase);
			if (!num || !flag)
			{
				return false;
			}
		}
		if (source != null)
		{
			if (source.Length != 0)
			{
				return InvokeLoadingScript(document, this.HyperReference(source));
			}
			document.QueueTask(FireErrorEvent);
			return false;
		}
		_request.Process(Text);
		return true;
	}

	public override INode Clone(bool deep = true)
	{
		HtmlScriptElement htmlScriptElement = new HtmlScriptElement(base.Owner, base.Prefix, _parserInserted, _started)
		{
			_forceAsync = _forceAsync
		};
		CloneElement(htmlScriptElement, deep);
		return htmlScriptElement;
	}

	private bool InvokeLoadingScript(Document document, Url url)
	{
		bool result = true;
		if (_parserInserted && (IsDeferred || IsAsync))
		{
			document.AddScript(this);
			result = false;
		}
		this.Process(_request, url);
		return result;
	}

	private void FireErrorEvent()
	{
		this.FireSimpleEvent(EventNames.Error);
	}
}
