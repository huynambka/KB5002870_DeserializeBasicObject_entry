using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001619 RID: 5657
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMinuteSchedule : SPSchedule
	{
		// Token: 0x0600E68D RID: 59021 RVA: 0x005A8ABA File Offset: 0x005A6CBA
		public SPMinuteSchedule()
		{
			this.m_lMinuteInterval = 5;
			this.m_lBeginSec = 0;
			this.m_lEndSec = 0;
		}

		// Token: 0x1700465F RID: 18015
		// (get) Token: 0x0600E68E RID: 59022 RVA: 0x005A8AD7 File Offset: 0x005A6CD7
		// (set) Token: 0x0600E68F RID: 59023 RVA: 0x005A8ADF File Offset: 0x005A6CDF
		public int Interval
		{
			get
			{
				return this.m_lMinuteInterval;
			}
			set
			{
				if (value < 1 || value > 59)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lMinuteInterval = value;
			}
		}

		// Token: 0x17004660 RID: 18016
		// (get) Token: 0x0600E690 RID: 59024 RVA: 0x005A8AFC File Offset: 0x005A6CFC
		// (set) Token: 0x0600E691 RID: 59025 RVA: 0x005A8B04 File Offset: 0x005A6D04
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

		// Token: 0x17004661 RID: 18017
		// (get) Token: 0x0600E692 RID: 59026 RVA: 0x005A8B21 File Offset: 0x005A6D21
		// (set) Token: 0x0600E693 RID: 59027 RVA: 0x005A8B29 File Offset: 0x005A6D29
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

		// Token: 0x0600E694 RID: 59028 RVA: 0x005A8B48 File Offset: 0x005A6D48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string text = string.Format(CultureInfo.InvariantCulture, "every {0} minutes", new object[] { this.m_lMinuteInterval });
			if (this.IsFixed)
			{
				text += string.Format(CultureInfo.InvariantCulture, " at {0}", new object[] { this.m_lBeginSec });
			}
			else
			{
				text += string.Format(CultureInfo.InvariantCulture, " between {0} and {1}", new object[] { this.m_lBeginSec, this.m_lEndSec });
			}
			return text;
		}

		// Token: 0x0600E695 RID: 59029 RVA: 0x005A8BEC File Offset: 0x005A6DEC
		public override DateTime NextOccurrence(DateTime dt)
		{
			DateTime dateTime = new DateTime(2004, 1, 1, 0, this.m_lMinuteInterval, this.m_lBeginSec);
			dt = this.NextOccurrence(dt, dateTime);
			if (this.IsFixed)
			{
				return dt;
			}
			dateTime = new DateTime(2004, 1, 1, 0, this.m_lMinuteInterval, this.m_lEndSec);
			DateTime dateTime2 = base.RoundToSecond(dt, dateTime);
			return base.RandomizeOccurrence(dt, dateTime2);
		}

		// Token: 0x17004662 RID: 18018
		// (get) Token: 0x0600E696 RID: 59030 RVA: 0x005A8C54 File Offset: 0x005A6E54
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescMinutes", new object[0]);
			}
		}

		// Token: 0x17004663 RID: 18019
		// (get) Token: 0x0600E697 RID: 59031 RVA: 0x005A8C66 File Offset: 0x005A6E66
		internal bool IsFixed
		{
			get
			{
				return base.WasFixed && this.m_lBeginSec == this.m_lEndSec;
			}
		}

		// Token: 0x0600E698 RID: 59032 RVA: 0x005A8C80 File Offset: 0x005A6E80
		private DateTime NextOccurrence(DateTime dt, DateTime dtRound)
		{
			dt = base.RoundToSecond(dt, dtRound);
			int num = dt.Minute / dtRound.Minute * dtRound.Minute;
			if (num < dt.Minute)
			{
				num += dtRound.Minute;
				if (num > 60)
				{
					num = 60;
				}
			}
			return dt.AddMinutes((double)(num - dt.Minute));
		}

		// Token: 0x0400910C RID: 37132
		private int m_lMinuteInterval;

		// Token: 0x0400910D RID: 37133
		private int m_lBeginSec;

		// Token: 0x0400910E RID: 37134
		private int m_lEndSec;
	}
}
