using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A24 RID: 2596
	[Guid("fdb2aaa5-5635-4d2c-a841-82618c8c2aba")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPSyncClientThrottlingSettings : SPPersistedObject
	{
		// Token: 0x06006C94 RID: 27796 RVA: 0x0032EFED File Offset: 0x0032D1ED
		public SPSyncClientThrottlingSettings()
		{
		}

		// Token: 0x06006C95 RID: 27797 RVA: 0x0032EFF5 File Offset: 0x0032D1F5
		public SPSyncClientThrottlingSettings(SPWebApplication webApp)
			: base(string.Empty, webApp)
		{
		}

		// Token: 0x17001EC9 RID: 7881
		// (get) Token: 0x06006C96 RID: 27798 RVA: 0x0032F003 File Offset: 0x0032D203
		public SPHealthScoreThrottlingThresholds HealthScoreThrottlingThresholds
		{
			get
			{
				if (this.m_healthScoreThrottlingThresholds == null)
				{
					this.m_healthScoreThrottlingThresholds = SPHealthScoreThrottlingThresholds.GetDefault(this);
				}
				return this.m_healthScoreThrottlingThresholds;
			}
		}

		// Token: 0x17001ECA RID: 7882
		// (get) Token: 0x06006C97 RID: 27799 RVA: 0x0032F020 File Offset: 0x0032D220
		public SPSiteNGSCResourceTrackingSettings SiteResourceTrackingSettings
		{
			get
			{
				if (this.m_resourceTrackingSettings == null)
				{
					SPSiteNGSCResourceTrackingSettings spsiteNGSCResourceTrackingSettings = new SPSiteNGSCResourceTrackingSettings(base.Farm);
					this.m_resourceTrackingSettings = spsiteNGSCResourceTrackingSettings;
				}
				return this.m_resourceTrackingSettings;
			}
		}

		// Token: 0x17001ECB RID: 7883
		// (get) Token: 0x06006C98 RID: 27800 RVA: 0x0032F04E File Offset: 0x0032D24E
		public SPExponentialRetrySettings RetrySettings
		{
			get
			{
				if (this.m_retrySettings == null)
				{
					this.m_retrySettings = SPExponentialRetrySettings.GetDefault(this);
				}
				return this.m_retrySettings;
			}
		}

		// Token: 0x06006C99 RID: 27801 RVA: 0x0032F06A File Offset: 0x0032D26A
		public HealthScoreThrottingState GetThrottingState(SPWebApplication spWebApp)
		{
			return this.HealthScoreThrottlingThresholds.GetHealthScoreThrottingState(spWebApp);
		}

		// Token: 0x06006C9A RID: 27802 RVA: 0x0032F078 File Offset: 0x0032D278
		public int GetRetryInterval(int retriedTimes)
		{
			return this.RetrySettings.GetRetryInterval(retriedTimes);
		}

		// Token: 0x06006C9B RID: 27803 RVA: 0x0032F086 File Offset: 0x0032D286
		public override void Update()
		{
			if (this.m_healthScoreThrottlingThresholds != null)
			{
				this.m_healthScoreThrottlingThresholds.Update();
			}
			base.Update();
		}

		// Token: 0x04003FB0 RID: 16304
		[Persisted]
		private SPHealthScoreThrottlingThresholds m_healthScoreThrottlingThresholds;

		// Token: 0x04003FB1 RID: 16305
		[Persisted]
		private SPSiteNGSCResourceTrackingSettings m_resourceTrackingSettings;

		// Token: 0x04003FB2 RID: 16306
		[Persisted]
		private SPExponentialRetrySettings m_retrySettings;
	}
}
