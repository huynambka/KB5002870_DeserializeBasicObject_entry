using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("AudioTrackList")]
public interface IAudioTrackList : IEventTarget, IEnumerable<IAudioTrack>, IEnumerable
{
	[DomName("length")]
	int Length { get; }

	[DomAccessor(Accessors.Getter)]
	IAudioTrack this[int index] { get; }

	[DomName("onchange")]
	event DomEventHandler Changed;

	[DomName("onaddtrack")]
	event DomEventHandler TrackAdded;

	[DomName("onremovetrack")]
	event DomEventHandler TrackRemoved;

	[DomName("getTrackById")]
	IAudioTrack GetTrackById(string id);
}
