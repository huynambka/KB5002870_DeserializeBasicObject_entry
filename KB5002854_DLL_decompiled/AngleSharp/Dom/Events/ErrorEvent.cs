using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("ErrorEvent")]
public class ErrorEvent : Event
{
	[DomName("message")]
	public string Message => Error.Message;

	[DomName("filename")]
	public string FileName { get; private set; }

	[DomName("lineno")]
	public int Line { get; private set; }

	[DomName("colno")]
	public int Column { get; private set; }

	[DomName("error")]
	public DomException Error { get; private set; }
}
