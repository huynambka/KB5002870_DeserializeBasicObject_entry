using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Interfaces
{
	// Token: 0x02001BC8 RID: 7112
	internal class SharePointMonitorAdapter : ISharePointMonitor, IDisposable
	{
		// Token: 0x06011A18 RID: 72216 RVA: 0x006D4FB3 File Offset: 0x006D31B3
		internal SharePointMonitorAdapter(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag)
		{
			this.monitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, SPLogType.Engagement, null);
		}

		// Token: 0x06011A19 RID: 72217 RVA: 0x006D4FCD File Offset: 0x006D31CD
		public void Dispose()
		{
			this.monitor.Dispose();
		}

		// Token: 0x06011A1A RID: 72218 RVA: 0x006D4FDA File Offset: 0x006D31DA
		public void ExpectedFailure(uint tag, string message, Dictionary<string, object> properties = null)
		{
			this.monitor.ExpectedFailure(tag, message, properties);
		}

		// Token: 0x06011A1B RID: 72219 RVA: 0x006D4FEA File Offset: 0x006D31EA
		public void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
		{
			this.monitor.ExpectedFailure(tag, ex, properties);
		}

		// Token: 0x06011A1C RID: 72220 RVA: 0x006D4FFA File Offset: 0x006D31FA
		public void Success(Dictionary<string, object> properties = null)
		{
			this.monitor.Success(properties);
		}

		// Token: 0x06011A1D RID: 72221 RVA: 0x006D5008 File Offset: 0x006D3208
		public void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null)
		{
			this.monitor.UnexpectedFailure(ex, properties);
		}

		// Token: 0x06011A1E RID: 72222 RVA: 0x006D5018 File Offset: 0x006D3218
		public void WriteUsageTag(uint tag, string devCommentIgnored, Dictionary<string, object> props)
		{
			SPReliabilityMonitorBase.WriteUsageTag(tag, devCommentIgnored, null, default(Guid), props, null);
		}

		// Token: 0x0400B967 RID: 47463
		private SPReliabilityMonitor monitor;
	}
}
