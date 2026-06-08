using AngleSharp.Attributes;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom;

[DomName("EventTarget")]
public interface IEventTarget
{
	[DomName("addEventListener")]
	void AddEventListener(string type, DomEventHandler callback = null, bool capture = false);

	[DomName("removeEventListener")]
	void RemoveEventListener(string type, DomEventHandler callback = null, bool capture = false);

	void InvokeEventListener(Event ev);

	[DomName("dispatchEvent")]
	bool Dispatch(Event ev);
}
