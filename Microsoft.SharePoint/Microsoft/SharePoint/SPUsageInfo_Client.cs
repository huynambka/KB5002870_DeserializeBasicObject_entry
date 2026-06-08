using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200164D RID: 5709
	[ClientCallableType(Name = "UsageInfo", ServerTypeId = "7ec28504-35f9-4fcf-a09f-401024417292", ValueObject = true)]
	internal class SPUsageInfo_Client
	{
		// Token: 0x0600E848 RID: 59464 RVA: 0x005B1954 File Offset: 0x005AFB54
		internal SPUsageInfo_Client()
		{
		}

		// Token: 0x0600E849 RID: 59465 RVA: 0x005B195C File Offset: 0x005AFB5C
		internal SPUsageInfo_Client(SPSite.UsageInfo usage, SPQuota quota)
		{
			this.m_storage = usage.Storage;
			if (quota != null && quota.StorageMaximumLevel != 0L)
			{
				this.m_storagePercentage = (double)this.m_storage / (double)quota.StorageMaximumLevel;
			}
			this.m_bandwidth = usage.Bandwidth;
			this.m_visits = usage.Visits;
			this.m_hits = usage.Hits;
			this.m_discussionStorage = usage.DiscussionStorage;
		}

		// Token: 0x170046DE RID: 18142
		// (get) Token: 0x0600E84A RID: 59466 RVA: 0x005B19D2 File Offset: 0x005AFBD2
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
		public long Storage
		{
			get
			{
				return this.m_storage;
			}
		}

		// Token: 0x170046DF RID: 18143
		// (get) Token: 0x0600E84B RID: 59467 RVA: 0x005B19DA File Offset: 0x005AFBDA
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 1)]
		public double StoragePercentageUsed
		{
			get
			{
				return this.m_storagePercentage;
			}
		}

		// Token: 0x170046E0 RID: 18144
		// (get) Token: 0x0600E84C RID: 59468 RVA: 0x005B19E2 File Offset: 0x005AFBE2
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
		public long Bandwidth
		{
			get
			{
				return this.m_bandwidth;
			}
		}

		// Token: 0x170046E1 RID: 18145
		// (get) Token: 0x0600E84D RID: 59469 RVA: 0x005B19EA File Offset: 0x005AFBEA
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
		public long Visits
		{
			get
			{
				return this.m_visits;
			}
		}

		// Token: 0x170046E2 RID: 18146
		// (get) Token: 0x0600E84E RID: 59470 RVA: 0x005B19F2 File Offset: 0x005AFBF2
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
		[ClientCallable]
		public long Hits
		{
			get
			{
				return this.m_hits;
			}
		}

		// Token: 0x170046E3 RID: 18147
		// (get) Token: 0x0600E84F RID: 59471 RVA: 0x005B19FA File Offset: 0x005AFBFA
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
		[ClientCallable]
		public long DiscussionStorage
		{
			get
			{
				return this.m_discussionStorage;
			}
		}

		// Token: 0x0400920D RID: 37389
		private long m_storage;

		// Token: 0x0400920E RID: 37390
		private double m_storagePercentage;

		// Token: 0x0400920F RID: 37391
		private long m_bandwidth;

		// Token: 0x04009210 RID: 37392
		private long m_visits;

		// Token: 0x04009211 RID: 37393
		private long m_hits;

		// Token: 0x04009212 RID: 37394
		private long m_discussionStorage;
	}
}
