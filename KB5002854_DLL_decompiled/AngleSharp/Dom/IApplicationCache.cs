using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("ApplicationCache")]
public interface IApplicationCache : IEventTarget
{
	[DomName("status")]
	CacheStatus Status { get; }

	[DomName("onchecking")]
	event DomEventHandler Checking;

	[DomName("onerror")]
	event DomEventHandler Error;

	[DomName("onnoupdate")]
	event DomEventHandler NoUpdate;

	[DomName("ondownloading")]
	event DomEventHandler Downloading;

	[DomName("onprogress")]
	event DomEventHandler Progress;

	[DomName("onupdateready")]
	event DomEventHandler UpdateReady;

	[DomName("oncached")]
	event DomEventHandler Cached;

	[DomName("onobsolete")]
	event DomEventHandler Obsolete;

	[DomName("update")]
	void Update();

	[DomName("abort")]
	void Abort();

	[DomName("swapCache")]
	void Swap();
}
