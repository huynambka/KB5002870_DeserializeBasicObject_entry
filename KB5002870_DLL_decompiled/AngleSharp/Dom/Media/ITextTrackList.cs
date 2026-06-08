using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("TextTrackList")]
public interface ITextTrackList : IEventTarget, IEnumerable<ITextTrack>, IEnumerable
{
	[DomName("length")]
	int Length { get; }

	[DomAccessor(Accessors.Getter)]
	ITextTrack this[int index] { get; }

	[DomName("onaddtrack")]
	event DomEventHandler TrackAdded;

	[DomName("onremovetrack")]
	event DomEventHandler TrackRemoved;
}
