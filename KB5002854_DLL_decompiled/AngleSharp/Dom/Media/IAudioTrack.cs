using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("AudioTrack")]
public interface IAudioTrack
{
	[DomName("id")]
	string Id { get; }

	[DomName("kind")]
	string Kind { get; }

	[DomName("label")]
	string Label { get; }

	[DomName("language")]
	string Language { get; }

	[DomName("enabled")]
	bool IsEnabled { get; set; }
}
