using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003426 RID: 13350
	internal class SyncQueryResults : SyncRecordCollection
	{
		// Token: 0x1700A08E RID: 41102
		// (get) Token: 0x0601F26E RID: 127598 RVA: 0x00AB6B54 File Offset: 0x00AB4D54
		public static SyncQueryResults ResyncNeeded
		{
			get
			{
				return new SyncQueryResults
				{
					SyncStatus = SyncStatus.ResyncNeeded
				};
			}
		}

		// Token: 0x1700A08F RID: 41103
		// (get) Token: 0x0601F26F RID: 127599 RVA: 0x00AB6B6F File Offset: 0x00AB4D6F
		// (set) Token: 0x0601F270 RID: 127600 RVA: 0x00AB6B77 File Offset: 0x00AB4D77
		internal SiteQuota SiteQuota
		{
			get
			{
				return this.m_sq;
			}
			set
			{
				base.ThrowIfReadOnly();
				this.m_sq = value;
			}
		}

		// Token: 0x1700A090 RID: 41104
		// (get) Token: 0x0601F271 RID: 127601 RVA: 0x00AB6B86 File Offset: 0x00AB4D86
		internal QuotaState QuotaState
		{
			get
			{
				if (this.m_sq != null)
				{
					return this.m_sq.QuotaState;
				}
				return QuotaState.NotSet;
			}
		}

		// Token: 0x1700A091 RID: 41105
		// (get) Token: 0x0601F272 RID: 127602 RVA: 0x00AB6B9D File Offset: 0x00AB4D9D
		// (set) Token: 0x0601F273 RID: 127603 RVA: 0x00AB6BA5 File Offset: 0x00AB4DA5
		public SyncStatus SyncStatus { get; set; }

		// Token: 0x1700A092 RID: 41106
		// (get) Token: 0x0601F274 RID: 127604 RVA: 0x00AB6BAE File Offset: 0x00AB4DAE
		// (set) Token: 0x0601F275 RID: 127605 RVA: 0x00AB6BB6 File Offset: 0x00AB4DB6
		internal ResyncNeededType ResyncNeededType { get; set; }

		// Token: 0x1700A093 RID: 41107
		// (get) Token: 0x0601F276 RID: 127606 RVA: 0x00AB6BBF File Offset: 0x00AB4DBF
		// (set) Token: 0x0601F277 RID: 127607 RVA: 0x00AB6BC7 File Offset: 0x00AB4DC7
		internal SyncRestrictedFeatures SyncRestrictions { get; set; }

		// Token: 0x1700A094 RID: 41108
		// (get) Token: 0x0601F278 RID: 127608 RVA: 0x00AB6BD0 File Offset: 0x00AB4DD0
		// (set) Token: 0x0601F279 RID: 127609 RVA: 0x00AB6BD8 File Offset: 0x00AB4DD8
		internal string ResyncReason { get; set; }

		// Token: 0x1700A095 RID: 41109
		// (get) Token: 0x0601F27A RID: 127610 RVA: 0x00AB6BE1 File Offset: 0x00AB4DE1
		// (set) Token: 0x0601F27B RID: 127611 RVA: 0x00AB6BE9 File Offset: 0x00AB4DE9
		internal IrmState IrmState { get; set; }

		// Token: 0x04019A20 RID: 104992
		private SiteQuota m_sq;
	}
}
