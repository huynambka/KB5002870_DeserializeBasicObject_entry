using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationRuntime;

public sealed class AllowUnsafeControlsOverride : IDisposable
{
	private bool m_isDisposed;

	private int m_threadIdSaved;

	private bool s_savedAlwaysBlockUnsafeControls;

	[ThreadStatic]
	private static bool s_alwaysBlockUnsafeControls;

	internal static bool AlwaysBlockUnsafeControls => s_alwaysBlockUnsafeControls;

	public AllowUnsafeControlsOverride()
	{
		ULS.SendTraceTag(539071762u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "AllowUnsafeControlsOverride () created.");
		m_threadIdSaved = Thread.CurrentThread.ManagedThreadId;
		s_savedAlwaysBlockUnsafeControls = s_alwaysBlockUnsafeControls;
		s_alwaysBlockUnsafeControls = true;
	}

	public void Dispose()
	{
		if (m_isDisposed)
		{
			ULS.SendTraceTag(539071763u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "AllowUnsafeControlsOverride() disposed twice.");
			return;
		}
		if (m_threadIdSaved != Thread.CurrentThread.ManagedThreadId)
		{
			StackTrace stackTrace = new StackTrace();
			ULS.SendTraceTag(539071764u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AllowUnsafeControlsOverride() disposed on the wrong thread. Original ThreadId: {0} Current ThreadId: {1} Stacktrace {2}", m_threadIdSaved, Thread.CurrentThread.ManagedThreadId, stackTrace);
		}
		m_isDisposed = true;
		s_alwaysBlockUnsafeControls = s_savedAlwaysBlockUnsafeControls;
		ULS.SendTraceTag(539071765u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "AllowUnsafeControlsOverride() disposed. AllowUnsafeControlsOverride restored to: {0}", s_savedAlwaysBlockUnsafeControls.ToString());
	}
}
