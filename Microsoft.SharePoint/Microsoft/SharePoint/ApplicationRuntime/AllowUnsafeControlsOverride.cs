using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC4 RID: 4036
	public sealed class AllowUnsafeControlsOverride : IDisposable
	{
		// Token: 0x170031EE RID: 12782
		// (get) Token: 0x0600A3CB RID: 41931 RVA: 0x00421BCA File Offset: 0x0041FDCA
		internal static bool AlwaysBlockUnsafeControls
		{
			get
			{
				return AllowUnsafeControlsOverride.s_alwaysBlockUnsafeControls;
			}
		}

		// Token: 0x0600A3CC RID: 41932 RVA: 0x00421BD1 File Offset: 0x0041FDD1
		public AllowUnsafeControlsOverride()
		{
			ULS.SendTraceTag(539071762U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "AllowUnsafeControlsOverride () created.");
			this.m_threadIdSaved = Thread.CurrentThread.ManagedThreadId;
			this.s_savedAlwaysBlockUnsafeControls = AllowUnsafeControlsOverride.s_alwaysBlockUnsafeControls;
			AllowUnsafeControlsOverride.s_alwaysBlockUnsafeControls = true;
		}

		// Token: 0x0600A3CD RID: 41933 RVA: 0x00421C10 File Offset: 0x0041FE10
		public void Dispose()
		{
			if (this.m_isDisposed)
			{
				ULS.SendTraceTag(539071763U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "AllowUnsafeControlsOverride() disposed twice.");
				return;
			}
			if (this.m_threadIdSaved != Thread.CurrentThread.ManagedThreadId)
			{
				StackTrace stackTrace = new StackTrace();
				ULS.SendTraceTag(539071764U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "AllowUnsafeControlsOverride() disposed on the wrong thread. Original ThreadId: {0} Current ThreadId: {1} Stacktrace {2}", new object[]
				{
					this.m_threadIdSaved,
					Thread.CurrentThread.ManagedThreadId,
					stackTrace
				});
			}
			this.m_isDisposed = true;
			AllowUnsafeControlsOverride.s_alwaysBlockUnsafeControls = this.s_savedAlwaysBlockUnsafeControls;
			ULS.SendTraceTag(539071765U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "AllowUnsafeControlsOverride() disposed. AllowUnsafeControlsOverride restored to: {0}", new object[] { this.s_savedAlwaysBlockUnsafeControls.ToString() });
		}

		// Token: 0x04005E14 RID: 24084
		private bool m_isDisposed;

		// Token: 0x04005E15 RID: 24085
		private int m_threadIdSaved;

		// Token: 0x04005E16 RID: 24086
		private bool s_savedAlwaysBlockUnsafeControls;

		// Token: 0x04005E17 RID: 24087
		[ThreadStatic]
		private static bool s_alwaysBlockUnsafeControls;
	}
}
