using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001685 RID: 5765
	[ClientCallableType(Name = "UpgradeInfo", ValueObject = true, ServerTypeId = "{a012e5fa-a28f-4232-9561-c4033f61c889}", SampleUrl = "{apiroot}/site/UpgradeInfo")]
	public sealed class SPSiteUpgradeInfo
	{
		// Token: 0x1700478B RID: 18315
		// (get) Token: 0x0600EA3B RID: 59963 RVA: 0x005B974C File Offset: 0x005B794C
		[ClientCallable]
		public SPSiteUpgradeStatus Status
		{
			get
			{
				return this.m_sessionInfo.Status;
			}
		}

		// Token: 0x1700478C RID: 18316
		// (get) Token: 0x0600EA3C RID: 59964 RVA: 0x005B9759 File Offset: 0x005B7959
		[ClientCallable]
		public SPSiteUpgradeType UpgradeType
		{
			get
			{
				return this.m_sessionInfo.UpgradeType;
			}
		}

		// Token: 0x1700478D RID: 18317
		// (get) Token: 0x0600EA3D RID: 59965 RVA: 0x005B9766 File Offset: 0x005B7966
		[ClientCallable]
		public int Errors
		{
			get
			{
				return this.m_sessionInfo.Errors;
			}
		}

		// Token: 0x1700478E RID: 18318
		// (get) Token: 0x0600EA3E RID: 59966 RVA: 0x005B9773 File Offset: 0x005B7973
		[ClientCallable]
		public int Warnings
		{
			get
			{
				return this.m_sessionInfo.Warnings;
			}
		}

		// Token: 0x1700478F RID: 18319
		// (get) Token: 0x0600EA3F RID: 59967 RVA: 0x005B9780 File Offset: 0x005B7980
		[ClientCallable]
		public DateTime RequestDate
		{
			get
			{
				return this.m_sessionInfo.RequestDate;
			}
		}

		// Token: 0x17004790 RID: 18320
		// (get) Token: 0x0600EA40 RID: 59968 RVA: 0x005B978D File Offset: 0x005B798D
		[ClientCallable]
		public DateTime StartTime
		{
			get
			{
				return this.m_sessionInfo.StartTime;
			}
		}

		// Token: 0x17004791 RID: 18321
		// (get) Token: 0x0600EA41 RID: 59969 RVA: 0x005B979A File Offset: 0x005B799A
		[ClientCallable]
		public DateTime LastUpdated
		{
			get
			{
				return this.m_sessionInfo.LastUpdated;
			}
		}

		// Token: 0x17004792 RID: 18322
		// (get) Token: 0x0600EA42 RID: 59970 RVA: 0x005B97A7 File Offset: 0x005B79A7
		[ClientCallable]
		public int RetryCount
		{
			get
			{
				return this.m_sessionInfo.RetryCount;
			}
		}

		// Token: 0x17004793 RID: 18323
		// (get) Token: 0x0600EA43 RID: 59971 RVA: 0x005B97B4 File Offset: 0x005B79B4
		[ClientCallable]
		public string LogFile
		{
			get
			{
				return this.m_sessionInfo.LogFile;
			}
		}

		// Token: 0x17004794 RID: 18324
		// (get) Token: 0x0600EA44 RID: 59972 RVA: 0x005B97C1 File Offset: 0x005B79C1
		[ClientCallable]
		public string ErrorFile
		{
			get
			{
				return this.m_sessionInfo.ErrorFile;
			}
		}

		// Token: 0x0600EA45 RID: 59973 RVA: 0x005B97CE File Offset: 0x005B79CE
		internal SPSiteUpgradeInfo(SPSiteUpgradeSessionInfo sessionInfo)
		{
			this.m_sessionInfo = sessionInfo;
		}

		// Token: 0x0400930B RID: 37643
		private SPSiteUpgradeSessionInfo m_sessionInfo;
	}
}
