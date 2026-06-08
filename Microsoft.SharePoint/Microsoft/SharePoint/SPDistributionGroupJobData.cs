using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014A9 RID: 5289
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDistributionGroupJobData
	{
		// Token: 0x17004199 RID: 16793
		// (get) Token: 0x0600D67C RID: 54908 RVA: 0x0054C762 File Offset: 0x0054A962
		public int JobId
		{
			get
			{
				return this.m_JobId;
			}
		}

		// Token: 0x1700419A RID: 16794
		// (get) Token: 0x0600D67D RID: 54909 RVA: 0x0054C76A File Offset: 0x0054A96A
		public SPDistributionGroupJobType JobType
		{
			get
			{
				return this.m_JobType;
			}
		}

		// Token: 0x0600D67E RID: 54910 RVA: 0x0054C772 File Offset: 0x0054A972
		internal SPDistributionGroupJobData(int jobId, SPDistributionGroupJobType jobType)
		{
			this.m_JobId = jobId;
			this.m_JobType = jobType;
		}

		// Token: 0x04008760 RID: 34656
		private int m_JobId;

		// Token: 0x04008761 RID: 34657
		private SPDistributionGroupJobType m_JobType;
	}
}
