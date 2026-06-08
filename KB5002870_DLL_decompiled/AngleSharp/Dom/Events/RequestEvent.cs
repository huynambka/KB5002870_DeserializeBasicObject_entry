using AngleSharp.Html;
using AngleSharp.Network;

namespace AngleSharp.Dom.Events;

public class RequestEvent : Event
{
	public IRequest Request { get; private set; }

	public IResponse Response { get; private set; }

	public RequestEvent(IRequest request, IResponse response)
		: base((response != null) ? EventNames.RequestEnd : EventNames.RequestStart)
	{
		Response = response;
		Request = request;
	}
}
