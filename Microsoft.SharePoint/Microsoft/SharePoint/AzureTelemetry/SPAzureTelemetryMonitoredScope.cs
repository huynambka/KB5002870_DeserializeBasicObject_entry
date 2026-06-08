using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.AzureTelemetry
{
	// Token: 0x0200102F RID: 4143
	internal class SPAzureTelemetryMonitoredScope : IClientServiceMonitoredScope, IDisposable
	{
		// Token: 0x0600A74D RID: 42829 RVA: 0x0043C1D0 File Offset: 0x0043A3D0
		public static EventHandler WrapEventHandler(string tenant, string workload, string stage, EventHandler eventHandler)
		{
			return delegate(object sender, EventArgs e)
			{
				using (new SPAzureTelemetryMonitoredScope(tenant, workload, stage))
				{
					eventHandler(sender, e);
				}
			};
		}

		// Token: 0x0600A74E RID: 42830 RVA: 0x0043C20B File Offset: 0x0043A40B
		public SPAzureTelemetryMonitoredScope(string tenant, string workload, string stage)
		{
			this.m_tenant = tenant;
			this.m_workload = workload;
			this.m_stage = stage;
			this.m_startTimestamp = SPAzureTelemetryClient.CurrentTimestamp;
		}

		// Token: 0x170032DB RID: 13019
		// (get) Token: 0x0600A74F RID: 42831 RVA: 0x0043C233 File Offset: 0x0043A433
		protected virtual bool IsEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600A750 RID: 42832 RVA: 0x0043C236 File Offset: 0x0043A436
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600A751 RID: 42833 RVA: 0x0043C248 File Offset: 0x0043A448
		protected virtual void Dispose(bool disposing)
		{
			if (this.m_startTimestamp != 0)
			{
				if (disposing)
				{
					try
					{
						if (this.IsEnabled)
						{
							int latency = SPAzureTelemetryClient.GetLatency(this.m_startTimestamp);
							SPAzureTelemetryClient.SharedInstance.LogHealth1Point(this.m_tenant, this.m_workload, this.m_stage, latency);
						}
						else
						{
							ULS.SendTraceTag(6902091U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "[Azure Telemetry] Tenant='{0}', Workload='{1}', Stage='{2}' is NOT enabled. Skipping.", new object[] { this.m_tenant, this.m_workload, this.m_stage });
						}
						goto IL_00E7;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6902092U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "[Azure Telemetry] Exception caught while desposing of SPAzureTelemetryMonitoredScope. \n{0}", new object[] { ex.ToString() });
						goto IL_00E7;
					}
				}
				ULS.SendTraceTag(6902093U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "[Azure Telemetry] Tenant='{0}', Workload='{1}', Stage='{2}' is being finalized without being disposed of. Skipping.", new object[] { this.m_tenant, this.m_workload, this.m_stage });
				IL_00E7:
				this.m_tenant = null;
				this.m_workload = null;
				this.m_stage = null;
				this.m_startTimestamp = 0;
			}
		}

		// Token: 0x0600A752 RID: 42834 RVA: 0x0043C368 File Offset: 0x0043A568
		public void LogException(Exception exception)
		{
			if (exception != null)
			{
				ULS.SendTraceTag(7376924U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "[Azure Telemetry] Hosted exception. Tenant='{0}', Workload='{1}', Stage='{2}'.\n{3}", new object[]
				{
					this.m_tenant,
					this.m_workload,
					this.m_stage,
					exception.ToString()
				});
			}
		}

		// Token: 0x040060B3 RID: 24755
		private string m_tenant;

		// Token: 0x040060B4 RID: 24756
		private string m_workload;

		// Token: 0x040060B5 RID: 24757
		private string m_stage;

		// Token: 0x040060B6 RID: 24758
		private int m_startTimestamp;
	}
}
