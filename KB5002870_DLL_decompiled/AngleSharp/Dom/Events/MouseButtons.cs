using System;

namespace AngleSharp.Dom.Events;

[Flags]
public enum MouseButtons : ushort
{
	None = 0,
	Primary = 0,
	Secondary = 2,
	Auxiliary = 4
}
