using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("TimeRanges")]
public interface ITimeRanges
{
	[DomName("length")]
	int Length { get; }

	[DomName("start")]
	double Start(int index);

	[DomName("end")]
	double End(int index);
}
