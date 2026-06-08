using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020C7 RID: 8391
	public class SPRerunDiscoveryJobDefinition : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x17006296 RID: 25238
		// (get) Token: 0x06014985 RID: 84357 RVA: 0x007F6E70 File Offset: 0x007F5070
		private static SPMinuteSchedule EachMinute
		{
			get
			{
				return new SPMinuteSchedule
				{
					Interval = 1
				};
			}
		}

		// Token: 0x17006297 RID: 25239
		// (get) Token: 0x06014986 RID: 84358 RVA: 0x007F6E8C File Offset: 0x007F508C
		public static SPMinuteSchedule HalfHourly
		{
			get
			{
				return new SPMinuteSchedule
				{
					Interval = 30
				};
			}
		}

		// Token: 0x17006298 RID: 25240
		// (get) Token: 0x06014987 RID: 84359 RVA: 0x007F6EA8 File Offset: 0x007F50A8
		private string ExecutionLabel
		{
			get
			{
				if (this.m_RetryCounter > 0)
				{
					return string.Concat(new object[] { "Retry Run ", this.m_RetryCounter, " of ", 5 });
				}
				return "Regularly Scheduled Run";
			}
		}

		// Token: 0x17006299 RID: 25241
		// (get) Token: 0x06014988 RID: 84360 RVA: 0x007F6EF8 File Offset: 0x007F50F8
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("RerunDiscoveryTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x1700629A RID: 25242
		// (get) Token: 0x06014989 RID: 84361 RVA: 0x007F6F0A File Offset: 0x007F510A
		public override string Description
		{
			get
			{
				return SPResource.GetString("RerunDiscoveryTimerJobDescription", new object[0]);
			}
		}

		// Token: 0x0601498A RID: 84362 RVA: 0x007F6F1C File Offset: 0x007F511C
		public SPRerunDiscoveryJobDefinition()
			: base("job-rerun-discovery", SPFarm.Local.TimerService)
		{
		}

		// Token: 0x0601498B RID: 84363 RVA: 0x007F6F34 File Offset: 0x007F5134
		public override void Execute(SPJobState jobState)
		{
			ULS.SendTraceTag(1451862U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Executing SPRerunDiscoveryJobDefinition: {0}", new object[] { this.ExecutionLabel });
			bool flag = true;
			SPFileUrlRedirectManager local = SPFileUrlRedirectManager.Local;
			foreach (SPPersistedProofKeySet sppersistedProofKeySet in local.DiscoveryProofKeys)
			{
				try
				{
					if (!local.RefreshProofKeysViaDiscovery(sppersistedProofKeySet))
					{
						flag = false;
					}
				}
				catch (Exception ex)
				{
					this.ScheduleNextRetry();
					ULS.SendTraceTag(1708998U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exception in RerunDiscovery Timer Job for server {0}:  \n{1}", new object[] { sppersistedProofKeySet.ServerName, ex });
					throw;
				}
			}
			if (flag)
			{
				int num = this.m_RetryCounter + 1;
				if (this.m_RetryCounter > 0)
				{
					this.ResetSchedule();
				}
				ULS.SendTraceTag(2172638U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RerunDiscovery Timer Job succeeded for all servers after {0} attempt(s).", new object[] { num });
				return;
			}
			this.ScheduleNextRetry();
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ProofTokenValidationFailed", new object[0]));
		}

		// Token: 0x0601498C RID: 84364 RVA: 0x007F706C File Offset: 0x007F526C
		private void ResetSchedule()
		{
			this.m_RetryCounter = 0;
			base.Schedule = SPRerunDiscoveryJobDefinition.HalfHourly;
			this.Update();
		}

		// Token: 0x0601498D RID: 84365 RVA: 0x007F7088 File Offset: 0x007F5288
		private void ScheduleNextRetry()
		{
			if (this.m_RetryCounter == 0)
			{
				base.Schedule = SPRerunDiscoveryJobDefinition.EachMinute;
			}
			if (this.m_RetryCounter < 5)
			{
				this.m_RetryCounter++;
				this.Update();
				ULS.SendTraceTag(2172639U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "RerunDiscovery Timer Job failed for some server.  Scheduling retry attempt {0}", new object[] { this.m_RetryCounter });
				return;
			}
			this.ResetSchedule();
			ULS.SendTraceTag(2172640U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "RerunDiscovery Timer Job failed all {0} retry attempts! Awaiting the next regularly scheduled attempt to rerun.", new object[] { 5 });
		}

		// Token: 0x0400D708 RID: 55048
		private const int MaxRetryCount = 5;

		// Token: 0x0400D709 RID: 55049
		[Persisted]
		private int m_RetryCounter;
	}
}
