using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("MediaControllerPlaybackState")]
public enum MediaControllerPlaybackState : ushort
{
	[DomName("waiting")]
	Waiting,
	[DomName("playing")]
	Playing,
	[DomName("ended")]
	Ended
}
