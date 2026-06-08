using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("HTMLMediaElement")]
public enum MediaReadyState : ushort
{
	[DomName("HAVE_NOTHING")]
	Nothing,
	[DomName("HAVE_METADATA")]
	Metadata,
	[DomName("HAVE_CURRENT_DATA")]
	CurrentData,
	[DomName("HAVE_FUTURE_DATA")]
	FutureData,
	[DomName("HAVE_ENOUGH_DATA")]
	EnoughData
}
