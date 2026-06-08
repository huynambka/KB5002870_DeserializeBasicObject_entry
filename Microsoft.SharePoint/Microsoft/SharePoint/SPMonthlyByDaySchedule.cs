using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200161F RID: 5663
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMonthlyByDaySchedule : SPSchedule
	{
		// Token: 0x0600E6D1 RID: 59089 RVA: 0x005A95D3 File Offset: 0x005A77D3
		public SPMonthlyByDaySchedule()
		{
			this.m_BeginWeek = WeekOfMonth.First;
			this.m_BeginDay = DayOfWeek.Monday;
		}

		// Token: 0x1700467A RID: 18042
		// (get) Token: 0x0600E6D2 RID: 59090 RVA: 0x005A95E9 File Offset: 0x005A77E9
		// (set) Token: 0x0600E6D3 RID: 59091 RVA: 0x005A95F1 File Offset: 0x005A77F1
		public WeekOfMonth BeginWeek
		{
			get
			{
				return this.m_BeginWeek;
			}
			set
			{
				this.m_BeginWeek = value;
			}
		}

		// Token: 0x1700467B RID: 18043
		// (get) Token: 0x0600E6D4 RID: 59092 RVA: 0x005A95FA File Offset: 0x005A77FA
		// (set) Token: 0x0600E6D5 RID: 59093 RVA: 0x005A9602 File Offset: 0x005A7802
		public DayOfWeek BeginDay
		{
			get
			{
				return this.m_BeginDay;
			}
			set
			{
				this.m_BeginDay = value;
			}
		}

		// Token: 0x1700467C RID: 18044
		// (get) Token: 0x0600E6D6 RID: 59094 RVA: 0x005A960B File Offset: 0x005A780B
		// (set) Token: 0x0600E6D7 RID: 59095 RVA: 0x005A9613 File Offset: 0x005A7813
		public int BeginHour
		{
			get
			{
				return this.m_lBeginHour;
			}
			set
			{
				if (value < 0 || value > 23)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lBeginHour = value;
			}
		}

		// Token: 0x1700467D RID: 18045
		// (get) Token: 0x0600E6D8 RID: 59096 RVA: 0x005A9630 File Offset: 0x005A7830
		// (set) Token: 0x0600E6D9 RID: 59097 RVA: 0x005A9638 File Offset: 0x005A7838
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

		// Token: 0x1700467E RID: 18046
		// (get) Token: 0x0600E6DA RID: 59098 RVA: 0x005A9655 File Offset: 0x005A7855
		// (set) Token: 0x0600E6DB RID: 59099 RVA: 0x005A965D File Offset: 0x005A785D
		public int BeginSecond
		{
			get
			{
				return this.m_lBeginSec;
			}
			set
			{
				if (value < 0 || value > 59)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lBeginSec = value;
			}
		}

		// Token: 0x0600E6DC RID: 59100 RVA: 0x005A967C File Offset: 0x005A787C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "monthly at {0} {1} {2}", new object[]
			{
				this.FormatWeekOfMonth(this.m_BeginWeek),
				SPWeeklySchedule.FormatWeekday(this.m_BeginDay),
				SPDailySchedule.FormatTime(this.BeginHour, this.BeginMinute, this.BeginSecond)
			});
		}

		// Token: 0x0600E6DD RID: 59101 RVA: 0x005A96DC File Offset: 0x005A78DC
		public override DateTime NextOccurrence(DateTime dt)
		{
			DateTime dateTime = new DateTime(dt.Year, dt.Month, SPMonthlyByDaySchedule.FindNthWeekday(dt.Year, dt.Month, this.BeginWeek, this.BeginDay), this.BeginHour, this.BeginMinute, this.BeginSecond);
			return base.RoundToDay(dt, dateTime);
		}

		// Token: 0x1700467F RID: 18047
		// (get) Token: 0x0600E6DE RID: 59102 RVA: 0x005A9737 File Offset: 0x005A7937
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescMonthly", new object[0]);
			}
		}

		// Token: 0x0600E6DF RID: 59103 RVA: 0x005A974C File Offset: 0x005A794C
		internal string FormatWeekOfMonth(WeekOfMonth weekOfMonth)
		{
			for (int i = 0; i < SPSchedule.s_arrTokenMap.Length; i++)
			{
				if (SPSchedule.s_arrTokenMap[i].token == SPSchedule.RecurToken.First)
				{
					return SPSchedule.s_arrTokenMap[(int)(i + weekOfMonth)].strToken;
				}
			}
			return null;
		}

		// Token: 0x0600E6E0 RID: 59104 RVA: 0x005A9794 File Offset: 0x005A7994
		internal static int FindNthWeekday(int year, int month, WeekOfMonth weekOfMonth, DayOfWeek dayOfWeek)
		{
			if (weekOfMonth == WeekOfMonth.Last)
			{
				DateTime dateTime = new DateTime(year, month, DateTime.DaysInMonth(year, month));
				int num = (dayOfWeek - dateTime.DayOfWeek - 7) % 7;
				return dateTime.Day + num;
			}
			DateTime dateTime2 = new DateTime(year, month, 1);
			int num2 = (dayOfWeek - dateTime2.DayOfWeek + 7) % 7;
			return (int)(weekOfMonth * (WeekOfMonth)7 + num2 + 1);
		}

		// Token: 0x0400911E RID: 37150
		private WeekOfMonth m_BeginWeek;

		// Token: 0x0400911F RID: 37151
		private DayOfWeek m_BeginDay;

		// Token: 0x04009120 RID: 37152
		private int m_lBeginHour;

		// Token: 0x04009121 RID: 37153
		private int m_lBeginMin;

		// Token: 0x04009122 RID: 37154
		private int m_lBeginSec;
	}
}
