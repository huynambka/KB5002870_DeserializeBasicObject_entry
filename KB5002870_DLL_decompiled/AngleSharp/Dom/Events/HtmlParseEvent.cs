using AngleSharp.Html;

namespace AngleSharp.Dom.Events;

public class HtmlParseEvent : Event
{
	public IDocument Document { get; private set; }

	public HtmlParseEvent(IDocument document, bool completed)
		: base(completed ? EventNames.ParseEnd : EventNames.ParseStart)
	{
		Document = document;
	}
}
