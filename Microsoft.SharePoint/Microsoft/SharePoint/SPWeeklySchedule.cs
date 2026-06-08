using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200161D RID: 5661
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWeeklySchedule : SPDailySchedule
	{
		// Token: 0x0600E6BC RID: 59068 RVA: 0x005A91FB File Offset: 0x005A73FB
		public SPWeeklySchedule()
		{
			this.m_lBeginWeekday = DayOfWeek.Sunday;
			this.m_lEndWeekday = DayOfWeek.Sunday;
		}

		// Token: 0x17004672 RID: 18034
		// (get) Token: 0x0600E6BD RID: 59069 RVA: 0x005A9211 File Offset: 0x005A7411
		// (set) Token: 0x0600E6BE RID: 59070 RVA: 0x005A9219 File Offset: 0x005A7419
		public DayOfWeek BeginDayOfWeek
		{
			get
			{
				return this.m_lBeginWeekday;
			}
			set
			{
				this.m_lBeginWeekday = value;
			}
		}

		// Token: 0x17004673 RID: 18035
		// (get) Token: 0x0600E6BF RID: 59071 RVA: 0x005A9222 File Offset: 0x005A7422
		// (set) Token: 0x0600E6C0 RID: 59072 RVA: 0x005A922A File Offset: 0x005A742A
		public DayOfWeek EndDayOfWeek
		{
			get
			{
				return this.m_lEndWeekday;
			}
			set
			{
				this.m_lEndWeekday = value;
			}
		}

		// Token: 0x0600E6C1 RID: 59073 RVA: 0x005A9234 File Offset: 0x005A7434
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string text = "weekly ";
			if (this.IsFixed)
			{
				text += string.Format(CultureInfo.InvariantCulture, "at {0} {1}", new object[]
				{
					SPWeeklySchedule.FormatWeekday(this.m_lBeginWeekday),
					base.FormatTime(true)
				});
			}
			else
			{
				text += string.Format(CultureInfo.InvariantCulture, "between {0} {1} and {2} {3}", new object[]
				{
					SPWeeklySchedule.FormatWeekday(this.m_lBeginWeekday),
					base.FormatTime(true),
					SPWeeklySchedule.FormatWeekday(this.m_lEndWeekday),
					base.FormatTime(false)
				});
			}
			return text;
		}

		// Token: 0x0600E6C2 RID: 59074 RVA: 0x005A92D8 File Offset: 0x005A74D8
		public override DateTime NextOccurrence(DateTime dt)
		{
			DateTime dateTime = new DateTime(2004, 1, 1, base.BeginHour, base.BeginMinute, base.BeginSecond);
			dt = this.NextOccurrence(dt, this.m_lBeginWeekday, dateTime);
			if (this.IsFixed)
			{
				return dt;
			}
			dateTime = new DateTime(2004, 1, 1, base.EndHour, base.EndMinute, base.EndSecond);
			DateTime dateTime2 = this.NextOccurrence(dt, this.m_lEndWeekday, dateTime);
			return base.RandomizeOccurrence(dt, dateTime2);
		}

		// Token: 0x17004674 RID: 18036
		// (get) Token: 0x0600E6C3 RID: 59075 RVA: 0x005A9356 File Offset: 0x005A7556
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescWeekly", new object[0]);
			}
		}

		// Token: 0x17004675 RID: 18037
		// (get) Token: 0x0600E6C4 RID: 59076 RVA: 0x005A9368 File Offset: 0x005A7568
		internal new bool IsFixed
		{
			get
			{
				return base.WasFixed && this.m_lBeginWeekday == this.m_lEndWeekday && base.IsFixed;
			}
		}

		// Token: 0x0600E6C5 RID: 59077 RVA: 0x005A9388 File Offset: 0x005A7588
		internal static string FormatWeekday(DayOfWeek lWeekday)
		{
			for (int i = 0; i < SPSchedule.s_arrTokenMap.Length; i++)
			{
				if (SPSchedule.s_arrTokenMap[i].token == SPSchedule.RecurToken.Sun)
				{
					return SPSchedule.s_arrTokenMap[(int)(i + lWeekday)].strToken;
				}
			}
			return null;
		}

		// Token: 0x0600E6C6 RID: 59078 RVA: 0x005A93D0 File Offset: 0x005A75D0
		private DateTime NextOccurrence(DateTime dt, DayOfWeek wday, DateTime dtRound)
		{
			dt = base.RoundToHour(dt, dtRound);
			int num = wday - dt.DayOfWeek;
			if (num < 0)
			{
				num += 7;
			}
			return dt.AddDays((double)num);
		}

		// Token: 0x0400911A RID: 37146
		private DayOfWeek m_lBeginWeekday;

		// Token: 0x0400911B RID: 37147
		private DayOfWeek m_lEndWeekday;
	}
}
