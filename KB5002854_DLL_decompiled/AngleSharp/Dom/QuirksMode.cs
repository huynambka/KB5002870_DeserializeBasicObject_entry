using AngleSharp.Attributes;

namespace AngleSharp.Dom;

internal enum QuirksMode : ushort
{
	Off,
	Limited,
	[DomDescription("BackCompat")]
	On
}
