using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("VideoTrack")]
public interface IVideoTrack
{
	[DomName("id")]
	string Id { get; }

	[DomName("kind")]
	string Kind { get; }

	[DomName("label")]
	string Label { get; }

	[DomName("language")]
	string Language { get; }

	[DomName("selected")]
	bool IsSelected { get; set; }
}
