using System;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200201B RID: 8219
	public class SPClaimsCounterScope : IDisposable
	{
		// Token: 0x06014421 RID: 82977 RVA: 0x007D5518 File Offset: 0x007D3718
		public SPClaimsCounterScope()
		{
			SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
			if (local == null)
			{
				ULS.SendTraceTag(2160790U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsCounterScope: No SPRequestUsageMonitoredScope available so not loging.");
				this.m_LogTime = false;
				return;
			}
			if ((this.m_Counter = local.GetMonitor<SPClaimsCounter>()) == null)
			{
				ULS.SendTraceTag(2160791U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsCounterScope: No SPClaimsCounter available on SPRequestUsageMonitoredScope.");
				this.m_LogTime = false;
				return;
			}
			this.m_LogTime = true;
			this.m_Scope = new SPMonitoredScope("SPClaimsCounterScope");
		}

		// Token: 0x06014422 RID: 82978 RVA: 0x007D5598 File Offset: 0x007D3798
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06014423 RID: 82979 RVA: 0x007D55A8 File Offset: 0x007D37A8
		protected virtual void Dispose(bool disposing)
		{
			if (this.m_LogTime)
			{
				SPExecutionTimeCounter monitor;
				if (this.m_Scope == null)
				{
					ULS.SendTraceTag(2160792U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsCounterScope: No SPMonitoredScope available.");
				}
				else if ((monitor = this.m_Scope.GetMonitor<SPExecutionTimeCounter>()) == null)
				{
					ULS.SendTraceTag(2160793U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsCounterScope: No SPExecutionTimeCounter available.");
				}
				else if (!(Thread.CurrentPrincipal is IClaimsPrincipal))
				{
					this.m_Counter.ClaimsAuthenticationTimeType = SPClaimsAuthenticationTimeCategory.ClaimsIdentityNotSet;
					this.m_Counter.ClaimsAuthenticationTime += monitor.ElapsedTime.Ticks;
				}
				else
				{
					this.m_Counter.ClaimsAuthenticationTime += monitor.ElapsedTime.Ticks;
				}
			}
			if (this.m_Scope != null)
			{
				this.m_Scope.Dispose();
			}
		}

		// Token: 0x0400D415 RID: 54293
		private bool m_LogTime;

		// Token: 0x0400D416 RID: 54294
		private SPMonitoredScope m_Scope;

		// Token: 0x0400D417 RID: 54295
		private SPClaimsCounter m_Counter;
	}
}
