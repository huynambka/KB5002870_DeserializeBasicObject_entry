using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("TextTrackCueList")]
public interface ITextTrackCueList : IEnumerable<ITextTrackCue>, IEnumerable
{
	[DomName("length")]
	int Length { get; }

	ITextTrackCue this[int index] { get; }

	[DomName("getCueById")]
	IVideoTrack GetCueById(string id);
}
