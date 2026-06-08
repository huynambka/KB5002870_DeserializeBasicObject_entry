using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("TextTrack")]
public interface ITextTrack : IEventTarget
{
	[DomName("kind")]
	string Kind { get; }

	[DomName("label")]
	string Label { get; }

	[DomName("language")]
	string Language { get; }

	[DomName("mode")]
	TextTrackMode Mode { get; set; }

	[DomName("cues")]
	ITextTrackCueList Cues { get; }

	[DomName("activeCues")]
	ITextTrackCueList ActiveCues { get; }

	[DomName("oncuechange")]
	event DomEventHandler CueChanged;

	[DomName("addCue")]
	void Add(ITextTrackCue cue);

	[DomName("removeCue")]
	void Remove(ITextTrackCue cue);
}
