using System;
using System.Threading;

namespace Microsoft.Owin.Host.SystemWeb;

internal static class OwinApplication
{
	private static Lazy<OwinAppContext> _instance = new Lazy<OwinAppContext>(OwinBuilder.Build);

	private static ShutdownDetector _detector;

	internal static OwinAppContext Instance
	{
		get
		{
			return _instance.Value;
		}
		set
		{
			_instance = new Lazy<OwinAppContext>(() => value);
		}
	}

	internal static Func<OwinAppContext> Accessor
	{
		get
		{
			return () => _instance.Value;
		}
		set
		{
			_instance = new Lazy<OwinAppContext>(value);
		}
	}

	internal static CancellationToken ShutdownToken => LazyInitializer.EnsureInitialized(ref _detector, InitShutdownDetector).Token;

	private static ShutdownDetector InitShutdownDetector()
	{
		ShutdownDetector shutdownDetector = new ShutdownDetector();
		shutdownDetector.Initialize();
		return shutdownDetector;
	}
}
