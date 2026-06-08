using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001379 RID: 4985
	public sealed class SPEventExecutionScope : IDisposable
	{
		// Token: 0x0600C769 RID: 51049 RVA: 0x00502AC8 File Offset: 0x00500CC8
		public static IDisposable CreateEventExecutionFiringScope(bool eventFiringEnabled)
		{
			return new SPEventExecutionScope(new bool?(eventFiringEnabled), null);
		}

		// Token: 0x0600C76A RID: 51050 RVA: 0x00502AEC File Offset: 0x00500CEC
		internal static IDisposable CreateEventExecutionExceptionTrackingScope(bool eventExceptionTrackingEnabled)
		{
			return new SPEventExecutionScope(null, new bool?(eventExceptionTrackingEnabled));
		}

		// Token: 0x0600C76B RID: 51051 RVA: 0x00502B10 File Offset: 0x00500D10
		private SPEventExecutionScope(bool? eventFiringEnabled, bool? eventExceptionTrackingEnabled)
		{
			this.SaveSettings();
			if (eventFiringEnabled != null)
			{
				SPEventManager.EventFiringDisabled = !eventFiringEnabled.Value;
			}
			if (eventExceptionTrackingEnabled != null)
			{
				SPEventManager.EventExceptionTrackingEnabled = eventExceptionTrackingEnabled.Value;
			}
			this.m_disposed = false;
			ULS.SendTraceTag(2417376U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Created SPEventExecutionScope, eventFiringEnabled = [{0}], eventExceptionTrackingEnabled = [{1}]", new object[] { eventFiringEnabled, eventExceptionTrackingEnabled });
		}

		// Token: 0x0600C76C RID: 51052 RVA: 0x00502B8D File Offset: 0x00500D8D
		public void Dispose()
		{
			if (!this.m_disposed)
			{
				this.RestoreSettings();
				this.m_disposed = true;
			}
		}

		// Token: 0x0600C76D RID: 51053 RVA: 0x00502BA4 File Offset: 0x00500DA4
		private void SaveSettings()
		{
			this.m_eventFiringEnabled = !SPEventManager.EventFiringDisabled;
			this.m_eventExceptionTrackingEnabled = SPEventManager.EventExceptionTrackingEnabled;
		}

		// Token: 0x0600C76E RID: 51054 RVA: 0x00502BBF File Offset: 0x00500DBF
		private void RestoreSettings()
		{
			SPEventManager.EventFiringDisabled = !this.m_eventFiringEnabled;
			SPEventManager.EventExceptionTrackingEnabled = this.m_eventExceptionTrackingEnabled;
		}

		// Token: 0x040080DD RID: 32989
		private bool m_disposed;

		// Token: 0x040080DE RID: 32990
		private bool m_eventFiringEnabled;

		// Token: 0x040080DF RID: 32991
		private bool m_eventExceptionTrackingEnabled;
	}
}
