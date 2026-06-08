using AngleSharp.Attributes;

namespace AngleSharp.Dom.Navigator;

[DomName("NavigatorContentUtils")]
[DomNoInterfaceObject]
public interface INavigatorContentUtilities
{
	[DomName("registerProtocolHandler")]
	void RegisterProtocolHandler(string scheme, string url, string title);

	[DomName("registerContentHandler")]
	void RegisterContentHandler(string mimeType, string url, string title);

	[DomName("isProtocolHandlerRegistered")]
	bool IsProtocolHandlerRegistered(string scheme, string url);

	[DomName("isContentHandlerRegistered")]
	bool IsContentHandlerRegistered(string mimeType, string url);

	[DomName("unregisterProtocolHandler")]
	void UnregisterProtocolHandler(string scheme, string url);

	[DomName("unregisterContentHandler")]
	void UnregisterContentHandler(string mimeType, string url);
}
