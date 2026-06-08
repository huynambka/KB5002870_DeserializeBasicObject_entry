using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200161E RID: 5662
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMonthlySchedule : SPDailySchedule
	{
		// Token: 0x0600E6C7 RID: 59079 RVA: 0x005A9402 File Offset: 0x005A7602
		public SPMonthlySchedule()
		{
			this.m_lBeginDay = 1;
			this.m_lEndDay = 1;
		}

		// Token: 0x17004676 RID: 18038
		// (get) Token: 0x0600E6C8 RID: 59080 RVA: 0x005A9418 File Offset: 0x005A7618
		// (set) Token: 0x0600E6C9 RID: 59081 RVA: 0x005A9420 File Offset: 0x005A7620
		public int BeginDay
		{
			get
			{
				return this.m_lBeginDay;
			}
			set
			{
				if (value < 1 || value > 31)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lBeginDay = value;
			}
		}

		// Token: 0x17004677 RID: 18039
		// (get) Token: 0x0600E6CA RID: 59082 RVA: 0x005A943D File Offset: 0x005A763D
		// (set) Token: 0x0600E6CB RID: 59083 RVA: 0x005A9445 File Offset: 0x005A7645
		public int EndDay
		{
			get
			{
				return this.m_lEndDay;
			}
			set
			{
				if (value < 1 || value > 31)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lEndDay = value;
			}
		}

		// Token: 0x0600E6CC RID: 59084 RVA: 0x005A9464 File Offset: 0x005A7664
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string text = "monthly ";
			if (this.IsFixed)
			{
				text += string.Format(CultureInfo.InvariantCulture, "at {0}", new object[] { this.FormatDay(true) });
			}
			else
			{
				text += string.Format(CultureInfo.InvariantCulture, "between {0} and {1}", new object[]
				{
					this.FormatDay(true),
					this.FormatDay(false)
				});
			}
			return text;
		}

		// Token: 0x0600E6CD RID: 59085 RVA: 0x005A94DC File Offset: 0x005A76DC
		public override DateTime NextOccurrence(DateTime dt)
		{
			DateTime dateTime = new DateTime(2004, 1, this.m_lBeginDay, base.BeginHour, base.BeginMinute, base.BeginSecond);
			dt = base.RoundToDay(dt, dateTime);
			if (this.IsFixed)
			{
				return dt;
			}
			dateTime = new DateTime(2004, 1, this.m_lEndDay, base.EndHour, base.EndMinute, base.EndSecond);
			DateTime dateTime2 = base.RoundToDay(dt, dateTime);
			return base.RandomizeOccurrence(dt, dateTime2);
		}

		// Token: 0x17004678 RID: 18040
		// (get) Token: 0x0600E6CE RID: 59086 RVA: 0x005A9558 File Offset: 0x005A7758
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescMonthly", new object[0]);
			}
		}

		// Token: 0x17004679 RID: 18041
		// (get) Token: 0x0600E6CF RID: 59087 RVA: 0x005A956A File Offset: 0x005A776A
		internal new bool IsFixed
		{
			get
			{
				return base.WasFixed && this.m_lBeginDay == this.m_lEndDay && base.IsFixed;
			}
		}

		// Token: 0x0600E6D0 RID: 59088 RVA: 0x005A958C File Offset: 0x005A778C
		internal string FormatDay(bool bBegin)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
			{
				bBegin ? this.m_lBeginDay : this.m_lEndDay,
				base.FormatTime(bBegin)
			});
		}

		// Token: 0x0400911C RID: 37148
		private int m_lBeginDay;

		// Token: 0x0400911D RID: 37149
		private int m_lEndDay;
	}
}
