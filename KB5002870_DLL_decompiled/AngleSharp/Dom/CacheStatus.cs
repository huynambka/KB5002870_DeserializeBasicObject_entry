using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("ApplicationCache")]
public enum CacheStatus : ushort
{
	[DomName("UNCACHED")]
	Uncached,
	[DomName("IDLE")]
	Idle,
	[DomName("CHECKING")]
	Checking,
	[DomName("DOWNLOADING")]
	Downloading,
	[DomName("UPDATEREADY")]
	UpdateReady,
	[DomName("OBSOLETE")]
	Obsolete
}
