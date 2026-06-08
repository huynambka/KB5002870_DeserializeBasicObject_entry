using System;
using System.Diagnostics;
using AngleSharp.Dom;
using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Network;

namespace AngleSharp;

[DebuggerStepThrough]
public sealed class BrowsingContext : EventTarget, IBrowsingContext, IEventTarget, IDisposable
{
	private readonly IConfiguration _configuration;

	private readonly Sandboxes _security;

	private readonly IBrowsingContext _parent;

	private readonly IDocument _creator;

	private readonly IDocumentLoader _loader;

	private readonly IHistory _history;

	private IDocument _active;

	public IDocument Active
	{
		get
		{
			return _active;
		}
		set
		{
			_active = value;
		}
	}

	public IDocumentLoader Loader => _loader;

	public IConfiguration Configuration => _configuration;

	public IDocument Creator => _creator;

	public IWindow Current
	{
		get
		{
			if (_active == null)
			{
				return null;
			}
			return _active.DefaultView;
		}
	}

	public IBrowsingContext Parent => _parent;

	public IHistory SessionHistory => _history;

	public Sandboxes Security => _security;

	event DomEventHandler IBrowsingContext.Parsing
	{
		add
		{
			AddEventListener(EventNames.ParseStart, value);
		}
		remove
		{
			RemoveEventListener(EventNames.ParseStart, value);
		}
	}

	event DomEventHandler IBrowsingContext.Parsed
	{
		add
		{
			AddEventListener(EventNames.ParseEnd, value);
		}
		remove
		{
			RemoveEventListener(EventNames.ParseEnd, value);
		}
	}

	event DomEventHandler IBrowsingContext.Requesting
	{
		add
		{
			AddEventListener(EventNames.RequestStart, value);
		}
		remove
		{
			RemoveEventListener(EventNames.RequestStart, value);
		}
	}

	event DomEventHandler IBrowsingContext.Requested
	{
		add
		{
			AddEventListener(EventNames.RequestEnd, value);
		}
		remove
		{
			RemoveEventListener(EventNames.RequestEnd, value);
		}
	}

	event DomEventHandler IBrowsingContext.ParseError
	{
		add
		{
			AddEventListener(EventNames.ParseError, value);
		}
		remove
		{
			RemoveEventListener(EventNames.ParseError, value);
		}
	}

	internal BrowsingContext(IConfiguration configuration, Sandboxes security)
	{
		_configuration = configuration;
		_security = security;
		_loader = this.CreateService<IDocumentLoader>();
		_history = this.CreateService<IHistory>();
	}

	internal BrowsingContext(IBrowsingContext parent, Sandboxes security)
		: this(parent.Configuration, security)
	{
		_parent = parent;
		_creator = _parent.Active;
	}

	public static IBrowsingContext New(IConfiguration configuration = null)
	{
		if (configuration == null)
		{
			configuration = AngleSharp.Configuration.Default;
		}
		return configuration.NewContext();
	}

	void IDisposable.Dispose()
	{
		if (_active != null)
		{
			_active.Dispose();
			_active = null;
		}
	}
}
