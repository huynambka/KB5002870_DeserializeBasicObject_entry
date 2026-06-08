using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("KeyboardEvent")]
public enum KeyboardLocation : ushort
{
	[DomName("DOM_KEY_LOCATION_STANDARD")]
	Standard,
	[DomName("DOM_KEY_LOCATION_LEFT")]
	Left,
	[DomName("DOM_KEY_LOCATION_RIGHT")]
	Right,
	[DomName("DOM_KEY_LOCATION_NUMPAD")]
	NumPad
}
