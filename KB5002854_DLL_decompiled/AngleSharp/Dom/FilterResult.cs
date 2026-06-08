using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("NodeFilter")]
public enum FilterResult : ushort
{
	[DomName("FILTER_ACCEPT")]
	Accept = 1,
	[DomName("FILTER_REJECT")]
	Reject,
	[DomName("FILTER_SKIP")]
	Skip
}
