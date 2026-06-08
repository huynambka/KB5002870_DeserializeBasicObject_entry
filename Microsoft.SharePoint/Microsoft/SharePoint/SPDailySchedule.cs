using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200161C RID: 5660
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDailySchedule : SPSchedule
	{
		// Token: 0x1700466A RID: 18026
		// (get) Token: 0x0600E6AA RID: 59050 RVA: 0x005A8F74 File Offset: 0x005A7174
		// (set) Token: 0x0600E6AB RID: 59051 RVA: 0x005A8F7C File Offset: 0x005A717C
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

		// Token: 0x1700466B RID: 18027
		// (get) Token: 0x0600E6AC RID: 59052 RVA: 0x005A8F99 File Offset: 0x005A7199
		// (set) Token: 0x0600E6AD RID: 59053 RVA: 0x005A8FA1 File Offset: 0x005A71A1
		public int EndHour
		{
			get
			{
				return this.m_lEndHour;
			}
			set
			{
				if (value < 0 || value > 23)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lEndHour = value;
			}
		}

		// Token: 0x1700466C RID: 18028
		// (get) Token: 0x0600E6AE RID: 59054 RVA: 0x005A8FBE File Offset: 0x005A71BE
		// (set) Token: 0x0600E6AF RID: 59055 RVA: 0x005A8FC6 File Offset: 0x005A71C6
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

		// Token: 0x1700466D RID: 18029
		// (get) Token: 0x0600E6B0 RID: 59056 RVA: 0x005A8FE3 File Offset: 0x005A71E3
		// (set) Token: 0x0600E6B1 RID: 59057 RVA: 0x005A8FEB File Offset: 0x005A71EB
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

		// Token: 0x1700466E RID: 18030
		// (get) Token: 0x0600E6B2 RID: 59058 RVA: 0x005A9008 File Offset: 0x005A7208
		// (set) Token: 0x0600E6B3 RID: 59059 RVA: 0x005A9010 File Offset: 0x005A7210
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

		// Token: 0x1700466F RID: 18031
		// (get) Token: 0x0600E6B4 RID: 59060 RVA: 0x005A902D File Offset: 0x005A722D
		// (set) Token: 0x0600E6B5 RID: 59061 RVA: 0x005A9035 File Offset: 0x005A7235
		public int EndSecond
		{
			get
			{
				return this.m_lEndSec;
			}
			set
			{
				if (value < 0 || value > 59)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lEndSec = value;
			}
		}

		// Token: 0x0600E6B6 RID: 59062 RVA: 0x005A9054 File Offset: 0x005A7254
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string text = "daily ";
			if (this.IsFixed)
			{
				text += string.Format(CultureInfo.InvariantCulture, "at {0}", new object[] { this.FormatTime(true) });
			}
			else
			{
				text += string.Format(CultureInfo.InvariantCulture, "between {0} and {1}", new object[]
				{
					this.FormatTime(true),
					this.FormatTime(false)
				});
			}
			return text;
		}

		// Token: 0x0600E6B7 RID: 59063 RVA: 0x005A90CC File Offset: 0x005A72CC
		public override DateTime NextOccurrence(DateTime dt)
		{
			DateTime dateTime = new DateTime(2004, 1, 1, this.m_lBeginHour, this.m_lBeginMin, this.m_lBeginSec);
			dt = base.RoundToHour(dt, dateTime);
			if (this.IsFixed)
			{
				return dt;
			}
			dateTime = new DateTime(2004, 1, 1, this.m_lEndHour, this.m_lEndMin, this.m_lEndSec);
			DateTime dateTime2 = base.RoundToHour(dt, dateTime);
			return base.RandomizeOccurrence(dt, dateTime2);
		}

		// Token: 0x17004670 RID: 18032
		// (get) Token: 0x0600E6B8 RID: 59064 RVA: 0x005A913E File Offset: 0x005A733E
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescDaily", new object[0]);
			}
		}

		// Token: 0x17004671 RID: 18033
		// (get) Token: 0x0600E6B9 RID: 59065 RVA: 0x005A9150 File Offset: 0x005A7350
		internal bool IsFixed
		{
			get
			{
				return base.WasFixed && this.m_lBeginHour == this.m_lEndHour && this.m_lBeginMin == this.m_lEndMin && this.m_lBeginSec == this.m_lEndSec;
			}
		}

		// Token: 0x0600E6BA RID: 59066 RVA: 0x005A9186 File Offset: 0x005A7386
		internal string FormatTime(bool bBegin)
		{
			if (bBegin)
			{
				return SPDailySchedule.FormatTime(this.m_lBeginHour, this.m_lBeginMin, this.m_lBeginSec);
			}
			return SPDailySchedule.FormatTime(this.m_lEndHour, this.m_lEndMin, this.m_lEndSec);
		}

		// Token: 0x0600E6BB RID: 59067 RVA: 0x005A91BC File Offset: 0x005A73BC
		internal static string FormatTime(int hour, int min, int sec)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0:D2}:{1:D2}:{2:D2}", new object[] { hour, min, sec });
		}

		// Token: 0x04009114 RID: 37140
		private int m_lBeginHour;

		// Token: 0x04009115 RID: 37141
		private int m_lEndHour;

		// Token: 0x04009116 RID: 37142
		private int m_lBeginMin;

		// Token: 0x04009117 RID: 37143
		private int m_lEndMin;

		// Token: 0x04009118 RID: 37144
		private int m_lBeginSec;

		// Token: 0x04009119 RID: 37145
		private int m_lEndSec;
	}
}
