using System;

namespace Microsoft.Office.Graphics;

[Flags]
public enum EffectTextFlags
{
	NoEffect = 0,
	RTL = 1,
	Normalize = 2,
	GlyphIndex = 4,
	ScreenFace = 8,
	MeasuredWithGDI = 0x10
}
