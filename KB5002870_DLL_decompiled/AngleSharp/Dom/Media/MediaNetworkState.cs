using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("HTMLMediaElement")]
public enum MediaNetworkState : ushort
{
	[DomName("NETWORK_EMPTY")]
	Empty,
	[DomName("NETWORK_IDLE")]
	Idle,
	[DomName("NETWORK_LOADING")]
	Loading,
	[DomName("NETWORK_NO_SOURCE")]
	NoSource
}
