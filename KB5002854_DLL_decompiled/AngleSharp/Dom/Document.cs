using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom.Collections;
using AngleSharp.Dom.Events;
using AngleSharp.Dom.Html;
using AngleSharp.Dom.Mathml;
using AngleSharp.Dom.Svg;
using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Network;
using AngleSharp.Services;

namespace AngleSharp.Dom;

[DebuggerStepThrough]
internal abstract class Document : Node, IDocument, INode, IEventTarget, IMarkupFormattable, IParentNode, IGlobalEventHandlers, IDocumentStyle, INonElementParentNode, IDisposable
{
	private readonly Queue<HtmlScriptElement> _loadingScripts;

	private readonly List<WeakReference<Range>> _ranges;

	private readonly MutationHost _mutations;

	private readonly IBrowsingContext _context;

	private readonly IEventLoop _loop;

	private readonly Window _view;

	private readonly IResourceLoader _loader;

	private readonly Location _location;

	private readonly TextSource _source;

	private readonly List<Task> _subtasks;

	private QuirksMode _quirksMode;

	private Sandboxes _sandbox;

	private bool _async;

	private bool _designMode;

	private bool _shown;

	private bool _salvageable;

	private bool _firedUnload;

	private DocumentReadyState _ready;

	private IElement _focus;

	private HtmlAllCollection _all;

	private HtmlCollection<IHtmlAnchorElement> _anchors;

	private HtmlElementCollection _children;

	private DomImplementation _implementation;

	private IStringList _styleSheetSets;

	private HtmlCollection<IHtmlImageElement> _images;

	private HtmlCollection<IHtmlScriptElement> _scripts;

	private HtmlCollection<IHtmlEmbedElement> _plugins;

	private HtmlElementCollection _commands;

	private HtmlElementCollection _links;

	private IStyleSheetList _styleSheets;

	private HttpStatusCode _statusCode;

	public IDocument ImportAncestor { get; private set; }

	public IEventLoop Loop => _loop;

	public string DesignMode
	{
		get
		{
			if (!_designMode)
			{
				return Keywords.Off;
			}
			return Keywords.On;
		}
		set
		{
			_designMode = value.Isi(Keywords.On);
		}
	}

	public IHtmlAllCollection All => _all ?? (_all = new HtmlAllCollection(this));

	public IHtmlCollection<IHtmlAnchorElement> Anchors => _anchors ?? (_anchors = new HtmlCollection<IHtmlAnchorElement>(this, deep: true, IsAnchor));

	public int ChildElementCount => base.ChildNodes.OfType<Element>().Count();

	public IHtmlCollection<IElement> Children => _children ?? (_children = new HtmlElementCollection(base.ChildNodes.OfType<Element>()));

	public IElement FirstElementChild
	{
		get
		{
			NodeList childNodes = base.ChildNodes;
			int length = childNodes.Length;
			for (int i = 0; i < length; i++)
			{
				if (childNodes[i] is IElement result)
				{
					return result;
				}
			}
			return null;
		}
	}

	public IElement LastElementChild
	{
		get
		{
			NodeList childNodes = base.ChildNodes;
			for (int num = childNodes.Length - 1; num >= 0; num--)
			{
				if (childNodes[num] is IElement result)
				{
					return result;
				}
			}
			return null;
		}
	}

	public bool IsAsync => _async;

	public IHtmlScriptElement CurrentScript
	{
		get
		{
			if (_loadingScripts.Count <= 0)
			{
				return null;
			}
			return _loadingScripts.Peek();
		}
	}

	public IImplementation Implementation => _implementation ?? (_implementation = new DomImplementation(this));

	public string LastModified { get; protected set; }

	public IDocumentType Doctype => this.FindChild<DocumentType>();

	public string ContentType { get; protected set; }

	public DocumentReadyState ReadyState
	{
		get
		{
			return _ready;
		}
		protected set
		{
			_ready = value;
			this.FireSimpleEvent(EventNames.ReadyStateChanged);
		}
	}

	public IStyleSheetList StyleSheets => _styleSheets ?? (_styleSheets = this.CreateStyleSheets());

	public IStringList StyleSheetSets => _styleSheetSets ?? (_styleSheetSets = this.CreateStyleSheetSets());

	public string Referrer { get; protected set; }

	public ILocation Location => _location;

	public string DocumentUri
	{
		get
		{
			return _location.Href;
		}
		protected set
		{
			_location.Changed -= LocationChanged;
			_location.Href = value;
			_location.Changed += LocationChanged;
		}
	}

	public Url DocumentUrl => _location.Original;

	public IWindow DefaultView => _view;

	public string Direction
	{
		get
		{
			return ((DocumentElement as IHtmlElement) ?? new HtmlHtmlElement(this)).Direction;
		}
		set
		{
			((DocumentElement as IHtmlElement) ?? new HtmlHtmlElement(this)).Direction = value;
		}
	}

	public string CharacterSet => _source.CurrentEncoding.WebName;

	public abstract IElement DocumentElement { get; }

	public IElement ActiveElement => All.Where((IElement m) => m.IsFocused).FirstOrDefault();

	public string CompatMode => _quirksMode.GetCompatiblity();

	public string Url => _location.Href;

	public IHtmlCollection<IHtmlFormElement> Forms => new HtmlCollection<IHtmlFormElement>(this);

	public IHtmlCollection<IHtmlImageElement> Images => _images ?? (_images = new HtmlCollection<IHtmlImageElement>(this));

	public IHtmlCollection<IHtmlScriptElement> Scripts => _scripts ?? (_scripts = new HtmlCollection<IHtmlScriptElement>(this));

	public IHtmlCollection<IHtmlEmbedElement> Plugins => _plugins ?? (_plugins = new HtmlCollection<IHtmlEmbedElement>(this));

	public IHtmlCollection<IElement> Commands => _commands ?? (_commands = new HtmlElementCollection(this, deep: true, IsCommand));

	public IHtmlCollection<IElement> Links => _links ?? (_links = new HtmlElementCollection(this, deep: true, IsLink));

	public string Title
	{
		get
		{
			return GetTitle();
		}
		set
		{
			SetTitle(value);
		}
	}

	public IHtmlHeadElement Head => DocumentElement.FindChild<IHtmlHeadElement>();

	public IHtmlElement Body
	{
		get
		{
			IElement documentElement = DocumentElement;
			if (documentElement != null)
			{
				foreach (INode childNode in documentElement.ChildNodes)
				{
					if (childNode is HtmlBodyElement result)
					{
						return result;
					}
					if (childNode is HtmlFrameSetElement result2)
					{
						return result2;
					}
				}
			}
			return null;
		}
		set
		{
			if (!(value is IHtmlBodyElement) && !(value is HtmlFrameSetElement))
			{
				throw new DomException(DomError.HierarchyRequest);
			}
			IHtmlElement body = Body;
			if (body != value)
			{
				if (body == null)
				{
					(DocumentElement ?? throw new DomException(DomError.HierarchyRequest)).AppendChild(value);
				}
				else
				{
					ReplaceChild(value, body);
				}
			}
		}
	}

	public IBrowsingContext Context => _context;

	public HttpStatusCode StatusCode
	{
		get
		{
			return _statusCode;
		}
		private set
		{
			_statusCode = value;
		}
	}

	public string Cookie
	{
		get
		{
			return Options.GetCookie(_location.Origin);
		}
		set
		{
			Options.SetCookie(_location.Origin, value);
		}
	}

	public string Domain
	{
		get
		{
			if (!string.IsNullOrEmpty(DocumentUri))
			{
				return new Uri(DocumentUri).Host;
			}
			return string.Empty;
		}
		set
		{
			if (_location != null)
			{
				_location.Host = value;
			}
		}
	}

	public string Origin => _location.Origin;

	public string SelectedStyleSheetSet
	{
		get
		{
			IEnumerable<string> enabledStyleSheetSets = StyleSheets.GetEnabledStyleSheetSets();
			string enabledName = enabledStyleSheetSets.FirstOrDefault();
			IEnumerable<IStyleSheet> source = StyleSheets.Where((IStyleSheet m) => !string.IsNullOrEmpty(m.Title) && !m.IsDisabled);
			if (enabledStyleSheetSets.Count() == 1 && !source.Any((IStyleSheet m) => !m.Title.Is(enabledName)))
			{
				return enabledName;
			}
			if (source.Any())
			{
				return null;
			}
			return string.Empty;
		}
		set
		{
			if (value != null)
			{
				StyleSheets.EnableStyleSheetSet(value);
				LastStyleSheetSet = value;
			}
		}
	}

	public string LastStyleSheetSet { get; private set; }

	public string PreferredStyleSheetSet => (from m in All.OfType<IHtmlLinkElement>()
		where m.IsPreferred()
		select m.Title).FirstOrDefault();

	public bool IsReady => ReadyState == DocumentReadyState.Complete;

	public bool IsLoading => ReadyState == DocumentReadyState.Loading;

	internal IEnumerable<Range> Ranges => from range in _ranges.Select(delegate(WeakReference<Range> entry)
		{
			Range target = null;
			entry.TryGetTarget(out target);
			return target;
		})
		where range != null
		select range;

	internal MutationHost Mutations => _mutations;

	internal TextSource Source => _source;

	internal IConfiguration Options => _context.Configuration;

	internal QuirksMode QuirksMode
	{
		get
		{
			return _quirksMode;
		}
		set
		{
			_quirksMode = value;
		}
	}

	internal Sandboxes ActiveSandboxing
	{
		get
		{
			return _sandbox;
		}
		set
		{
			_sandbox = value;
		}
	}

	internal bool IsInBrowsingContext => _context.Active != null;

	internal bool IsToBePrinted => false;

	internal IElement FocusElement => _focus;

	internal IResourceLoader Loader => _loader;

	public event DomEventHandler ReadyStateChanged
	{
		add
		{
			AddEventListener(EventNames.ReadyStateChanged, value);
		}
		remove
		{
			RemoveEventListener(EventNames.ReadyStateChanged, value);
		}
	}

	public event DomEventHandler Aborted
	{
		add
		{
			AddEventListener(EventNames.Abort, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Abort, value);
		}
	}

	public event DomEventHandler Blurred
	{
		add
		{
			AddEventListener(EventNames.Blur, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Blur, value);
		}
	}

	public event DomEventHandler Cancelled
	{
		add
		{
			AddEventListener(EventNames.Cancel, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Cancel, value);
		}
	}

	public event DomEventHandler CanPlay
	{
		add
		{
			AddEventListener(EventNames.CanPlay, value);
		}
		remove
		{
			RemoveEventListener(EventNames.CanPlay, value);
		}
	}

	public event DomEventHandler CanPlayThrough
	{
		add
		{
			AddEventListener(EventNames.CanPlayThrough, value);
		}
		remove
		{
			RemoveEventListener(EventNames.CanPlayThrough, value);
		}
	}

	public event DomEventHandler Changed
	{
		add
		{
			AddEventListener(EventNames.Change, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Change, value);
		}
	}

	public event DomEventHandler Clicked
	{
		add
		{
			AddEventListener(EventNames.Click, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Click, value);
		}
	}

	public event DomEventHandler CueChanged
	{
		add
		{
			AddEventListener(EventNames.CueChange, value);
		}
		remove
		{
			RemoveEventListener(EventNames.CueChange, value);
		}
	}

	public event DomEventHandler DoubleClick
	{
		add
		{
			AddEventListener(EventNames.DblClick, value);
		}
		remove
		{
			RemoveEventListener(EventNames.DblClick, value);
		}
	}

	public event DomEventHandler Drag
	{
		add
		{
			AddEventListener(EventNames.Drag, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Drag, value);
		}
	}

	public event DomEventHandler DragEnd
	{
		add
		{
			AddEventListener(EventNames.DragEnd, value);
		}
		remove
		{
			RemoveEventListener(EventNames.DragEnd, value);
		}
	}

	public event DomEventHandler DragEnter
	{
		add
		{
			AddEventListener(EventNames.DragEnter, value);
		}
		remove
		{
			RemoveEventListener(EventNames.DragEnter, value);
		}
	}

	public event DomEventHandler DragExit
	{
		add
		{
			AddEventListener(EventNames.DragExit, value);
		}
		remove
		{
			RemoveEventListener(EventNames.DragExit, value);
		}
	}

	public event DomEventHandler DragLeave
	{
		add
		{
			AddEventListener(EventNames.DragLeave, value);
		}
		remove
		{
			RemoveEventListener(EventNames.DragLeave, value);
		}
	}

	public event DomEventHandler DragOver
	{
		add
		{
			AddEventListener(EventNames.DragOver, value);
		}
		remove
		{
			RemoveEventListener(EventNames.DragOver, value);
		}
	}

	public event DomEventHandler DragStart
	{
		add
		{
			AddEventListener(EventNames.DragStart, value);
		}
		remove
		{
			RemoveEventListener(EventNames.DragStart, value);
		}
	}

	public event DomEventHandler Dropped
	{
		add
		{
			AddEventListener(EventNames.Drop, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Drop, value);
		}
	}

	public event DomEventHandler DurationChanged
	{
		add
		{
			AddEventListener(EventNames.DurationChange, value);
		}
		remove
		{
			RemoveEventListener(EventNames.DurationChange, value);
		}
	}

	public event DomEventHandler Emptied
	{
		add
		{
			AddEventListener(EventNames.Emptied, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Emptied, value);
		}
	}

	public event DomEventHandler Ended
	{
		add
		{
			AddEventListener(EventNames.Ended, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Ended, value);
		}
	}

	public event DomEventHandler Error
	{
		add
		{
			AddEventListener(EventNames.Error, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Error, value);
		}
	}

	public event DomEventHandler Focused
	{
		add
		{
			AddEventListener(EventNames.Focus, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Focus, value);
		}
	}

	public event DomEventHandler Input
	{
		add
		{
			AddEventListener(EventNames.Input, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Input, value);
		}
	}

	public event DomEventHandler Invalid
	{
		add
		{
			AddEventListener(EventNames.Invalid, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Invalid, value);
		}
	}

	public event DomEventHandler KeyDown
	{
		add
		{
			AddEventListener(EventNames.Keydown, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Keydown, value);
		}
	}

	public event DomEventHandler KeyPress
	{
		add
		{
			AddEventListener(EventNames.Keypress, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Keypress, value);
		}
	}

	public event DomEventHandler KeyUp
	{
		add
		{
			AddEventListener(EventNames.Keyup, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Keyup, value);
		}
	}

	public event DomEventHandler Loaded
	{
		add
		{
			AddEventListener(EventNames.Load, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Load, value);
		}
	}

	public event DomEventHandler LoadedData
	{
		add
		{
			AddEventListener(EventNames.LoadedData, value);
		}
		remove
		{
			RemoveEventListener(EventNames.LoadedData, value);
		}
	}

	public event DomEventHandler LoadedMetadata
	{
		add
		{
			AddEventListener(EventNames.LoadedMetaData, value);
		}
		remove
		{
			RemoveEventListener(EventNames.LoadedMetaData, value);
		}
	}

	public event DomEventHandler Loading
	{
		add
		{
			AddEventListener(EventNames.LoadStart, value);
		}
		remove
		{
			RemoveEventListener(EventNames.LoadStart, value);
		}
	}

	public event DomEventHandler MouseDown
	{
		add
		{
			AddEventListener(EventNames.Mousedown, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Mousedown, value);
		}
	}

	public event DomEventHandler MouseEnter
	{
		add
		{
			AddEventListener(EventNames.Mouseenter, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Mouseenter, value);
		}
	}

	public event DomEventHandler MouseLeave
	{
		add
		{
			AddEventListener(EventNames.Mouseleave, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Mouseleave, value);
		}
	}

	public event DomEventHandler MouseMove
	{
		add
		{
			AddEventListener(EventNames.Mousemove, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Mousemove, value);
		}
	}

	public event DomEventHandler MouseOut
	{
		add
		{
			AddEventListener(EventNames.Mouseout, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Mouseout, value);
		}
	}

	public event DomEventHandler MouseOver
	{
		add
		{
			AddEventListener(EventNames.Mouseover, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Mouseover, value);
		}
	}

	public event DomEventHandler MouseUp
	{
		add
		{
			AddEventListener(EventNames.Mouseup, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Mouseup, value);
		}
	}

	public event DomEventHandler MouseWheel
	{
		add
		{
			AddEventListener(EventNames.Wheel, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Wheel, value);
		}
	}

	public event DomEventHandler Paused
	{
		add
		{
			AddEventListener(EventNames.Pause, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Pause, value);
		}
	}

	public event DomEventHandler Played
	{
		add
		{
			AddEventListener(EventNames.Play, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Play, value);
		}
	}

	public event DomEventHandler Playing
	{
		add
		{
			AddEventListener(EventNames.Playing, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Playing, value);
		}
	}

	public event DomEventHandler Progress
	{
		add
		{
			AddEventListener(EventNames.Progress, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Progress, value);
		}
	}

	public event DomEventHandler RateChanged
	{
		add
		{
			AddEventListener(EventNames.RateChange, value);
		}
		remove
		{
			RemoveEventListener(EventNames.RateChange, value);
		}
	}

	public event DomEventHandler Resetted
	{
		add
		{
			AddEventListener(EventNames.Reset, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Reset, value);
		}
	}

	public event DomEventHandler Resized
	{
		add
		{
			AddEventListener(EventNames.Resize, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Resize, value);
		}
	}

	public event DomEventHandler Scrolled
	{
		add
		{
			AddEventListener(EventNames.Scroll, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Scroll, value);
		}
	}

	public event DomEventHandler Seeked
	{
		add
		{
			AddEventListener(EventNames.Seeked, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Seeked, value);
		}
	}

	public event DomEventHandler Seeking
	{
		add
		{
			AddEventListener(EventNames.Seeking, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Seeking, value);
		}
	}

	public event DomEventHandler Selected
	{
		add
		{
			AddEventListener(EventNames.Select, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Select, value);
		}
	}

	public event DomEventHandler Shown
	{
		add
		{
			AddEventListener(EventNames.Show, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Show, value);
		}
	}

	public event DomEventHandler Stalled
	{
		add
		{
			AddEventListener(EventNames.Stalled, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Stalled, value);
		}
	}

	public event DomEventHandler Submitted
	{
		add
		{
			AddEventListener(EventNames.Submit, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Submit, value);
		}
	}

	public event DomEventHandler Suspended
	{
		add
		{
			AddEventListener(EventNames.Suspend, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Suspend, value);
		}
	}

	public event DomEventHandler TimeUpdated
	{
		add
		{
			AddEventListener(EventNames.TimeUpdate, value);
		}
		remove
		{
			RemoveEventListener(EventNames.TimeUpdate, value);
		}
	}

	public event DomEventHandler Toggled
	{
		add
		{
			AddEventListener(EventNames.Toggle, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Toggle, value);
		}
	}

	public event DomEventHandler VolumeChanged
	{
		add
		{
			AddEventListener(EventNames.VolumeChange, value);
		}
		remove
		{
			RemoveEventListener(EventNames.VolumeChange, value);
		}
	}

	public event DomEventHandler Waiting
	{
		add
		{
			AddEventListener(EventNames.Waiting, value);
		}
		remove
		{
			RemoveEventListener(EventNames.Waiting, value);
		}
	}

	internal Document(IBrowsingContext context, TextSource source)
		: base(null, "#document", NodeType.Document)
	{
		_async = true;
		_designMode = false;
		_firedUnload = false;
		_salvageable = true;
		_shown = false;
		_context = context;
		_source = source;
		Referrer = string.Empty;
		ContentType = MimeTypeNames.ApplicationXml;
		_ready = DocumentReadyState.Loading;
		_sandbox = Sandboxes.None;
		_quirksMode = QuirksMode.Off;
		_loadingScripts = new Queue<HtmlScriptElement>();
		_location = new Location("about:blank");
		_ranges = new List<WeakReference<Range>>();
		_location.Changed += LocationChanged;
		_view = new Window(this);
		_loader = context.CreateService<IResourceLoader>();
		_loop = context.CreateService<IEventLoop>();
		_mutations = new MutationHost(_loop);
		_subtasks = new List<Task>();
		_statusCode = HttpStatusCode.OK;
	}

	internal void AddScript(HtmlScriptElement script)
	{
		_loadingScripts.Enqueue(script);
	}

	public void Dispose()
	{
		ReplaceAll(null, suppressObservers: true);
		_loop.Shutdown();
		_loadingScripts.Clear();
		_source.Dispose();
	}

	public void EnableStyleSheetsForSet(string name)
	{
		if (name != null)
		{
			StyleSheets.EnableStyleSheetSet(name);
		}
	}

	public IDocument Open(string type = "text/html", string replace = null)
	{
		if (!ContentType.Is(MimeTypeNames.Html))
		{
			throw new DomException(DomError.InvalidState);
		}
		if (!IsInBrowsingContext || _context.Active == this)
		{
			bool flag = replace.Isi(Keywords.Replace);
			if (_loadingScripts.Count == 0)
			{
				if (flag)
				{
					type = MimeTypeNames.Html;
				}
				int num = type.IndexOf(';');
				if (num >= 0)
				{
					type = type.Substring(0, num);
				}
				type = type.StripLeadingTrailingSpaces();
				ContentType = type;
				ReplaceAll(null, suppressObservers: false);
			}
			return this;
		}
		return null;
	}

	public void Load(string url)
	{
		Location.Href = url;
	}

	void IDocument.Close()
	{
		if (IsLoading)
		{
			FinishLoadingAsync().Wait();
		}
	}

	public void Write(string content)
	{
		if (IsReady)
		{
			string content2 = content ?? string.Empty;
			Open().Write(content2);
		}
		else
		{
			_source.InsertText(content);
		}
	}

	public void WriteLine(string content)
	{
		Write(content + "\n");
	}

	public IHtmlCollection<IElement> GetElementsByName(string name)
	{
		List<IElement> list = new List<IElement>();
		base.ChildNodes.GetElementsByName(name, list);
		return new HtmlElementCollection(list);
	}

	public INode Import(INode externalNode, bool deep = true)
	{
		if (externalNode.NodeType == NodeType.Document)
		{
			throw new DomException(DomError.NotSupported);
		}
		return externalNode.Clone(deep);
	}

	public INode Adopt(INode externalNode)
	{
		if (externalNode.NodeType == NodeType.Document)
		{
			throw new DomException(DomError.NotSupported);
		}
		this.AdoptNode(externalNode);
		return externalNode;
	}

	public Event CreateEvent(string type)
	{
		return Options.GetFactory<IEventFactory>().Create(type) ?? throw new DomException(DomError.NotSupported);
	}

	public INodeIterator CreateNodeIterator(INode root, FilterSettings settings = FilterSettings.All, NodeFilter filter = null)
	{
		return new NodeIterator(root, settings, filter);
	}

	public ITreeWalker CreateTreeWalker(INode root, FilterSettings settings = FilterSettings.All, NodeFilter filter = null)
	{
		return new TreeWalker(root, settings, filter);
	}

	public IRange CreateRange()
	{
		Range range = new Range(this);
		_ranges.Add(new WeakReference<Range>(range));
		return range;
	}

	public void Prepend(params INode[] nodes)
	{
		this.PrependNodes(nodes);
	}

	public void Append(params INode[] nodes)
	{
		this.AppendNodes(nodes);
	}

	public IElement CreateElement(string localName)
	{
		if (localName.IsXmlName())
		{
			HtmlElement htmlElement = Options.GetFactory<IHtmlElementFactory>().Create(this, localName);
			htmlElement.SetupElement();
			return htmlElement;
		}
		throw new DomException(DomError.InvalidCharacter);
	}

	public IElement CreateElement(string namespaceUri, string qualifiedName)
	{
		string localName = null;
		string prefix = null;
		Node.GetPrefixAndLocalName(qualifiedName, ref namespaceUri, out prefix, out localName);
		if (namespaceUri.Is(NamespaceNames.HtmlUri))
		{
			HtmlElement htmlElement = Options.GetFactory<IHtmlElementFactory>().Create(this, localName, prefix);
			htmlElement.SetupElement();
			return htmlElement;
		}
		if (namespaceUri.Is(NamespaceNames.SvgUri))
		{
			SvgElement svgElement = Options.GetFactory<ISvgElementFactory>().Create(this, localName, prefix);
			svgElement.SetupElement();
			return svgElement;
		}
		if (namespaceUri.Is(NamespaceNames.MathMlUri))
		{
			MathElement mathElement = Options.GetFactory<IMathElementFactory>().Create(this, localName, prefix);
			mathElement.SetupElement();
			return mathElement;
		}
		Element element = new Element(this, localName, prefix, namespaceUri);
		element.SetupElement();
		return element;
	}

	public IComment CreateComment(string data)
	{
		return new Comment(this, data);
	}

	public IDocumentFragment CreateDocumentFragment()
	{
		return new DocumentFragment(this);
	}

	public IProcessingInstruction CreateProcessingInstruction(string target, string data)
	{
		if (!target.IsXmlName() || data.Contains("?>"))
		{
			throw new DomException(DomError.InvalidCharacter);
		}
		return new ProcessingInstruction(this, target)
		{
			Data = data
		};
	}

	public IText CreateTextNode(string data)
	{
		return new TextNode(this, data);
	}

	public IElement GetElementById(string elementId)
	{
		return base.ChildNodes.GetElementById(elementId);
	}

	public IElement QuerySelector(string selectors)
	{
		return base.ChildNodes.QuerySelector(selectors);
	}

	public IHtmlCollection<IElement> QuerySelectorAll(string selectors)
	{
		return base.ChildNodes.QuerySelectorAll(selectors);
	}

	public IHtmlCollection<IElement> GetElementsByClassName(string classNames)
	{
		return base.ChildNodes.GetElementsByClassName(classNames);
	}

	public IHtmlCollection<IElement> GetElementsByTagName(string tagName)
	{
		return base.ChildNodes.GetElementsByTagName(tagName);
	}

	public IHtmlCollection<IElement> GetElementsByTagName(string namespaceURI, string tagName)
	{
		return base.ChildNodes.GetElementsByTagName(namespaceURI, tagName);
	}

	public abstract override INode Clone(bool deep = true);

	public override void ToHtml(TextWriter writer, IMarkupFormatter formatter)
	{
		base.ChildNodes.ToHtml(writer, formatter);
	}

	public bool HasFocus()
	{
		return _context.Active == this;
	}

	public IAttr CreateAttribute(string localName)
	{
		if (!localName.IsXmlName())
		{
			throw new DomException(DomError.InvalidCharacter);
		}
		return new Attr(localName);
	}

	public IAttr CreateAttribute(string namespaceUri, string qualifiedName)
	{
		string localName = null;
		string prefix = null;
		Node.GetPrefixAndLocalName(qualifiedName, ref namespaceUri, out prefix, out localName);
		return new Attr(prefix, localName, string.Empty, namespaceUri);
	}

	internal void DelayLoad(Task task)
	{
		if (!IsReady && task != null && !task.IsCompleted)
		{
			_subtasks.Add(task);
		}
	}

	internal void SetFocus(IElement element)
	{
		_focus = element;
	}

	internal async Task FinishLoadingAsync()
	{
		ReadyState = DocumentReadyState.Interactive;
		while (_loadingScripts.Count > 0)
		{
			await this.WaitForReadyAsync().ConfigureAwait(continueOnCapturedContext: false);
			await _loadingScripts.Dequeue().RunAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
		}
		this.QueueTask(RaiseDomContentLoaded);
		await TaskEx.WhenAll(_subtasks.ToArray()).ConfigureAwait(continueOnCapturedContext: false);
		this.QueueTask(RaiseLoadedEvent);
		if (IsInBrowsingContext)
		{
			this.QueueTask(ShowPage);
		}
		this.QueueTask(EmptyAppCache);
		if (IsToBePrinted)
		{
			Print();
		}
	}

	internal void Unload(bool recycle, CancellationToken cancelToken)
	{
		if (_shown)
		{
			_shown = false;
			this.Fire(delegate(PageTransitionEvent ev)
			{
				ev.Init(EventNames.PageHide, bubbles: false, cancelable: false, _salvageable);
			}, _view);
		}
		if (!_firedUnload)
		{
			_view.FireSimpleEvent(EventNames.Unload);
		}
		this.ReleaseStorageMutex();
		if (_view.HasEventListener(EventNames.Unload))
		{
			_firedUnload = true;
			_salvageable = false;
		}
	}

	bool IDocument.ExecuteCommand(string commandId, bool showUserInterface, string value)
	{
		return Options.GetCommand(commandId)?.Execute(this, showUserInterface, value) ?? false;
	}

	bool IDocument.IsCommandEnabled(string commandId)
	{
		return Options.GetCommand(commandId)?.IsEnabled(this) ?? false;
	}

	bool IDocument.IsCommandIndeterminate(string commandId)
	{
		return Options.GetCommand(commandId)?.IsIndeterminate(this) ?? false;
	}

	bool IDocument.IsCommandExecuted(string commandId)
	{
		return Options.GetCommand(commandId)?.IsExecuted(this) ?? false;
	}

	bool IDocument.IsCommandSupported(string commandId)
	{
		return Options.GetCommand(commandId)?.IsSupported(this) ?? false;
	}

	string IDocument.GetCommandValue(string commandId)
	{
		return Options.GetCommand(commandId)?.GetValue(this);
	}

	private static bool IsCommand(IElement element)
	{
		if (!(element is IHtmlMenuItemElement) && !(element is IHtmlButtonElement))
		{
			return element is IHtmlAnchorElement;
		}
		return true;
	}

	private static bool IsLink(IElement element)
	{
		if (element is IHtmlAnchorElement || element is IHtmlAreaElement)
		{
			return element.Attributes.Any((IAttr m) => m.Name.Is(AttributeNames.Href));
		}
		return false;
	}

	private static bool IsAnchor(IHtmlAnchorElement element)
	{
		return element.Attributes.Any((IAttr m) => m.Name.Is(AttributeNames.Name));
	}

	private void RaiseDomContentLoaded()
	{
		this.FireSimpleEvent(EventNames.DomContentLoaded);
	}

	private void RaiseLoadedEvent()
	{
		ReadyState = DocumentReadyState.Complete;
		this.FireSimpleEvent(EventNames.Load);
	}

	private void EmptyAppCache()
	{
	}

	private void Print()
	{
		this.FireSimpleEvent(EventNames.BeforePrint);
		this.FireSimpleEvent(EventNames.AfterPrint);
	}

	private void ShowPage()
	{
		if (!_shown)
		{
			_shown = true;
			this.Fire(delegate(PageTransitionEvent ev)
			{
				ev.Init(EventNames.PageShow, bubbles: false, cancelable: false, persisted: false);
			}, _view);
		}
	}

	private async void LocationChanged(object sender, Location.LocationChangedEventArgs e)
	{
		if (e.IsHashChanged)
		{
			HashChangedEvent hashChangedEvent = new HashChangedEvent();
			hashChangedEvent.Init(EventNames.HashChange, bubbles: false, cancelable: false, e.PreviousLocation, e.CurrentLocation);
			hashChangedEvent.IsTrusted = true;
			hashChangedEvent.Dispatch(this);
		}
		else
		{
			DocumentRequest request = DocumentRequest.Get(new Url(e.CurrentLocation), this, DocumentUri);
			await _context.OpenAsync(request, CancellationToken.None);
		}
	}

	protected void Setup(CreateDocumentOptions options)
	{
		ContentType = options.ContentType.Content;
		StatusCode = options.Response.StatusCode;
		Referrer = options.Response.Headers.GetOrDefault(HeaderNames.Referer, string.Empty);
		DocumentUri = options.Response.Address.Href;
		Cookie = options.Response.Headers.GetOrDefault(HeaderNames.SetCookie, string.Empty);
		ImportAncestor = options.ImportAncestor;
		ReadyState = DocumentReadyState.Loading;
	}

	protected sealed override string LocateNamespace(string prefix)
	{
		return DocumentElement.LocateNamespace(prefix);
	}

	protected sealed override string LocatePrefix(string namespaceUri)
	{
		return DocumentElement.LocatePrefix(namespaceUri);
	}

	protected void CloneDocument(Document document, bool deep)
	{
		CloneNode(document, deep);
		document._ready = _ready;
		document.Referrer = Referrer;
		document._location.Href = _location.Href;
		document._quirksMode = _quirksMode;
		document._sandbox = _sandbox;
		document._async = _async;
		document.ContentType = ContentType;
	}

	protected virtual string GetTitle()
	{
		return string.Empty;
	}

	protected abstract void SetTitle(string value);
}
