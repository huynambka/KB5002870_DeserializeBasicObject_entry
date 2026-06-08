using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001617 RID: 5655
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPOneTimeSchedule : SPSchedule
	{
		// Token: 0x0600E682 RID: 59010 RVA: 0x005A8A02 File Offset: 0x005A6C02
		public SPOneTimeSchedule()
		{
			this.m_dt = DateTime.MinValue;
		}

		// Token: 0x0600E683 RID: 59011 RVA: 0x005A8A15 File Offset: 0x005A6C15
		public SPOneTimeSchedule(DateTime dt)
		{
			this.m_dt = dt;
		}

		// Token: 0x1700465C RID: 18012
		// (get) Token: 0x0600E684 RID: 59012 RVA: 0x005A8A24 File Offset: 0x005A6C24
		// (set) Token: 0x0600E685 RID: 59013 RVA: 0x005A8A2C File Offset: 0x005A6C2C
		public DateTime Time
		{
			get
			{
				return this.m_dt;
			}
			set
			{
				this.m_dt = value;
			}
		}

		// Token: 0x0600E686 RID: 59014 RVA: 0x005A8A35 File Offset: 0x005A6C35
		public override DateTime NextOccurrence(DateTime dt)
		{
			return this.m_dt;
		}

		// Token: 0x1700465D RID: 18013
		// (get) Token: 0x0600E687 RID: 59015 RVA: 0x005A8A3D File Offset: 0x005A6C3D
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescOneTime", new object[0]);
			}
		}

		// Token: 0x0600E688 RID: 59016 RVA: 0x005A8A4F File Offset: 0x005A6C4F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400910A RID: 37130
		private DateTime m_dt;
	}
}
