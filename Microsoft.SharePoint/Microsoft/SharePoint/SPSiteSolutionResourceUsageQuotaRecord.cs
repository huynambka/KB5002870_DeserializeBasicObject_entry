using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200122B RID: 4651
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSolutionResourceUsageQuotaRecord
	{
		// Token: 0x0600B871 RID: 47217 RVA: 0x004ACF8F File Offset: 0x004AB18F
		internal SPSiteSolutionResourceUsageQuotaRecord(double resourceQuota, int recentInvocations, bool resourceQuotaExceeded)
		{
			this.m_ResourceQuota = resourceQuota;
			this.m_RecentInvocations = recentInvocations;
			this.m_ResourceQuotaExceeded = resourceQuotaExceeded;
		}

		// Token: 0x17003740 RID: 14144
		// (get) Token: 0x0600B872 RID: 47218 RVA: 0x004ACFAC File Offset: 0x004AB1AC
		public double ResourceQuota
		{
			get
			{
				return this.m_ResourceQuota;
			}
		}

		// Token: 0x17003741 RID: 14145
		// (get) Token: 0x0600B873 RID: 47219 RVA: 0x004ACFB4 File Offset: 0x004AB1B4
		public int RecentInvocations
		{
			get
			{
				return this.m_RecentInvocations;
			}
		}

		// Token: 0x17003742 RID: 14146
		// (get) Token: 0x0600B874 RID: 47220 RVA: 0x004ACFBC File Offset: 0x004AB1BC
		public bool ResourceQuotaExceeded
		{
			get
			{
				return this.m_ResourceQuotaExceeded;
			}
		}

		// Token: 0x04006D10 RID: 27920
		private readonly double m_ResourceQuota;

		// Token: 0x04006D11 RID: 27921
		private readonly int m_RecentInvocations;

		// Token: 0x04006D12 RID: 27922
		private readonly bool m_ResourceQuotaExceeded;
	}
}
