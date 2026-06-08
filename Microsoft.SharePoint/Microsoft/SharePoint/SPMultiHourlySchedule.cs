using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200161B RID: 5659
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPMultiHourlySchedule : SPSchedule
	{
		// Token: 0x0600E6A2 RID: 59042 RVA: 0x005A8E4A File Offset: 0x005A704A
		public SPMultiHourlySchedule()
		{
			this.m_lHourlyInterval = 2;
		}

		// Token: 0x17004668 RID: 18024
		// (get) Token: 0x0600E6A3 RID: 59043 RVA: 0x005A8E59 File Offset: 0x005A7059
		// (set) Token: 0x0600E6A4 RID: 59044 RVA: 0x005A8E61 File Offset: 0x005A7061
		public int Interval
		{
			get
			{
				return this.m_lHourlyInterval;
			}
			set
			{
				if (value < 1 || value > 23)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lHourlyInterval = value;
			}
		}

		// Token: 0x0600E6A5 RID: 59045 RVA: 0x005A8E80 File Offset: 0x005A7080
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "every {0} hours", new object[] { this.m_lHourlyInterval });
		}

		// Token: 0x0600E6A6 RID: 59046 RVA: 0x005A8EB4 File Offset: 0x005A70B4
		public override DateTime NextOccurrence(DateTime dt)
		{
			DateTime dateTime = new DateTime(2004, 1, 1, this.m_lHourlyInterval, 0, 0);
			dt = this.NextOccurrence(dt, dateTime);
			dateTime = new DateTime(2004, 1, 1, this.m_lHourlyInterval, 59, 0);
			DateTime dateTime2 = base.RoundToMinute(dt, dateTime);
			return base.RandomizeOccurrence(dt, dateTime2);
		}

		// Token: 0x17004669 RID: 18025
		// (get) Token: 0x0600E6A7 RID: 59047 RVA: 0x005A8F09 File Offset: 0x005A7109
		public override string Description
		{
			get
			{
				return "Multi-Hourly";
			}
		}

		// Token: 0x0600E6A8 RID: 59048 RVA: 0x005A8F10 File Offset: 0x005A7110
		private DateTime NextOccurrence(DateTime dt, DateTime dtRound)
		{
			dt = base.RoundToMinute(dt, dtRound);
			int num = dt.Hour / dtRound.Hour * dtRound.Hour;
			if (num < dt.Hour)
			{
				num += dtRound.Hour;
				if (num > 24)
				{
					num = 24;
				}
			}
			return dt.AddHours((double)(num - dt.Hour));
		}

		// Token: 0x04009111 RID: 37137
		private const int BeginMinute = 0;

		// Token: 0x04009112 RID: 37138
		private const int EndMinute = 59;

		// Token: 0x04009113 RID: 37139
		private int m_lHourlyInterval;
	}
}
