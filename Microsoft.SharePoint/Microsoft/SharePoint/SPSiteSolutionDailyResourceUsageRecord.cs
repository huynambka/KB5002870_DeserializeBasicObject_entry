using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200122A RID: 4650
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSolutionDailyResourceUsageRecord
	{
		// Token: 0x1700373B RID: 14139
		// (get) Token: 0x0600B866 RID: 47206 RVA: 0x004ACF32 File Offset: 0x004AB132
		// (set) Token: 0x0600B867 RID: 47207 RVA: 0x004ACF3A File Offset: 0x004AB13A
		public Guid SolutionId
		{
			get
			{
				return this.m_SolutionId;
			}
			set
			{
				this.m_SolutionId = value;
			}
		}

		// Token: 0x1700373C RID: 14140
		// (get) Token: 0x0600B868 RID: 47208 RVA: 0x004ACF43 File Offset: 0x004AB143
		// (set) Token: 0x0600B869 RID: 47209 RVA: 0x004ACF4B File Offset: 0x004AB14B
		public Guid ResourceId
		{
			get
			{
				return this.m_ResourceId;
			}
			set
			{
				this.m_ResourceId = value;
			}
		}

		// Token: 0x1700373D RID: 14141
		// (get) Token: 0x0600B86A RID: 47210 RVA: 0x004ACF54 File Offset: 0x004AB154
		// (set) Token: 0x0600B86B RID: 47211 RVA: 0x004ACF5C File Offset: 0x004AB15C
		public int DaysAgo
		{
			get
			{
				return this.m_DaysAgo;
			}
			set
			{
				this.m_DaysAgo = value;
			}
		}

		// Token: 0x1700373E RID: 14142
		// (get) Token: 0x0600B86C RID: 47212 RVA: 0x004ACF65 File Offset: 0x004AB165
		// (set) Token: 0x0600B86D RID: 47213 RVA: 0x004ACF6D File Offset: 0x004AB16D
		public int SampleCount
		{
			get
			{
				return this.m_SampleCount;
			}
			set
			{
				this.m_SampleCount = value;
			}
		}

		// Token: 0x1700373F RID: 14143
		// (get) Token: 0x0600B86E RID: 47214 RVA: 0x004ACF76 File Offset: 0x004AB176
		// (set) Token: 0x0600B86F RID: 47215 RVA: 0x004ACF7E File Offset: 0x004AB17E
		public double ResourceUsage
		{
			get
			{
				return this.m_ResourceUsage;
			}
			set
			{
				this.m_ResourceUsage = value;
			}
		}

		// Token: 0x04006D0B RID: 27915
		private Guid m_SolutionId;

		// Token: 0x04006D0C RID: 27916
		private Guid m_ResourceId;

		// Token: 0x04006D0D RID: 27917
		private int m_DaysAgo;

		// Token: 0x04006D0E RID: 27918
		private int m_SampleCount;

		// Token: 0x04006D0F RID: 27919
		private double m_ResourceUsage;
	}
}
