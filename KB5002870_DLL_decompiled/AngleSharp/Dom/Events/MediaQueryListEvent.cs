using AngleSharp.Attributes;

namespace AngleSharp.Dom.Events;

[DomName("MediaQueryListEvent")]
public class MediaQueryListEvent : Event
{
	[DomName("matches")]
	public bool IsMatch { get; private set; }

	[DomName("media")]
	public string Media { get; private set; }

	public MediaQueryListEvent()
	{
	}

	[DomConstructor]
	[DomInitDict(1, true)]
	public MediaQueryListEvent(string type, bool bubbles = false, bool cancelable = false, string media = null, bool matches = false)
	{
		Init(type, bubbles, cancelable, media, matches);
	}

	[DomName("initMediaQueryListEvent")]
	public void Init(string type, bool bubbles, bool cancelable, string media, bool matches)
	{
		Init(type, bubbles, cancelable);
		Media = media;
		IsMatch = matches;
	}
}
