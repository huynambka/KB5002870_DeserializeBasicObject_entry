using System;

namespace Microsoft.Office.Graphics;

[Flags]
public enum FontFlags
{
	Regular = 0,
	Bold = 1,
	Italic = 2,
	Vertical = 4,
	Ideal = 8,
	NoSubstitution = 0x10,
	StyleMask = 3,
	Mask = 0x1F
}
