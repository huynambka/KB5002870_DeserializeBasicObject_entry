using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("Touch")]
public interface ITouchPoint
{
	[DomName("identifier")]
	int Id { get; }

	[DomName("target")]
	IEventTarget Target { get; }

	[DomName("screenX")]
	int ScreenX { get; }

	[DomName("screenY")]
	int ScreenY { get; }

	[DomName("clientX")]
	int ClientX { get; }

	[DomName("clientY")]
	int ClientY { get; }

	[DomName("pageX")]
	int PageX { get; }

	[DomName("pageY")]
	int PageY { get; }
}
