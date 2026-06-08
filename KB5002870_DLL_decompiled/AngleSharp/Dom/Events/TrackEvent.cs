using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("TrackEvent")]
public class TrackEvent : Event
{
	[DomName("track")]
	public object Track { get; private set; }

	public TrackEvent()
	{
	}

	[DomConstructor]
	[DomInitDict(1, true)]
	public TrackEvent(string type, bool bubbles = false, bool cancelable = false, object track = null)
	{
		Init(type, bubbles, cancelable, track);
	}

	[DomName("initTrackEvent")]
	public void Init(string type, bool bubbles, bool cancelable, object track)
	{
		Init(type, bubbles, cancelable);
		Track = track;
	}
}
