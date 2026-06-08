using AngleSharp.Attributes;

namespace AngleSharp.Dom.Html;

[DomName("HTMLTrackElement")]
public enum TrackReadyState : ushort
{
	[DomName("NONE")]
	None,
	[DomName("LOADING")]
	Loading,
	[DomName("LOADED")]
	Loaded,
	[DomName("ERROR")]
	Error
}
