using AngleSharp.Dom;
using AngleSharp.Network;

namespace AngleSharp;

public interface IBrowsingContext : IEventTarget
{
	IWindow Current { get; }

	IDocument Active { get; set; }

	IHistory SessionHistory { get; }

	Sandboxes Security { get; }

	IConfiguration Configuration { get; }

	IDocumentLoader Loader { get; }

	IBrowsingContext Parent { get; }

	IDocument Creator { get; }

	event DomEventHandler Parsing;

	event DomEventHandler Parsed;

	event DomEventHandler ParseError;

	event DomEventHandler Requesting;

	event DomEventHandler Requested;
}
