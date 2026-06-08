using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200208B RID: 8331
	public class SPOutboundCallScope : IDisposable
	{
		// Token: 0x060147B1 RID: 83889 RVA: 0x007ED9D0 File Offset: 0x007EBBD0
		public SPOutboundCallScope(string name)
		{
			this.m_Name = name;
			if (this.FlightEnabled)
			{
				SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
				if (local == null)
				{
					ULS.SendTraceTag(7864837U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimsCounterScope: No SPRequestUsageMonitoredScope available so not loging.");
					this.m_ShouldLog = false;
				}
				else if (local.GetMonitor<SPOutboundCallCounter>() == null)
				{
					ULS.SendTraceTag(7864838U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOutboundCallScope: No SPOutboundCallCounter available on SPRequestUsageMonitoredScope.");
					this.m_ShouldLog = false;
				}
				else
				{
					this.m_ShouldLog = true;
					this.m_ExecutionTimeCounter = new SPExecutionTimeCounter();
				}
				this.PushParent();
			}
		}

		// Token: 0x1700623D RID: 25149
		// (get) Token: 0x060147B2 RID: 83890 RVA: 0x007EDA64 File Offset: 0x007EBC64
		// (set) Token: 0x060147B3 RID: 83891 RVA: 0x007EDA7A File Offset: 0x007EBC7A
		internal static SPOutboundCallScope Current
		{
			get
			{
				return SPThreadContext.Items["SPOutboundCallScope"] as SPOutboundCallScope;
			}
			private set
			{
				SPThreadContext.Items["SPOutboundCallScope"] = value;
			}
		}

		// Token: 0x1700623E RID: 25150
		// (get) Token: 0x060147B4 RID: 83892 RVA: 0x007EDA8C File Offset: 0x007EBC8C
		private bool FlightEnabled
		{
			get
			{
				if (this.m_FlightEnabled == null)
				{
					this.m_FlightEnabled = new bool?(VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableOutboundCallCounter));
				}
				return this.m_FlightEnabled.Value;
			}
		}

		// Token: 0x060147B5 RID: 83893 RVA: 0x007EDABB File Offset: 0x007EBCBB
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060147B6 RID: 83894 RVA: 0x007EDACC File Offset: 0x007EBCCC
		protected virtual void Dispose(bool disposing)
		{
			if (this.FlightEnabled && !this.m_Disposed)
			{
				if (this.m_ShouldLog)
				{
					if (this.m_ExecutionTimeCounter == null)
					{
						ULS.SendTraceTag(7864839U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Monitorable, "SPOutboundCallScope: No SPExecutionTimeCounter available.");
					}
					else
					{
						try
						{
							TimeSpan elapsedTime = this.m_ExecutionTimeCounter.ElapsedTime;
							bool flag = this.HasParent();
							SPOutboundCallCounter.IncrementValue(this.m_Name, (long)elapsedTime.TotalMilliseconds, flag);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(7864840U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "SPOutboundCallScope: Failed to update outbound call counter. Exception: {0}", new object[] { ex.ToString() });
						}
					}
				}
				this.PopParent();
				this.m_Disposed = true;
			}
		}

		// Token: 0x060147B7 RID: 83895 RVA: 0x007EDB88 File Offset: 0x007EBD88
		private void PushParent()
		{
			this.m_Parent = SPOutboundCallScope.Current;
			SPOutboundCallScope.Current = this;
		}

		// Token: 0x060147B8 RID: 83896 RVA: 0x007EDB9C File Offset: 0x007EBD9C
		private void PopParent()
		{
			SPOutboundCallScope spoutboundCallScope = SPOutboundCallScope.Current;
			if (this != spoutboundCallScope)
			{
				ULS.SendTraceTag(7864841U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Monitorable, "The authentication context scope is not the current scope for the thread.");
				return;
			}
			SPOutboundCallScope.Current = this.m_Parent;
		}

		// Token: 0x060147B9 RID: 83897 RVA: 0x007EDBD5 File Offset: 0x007EBDD5
		private bool HasParent()
		{
			return null != this.m_Parent;
		}

		// Token: 0x0400D621 RID: 54817
		private const string ContextScopeKey = "SPOutboundCallScope";

		// Token: 0x0400D622 RID: 54818
		private bool m_ShouldLog;

		// Token: 0x0400D623 RID: 54819
		private SPExecutionTimeCounter m_ExecutionTimeCounter;

		// Token: 0x0400D624 RID: 54820
		private string m_Name = string.Empty;

		// Token: 0x0400D625 RID: 54821
		private SPOutboundCallScope m_Parent;

		// Token: 0x0400D626 RID: 54822
		private bool m_Disposed;

		// Token: 0x0400D627 RID: 54823
		private bool? m_FlightEnabled;
	}
}
