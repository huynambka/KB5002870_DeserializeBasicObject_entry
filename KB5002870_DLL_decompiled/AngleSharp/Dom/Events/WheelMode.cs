using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("WheelEvent")]
public enum WheelMode : ushort
{
	[DomName("DOM_DELTA_PIXEL")]
	Pixel,
	[DomName("DOM_DELTA_LINE")]
	Line,
	[DomName("DOM_DELTA_PAGE")]
	Page
}
