using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("TextTrackMode")]
public enum TextTrackMode : ushort
{
	[DomName("disabled")]
	Disabled,
	[DomName("hidden")]
	Hidden,
	[DomName("showing")]
	Showing
}
