using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("MessagePort")]
public interface IMessagePort : IEventTarget
{
	[DomName("onmessage")]
	event DomEventHandler MessageReceived;

	[DomName("postMessage")]
	void Send(object message);

	[DomName("start")]
	void Open();

	[DomName("close")]
	void Close();
}
