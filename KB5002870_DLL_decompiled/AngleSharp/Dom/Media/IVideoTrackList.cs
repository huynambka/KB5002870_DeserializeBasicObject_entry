using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("VideoTrackList")]
public interface IVideoTrackList : IEventTarget, IEnumerable<IVideoTrack>, IEnumerable
{
	[DomName("length")]
	int Length { get; }

	[DomName("selectedIndex")]
	int SelectedIndex { get; }

	[DomAccessor(Accessors.Getter)]
	IVideoTrack this[int index] { get; }

	[DomName("onchange")]
	event DomEventHandler Changed;

	[DomName("onaddtrack")]
	event DomEventHandler TrackAdded;

	[DomName("onremovetrack")]
	event DomEventHandler TrackRemoved;

	[DomName("getTrackById")]
	IVideoTrack GetTrackById(string id);
}
