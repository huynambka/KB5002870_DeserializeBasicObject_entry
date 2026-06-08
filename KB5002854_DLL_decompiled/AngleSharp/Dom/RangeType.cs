using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("Range")]
public enum RangeType : ushort
{
	[DomName("START_TO_START")]
	StartToStart,
	[DomName("START_TO_END")]
	StartToEnd,
	[DomName("END_TO_END")]
	EndToEnd,
	[DomName("END_TO_START")]
	EndToStart
}
