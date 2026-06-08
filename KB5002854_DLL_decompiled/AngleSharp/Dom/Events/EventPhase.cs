using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("Event")]
public enum EventPhase : ushort
{
	[DomName("NONE")]
	None,
	[DomName("CAPTURING_PHASE")]
	Capturing,
	[DomName("AT_TARGET")]
	AtTarget,
	[DomName("BUBBLING_PHASE")]
	Bubbling
}
