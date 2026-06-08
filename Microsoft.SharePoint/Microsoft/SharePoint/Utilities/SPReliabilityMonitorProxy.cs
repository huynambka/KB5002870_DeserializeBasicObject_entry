using System;
using System.ComponentModel;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020038DC RID: 14556
	internal class SPReliabilityMonitorProxy : IDisposable
	{
		// Token: 0x06021B6F RID: 138095 RVA: 0x00BBF179 File Offset: 0x00BBD379
		internal SPReliabilityMonitorProxy(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag)
		{
			this.m_reliabilitymonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, SPLogType.Diagnostic, null);
		}

		// Token: 0x06021B70 RID: 138096 RVA: 0x00BBF193 File Offset: 0x00BBD393
		internal void Success()
		{
			this.m_reliabilitymonitor.Success(null);
		}

		// Token: 0x06021B71 RID: 138097 RVA: 0x00BBF1A1 File Offset: 0x00BBD3A1
		internal void ExpectedFailure(uint tag, [Localizable(false)] string message)
		{
			this.m_reliabilitymonitor.ExpectedFailure(tag, message, null);
		}

		// Token: 0x06021B72 RID: 138098 RVA: 0x00BBF1B1 File Offset: 0x00BBD3B1
		internal void UnexpectedFailure(uint tag, Exception ex)
		{
			this.m_reliabilitymonitor.UnexpectedFailure(tag, ex, null);
		}

		// Token: 0x06021B73 RID: 138099 RVA: 0x00BBF1C1 File Offset: 0x00BBD3C1
		internal void UnexpectedFailure(Exception ex)
		{
			this.m_reliabilitymonitor.UnexpectedFailure(ex, null);
		}

		// Token: 0x06021B74 RID: 138100 RVA: 0x00BBF1D0 File Offset: 0x00BBD3D0
		public void Dispose()
		{
			this.m_reliabilitymonitor.Dispose();
		}

		// Token: 0x0401B1B3 RID: 111027
		private SPReliabilityMonitor m_reliabilitymonitor;
	}
}
