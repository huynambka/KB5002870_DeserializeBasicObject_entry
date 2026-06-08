using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001620 RID: 5664
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPYearlySchedule : SPMonthlySchedule
	{
		// Token: 0x0600E6E1 RID: 59105 RVA: 0x005A97EC File Offset: 0x005A79EC
		public SPYearlySchedule()
		{
			this.m_lBeginMonth = 1;
			this.m_lEndMonth = 1;
		}

		// Token: 0x17004680 RID: 18048
		// (get) Token: 0x0600E6E2 RID: 59106 RVA: 0x005A9802 File Offset: 0x005A7A02
		// (set) Token: 0x0600E6E3 RID: 59107 RVA: 0x005A980A File Offset: 0x005A7A0A
		public int BeginMonth
		{
			get
			{
				return this.m_lBeginMonth;
			}
			set
			{
				if (value < 1 || value > 12)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lBeginMonth = value;
			}
		}

		// Token: 0x17004681 RID: 18049
		// (get) Token: 0x0600E6E4 RID: 59108 RVA: 0x005A9827 File Offset: 0x005A7A27
		// (set) Token: 0x0600E6E5 RID: 59109 RVA: 0x005A982F File Offset: 0x005A7A2F
		public int EndMonth
		{
			get
			{
				return this.m_lEndMonth;
			}
			set
			{
				if (value < 1 || value > 12)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lEndMonth = value;
			}
		}

		// Token: 0x0600E6E6 RID: 59110 RVA: 0x005A984C File Offset: 0x005A7A4C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string text = "yearly ";
			if (this.IsFixed)
			{
				text += string.Format(CultureInfo.InvariantCulture, "at {0} {1}", new object[]
				{
					this.FormatMonth(this.m_lBeginMonth),
					base.FormatDay(true)
				});
			}
			else
			{
				text += string.Format(CultureInfo.InvariantCulture, "between {0} {1} and {2} {3}", new object[]
				{
					this.FormatMonth(this.m_lBeginMonth),
					base.FormatDay(true),
					this.FormatMonth(this.m_lEndMonth),
					base.FormatDay(false)
				});
			}
			return text;
		}

		// Token: 0x0600E6E7 RID: 59111 RVA: 0x005A98F4 File Offset: 0x005A7AF4
		public override DateTime NextOccurrence(DateTime dt)
		{
			DateTime dateTime = new DateTime(2004, this.m_lBeginMonth, base.BeginDay, base.BeginHour, base.BeginMinute, base.BeginSecond);
			dt = base.RoundToMonth(dt, dateTime);
			if (this.IsFixed)
			{
				return dt;
			}
			dateTime = new DateTime(2004, this.m_lEndMonth, base.EndDay, base.EndHour, base.EndMinute, base.EndSecond);
			DateTime dateTime2 = base.RoundToMonth(dt, dateTime);
			return base.RandomizeOccurrence(dt, dateTime2);
		}

		// Token: 0x17004682 RID: 18050
		// (get) Token: 0x0600E6E8 RID: 59112 RVA: 0x005A997A File Offset: 0x005A7B7A
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescYearly", new object[0]);
			}
		}

		// Token: 0x17004683 RID: 18051
		// (get) Token: 0x0600E6E9 RID: 59113 RVA: 0x005A998C File Offset: 0x005A7B8C
		internal new bool IsFixed
		{
			get
			{
				return base.WasFixed && this.m_lBeginMonth == this.m_lEndMonth && base.IsFixed;
			}
		}

		// Token: 0x0600E6EA RID: 59114 RVA: 0x005A99AC File Offset: 0x005A7BAC
		internal string FormatMonth(int lMonth)
		{
			for (int i = 0; i < SPSchedule.s_arrTokenMap.Length; i++)
			{
				if (SPSchedule.s_arrTokenMap[i].token == SPSchedule.RecurToken.Jan)
				{
					return SPSchedule.s_arrTokenMap[i + lMonth - 1].strToken;
				}
			}
			return null;
		}

		// Token: 0x04009123 RID: 37155
		private int m_lBeginMonth;

		// Token: 0x04009124 RID: 37156
		private int m_lEndMonth;
	}
}
