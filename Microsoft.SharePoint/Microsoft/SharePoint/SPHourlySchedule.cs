using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200161A RID: 5658
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHourlySchedule : SPSchedule
	{
		// Token: 0x0600E699 RID: 59033 RVA: 0x005A8CDC File Offset: 0x005A6EDC
		public SPHourlySchedule()
		{
			this.m_lBeginMin = 0;
			this.m_lEndMin = 0;
		}

		// Token: 0x17004664 RID: 18020
		// (get) Token: 0x0600E69A RID: 59034 RVA: 0x005A8CF2 File Offset: 0x005A6EF2
		// (set) Token: 0x0600E69B RID: 59035 RVA: 0x005A8CFA File Offset: 0x005A6EFA
		public int BeginMinute
		{
			get
			{
				return this.m_lBeginMin;
			}
			set
			{
				if (value < 0 || value > 59)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lBeginMin = value;
			}
		}

		// Token: 0x17004665 RID: 18021
		// (get) Token: 0x0600E69C RID: 59036 RVA: 0x005A8D17 File Offset: 0x005A6F17
		// (set) Token: 0x0600E69D RID: 59037 RVA: 0x005A8D1F File Offset: 0x005A6F1F
		public int EndMinute
		{
			get
			{
				return this.m_lEndMin;
			}
			set
			{
				if (value < 0 || value > 59)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lEndMin = value;
			}
		}

		// Token: 0x0600E69E RID: 59038 RVA: 0x005A8D3C File Offset: 0x005A6F3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string text = "hourly ";
			if (this.IsFixed)
			{
				text += string.Format(CultureInfo.InvariantCulture, "at {0}", new object[] { this.m_lBeginMin });
			}
			else
			{
				text += string.Format(CultureInfo.InvariantCulture, "between {0} and {1}", new object[] { this.m_lBeginMin, this.m_lEndMin });
			}
			return text;
		}

		// Token: 0x0600E69F RID: 59039 RVA: 0x005A8DC0 File Offset: 0x005A6FC0
		public override DateTime NextOccurrence(DateTime dt)
		{
			DateTime dateTime = new DateTime(2004, 1, 1, 0, this.m_lBeginMin, 0);
			dt = base.RoundToMinute(dt, dateTime);
			if (this.IsFixed)
			{
				return dt;
			}
			dateTime = new DateTime(2004, 1, 1, 0, this.m_lEndMin, 0);
			DateTime dateTime2 = base.RoundToMinute(dt, dateTime);
			return base.RandomizeOccurrence(dt, dateTime2);
		}

		// Token: 0x17004666 RID: 18022
		// (get) Token: 0x0600E6A0 RID: 59040 RVA: 0x005A8E1E File Offset: 0x005A701E
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescHourly", new object[0]);
			}
		}

		// Token: 0x17004667 RID: 18023
		// (get) Token: 0x0600E6A1 RID: 59041 RVA: 0x005A8E30 File Offset: 0x005A7030
		internal bool IsFixed
		{
			get
			{
				return base.WasFixed && this.m_lBeginMin == this.m_lEndMin;
			}
		}

		// Token: 0x0400910F RID: 37135
		private int m_lBeginMin;

		// Token: 0x04009110 RID: 37136
		private int m_lEndMin;
	}
}
