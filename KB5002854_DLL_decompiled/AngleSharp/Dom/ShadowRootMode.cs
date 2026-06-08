using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomLiterals]
[DomName("ShadowRootMode")]
public enum ShadowRootMode : ushort
{
	[DomName("open")]
	Open,
	[DomName("closed")]
	Closed
}
