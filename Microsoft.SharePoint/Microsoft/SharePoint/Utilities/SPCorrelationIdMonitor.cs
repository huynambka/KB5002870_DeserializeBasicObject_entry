using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020EB RID: 8427
	internal sealed class SPCorrelationIdMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
	{
		// Token: 0x170062E0 RID: 25312
		// (get) Token: 0x06014A9E RID: 84638 RVA: 0x007FDC93 File Offset: 0x007FBE93
		public string Name
		{
			get
			{
				return SPCorrelationIdMonitor.s_Name;
			}
		}

		// Token: 0x170062E1 RID: 25313
		// (get) Token: 0x06014A9F RID: 84639 RVA: 0x007FDC9A File Offset: 0x007FBE9A
		public object Value
		{
			get
			{
				return this.m_CorrelationId.ToString();
			}
		}

		// Token: 0x170062E2 RID: 25314
		// (get) Token: 0x06014AA0 RID: 84640 RVA: 0x007FDCAD File Offset: 0x007FBEAD
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPLogCorrelationMonitorDescription", new object[0]);
			}
		}

		// Token: 0x170062E3 RID: 25315
		// (get) Token: 0x06014AA1 RID: 84641 RVA: 0x007FDCC4 File Offset: 0x007FBEC4
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014AA2 RID: 84642 RVA: 0x007FDCC7 File Offset: 0x007FBEC7
		public SPCorrelationIdMonitor(Guid correlationId)
		{
			this.m_CorrelationId = correlationId;
		}

		// Token: 0x06014AA3 RID: 84643 RVA: 0x007FDCD6 File Offset: 0x007FBED6
		public string RenderValueForWeb()
		{
			return SPEncode.ScriptEncode(SPEncode.HtmlEncode(this.Value.ToString()));
		}

		// Token: 0x06014AA4 RID: 84644 RVA: 0x007FDCED File Offset: 0x007FBEED
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06014AA5 RID: 84645 RVA: 0x007FDCF6 File Offset: 0x007FBEF6
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x0400D77F RID: 55167
		private Guid m_CorrelationId;

		// Token: 0x0400D780 RID: 55168
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPLogCorrelationMonitorName", new object[0]);
	}
}
