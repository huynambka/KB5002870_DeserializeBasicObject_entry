using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021AF RID: 8623
	public struct SimpleDate
	{
		// Token: 0x06015314 RID: 86804 RVA: 0x00827553 File Offset: 0x00825753
		public SimpleDate(int year, int month, int day, int era)
		{
			this.m_Year = year;
			this.m_Month = month;
			this.m_Day = day;
			this.m_Era = era;
			this.m_hashValue = year + month + day + era;
		}

		// Token: 0x06015315 RID: 86805 RVA: 0x00827580 File Offset: 0x00825780
		public SimpleDate(int year, int month, int day)
		{
			this.m_Year = year;
			this.m_Month = month;
			this.m_Day = day;
			this.m_Era = 1;
			this.m_hashValue = year + month + day;
		}

		// Token: 0x170064E5 RID: 25829
		// (get) Token: 0x06015316 RID: 86806 RVA: 0x008275A9 File Offset: 0x008257A9
		// (set) Token: 0x06015317 RID: 86807 RVA: 0x008275B1 File Offset: 0x008257B1
		public int Year
		{
			get
			{
				return this.m_Year;
			}
			set
			{
				this.m_Year = value;
			}
		}

		// Token: 0x170064E6 RID: 25830
		// (get) Token: 0x06015318 RID: 86808 RVA: 0x008275BA File Offset: 0x008257BA
		// (set) Token: 0x06015319 RID: 86809 RVA: 0x008275C2 File Offset: 0x008257C2
		public int Month
		{
			get
			{
				return this.m_Month;
			}
			set
			{
				this.m_Month = value;
			}
		}

		// Token: 0x170064E7 RID: 25831
		// (get) Token: 0x0601531A RID: 86810 RVA: 0x008275CB File Offset: 0x008257CB
		// (set) Token: 0x0601531B RID: 86811 RVA: 0x008275D3 File Offset: 0x008257D3
		public int Day
		{
			get
			{
				return this.m_Day;
			}
			set
			{
				this.m_Day = value;
			}
		}

		// Token: 0x170064E8 RID: 25832
		// (get) Token: 0x0601531C RID: 86812 RVA: 0x008275DC File Offset: 0x008257DC
		// (set) Token: 0x0601531D RID: 86813 RVA: 0x008275E4 File Offset: 0x008257E4
		public int Era
		{
			get
			{
				return this.m_Era;
			}
			set
			{
				this.m_Era = value;
			}
		}

		// Token: 0x0601531E RID: 86814 RVA: 0x008275F0 File Offset: 0x008257F0
		public static bool operator >(SimpleDate di0, SimpleDate di)
		{
			return di0.Era > di.Era || (di0.Era == di.Era && (di0.Year > di.Year || (di0.Year == di.Year && (di0.Month > di.Month || (di0.Month == di.Month && di0.Day > di.Day)))));
		}

		// Token: 0x0601531F RID: 86815 RVA: 0x0082767C File Offset: 0x0082587C
		public static bool operator <(SimpleDate di0, SimpleDate di)
		{
			return di0.Era < di.Era || (di0.Era == di.Era && (di0.Year < di.Year || (di0.Year == di.Year && (di0.Month < di.Month || (di0.Month == di.Month && di0.Day < di.Day)))));
		}

		// Token: 0x06015320 RID: 86816 RVA: 0x00827705 File Offset: 0x00825905
		public static bool operator >=(SimpleDate di0, SimpleDate di)
		{
			return !(di0 < di);
		}

		// Token: 0x06015321 RID: 86817 RVA: 0x00827711 File Offset: 0x00825911
		public static bool operator <=(SimpleDate di0, SimpleDate di)
		{
			return !(di0 > di);
		}

		// Token: 0x06015322 RID: 86818 RVA: 0x0082771D File Offset: 0x0082591D
		public static bool operator ==(SimpleDate di0, SimpleDate di)
		{
			return di0.Year == di.Year && di0.Month == di.Month && di0.Day == di.Day;
		}

		// Token: 0x06015323 RID: 86819 RVA: 0x00827751 File Offset: 0x00825951
		public static bool operator !=(SimpleDate di0, SimpleDate di)
		{
			return !(di0 == di);
		}

		// Token: 0x06015324 RID: 86820 RVA: 0x0082775D File Offset: 0x0082595D
		public override bool Equals(object o)
		{
			return this == (SimpleDate)o;
		}

		// Token: 0x06015325 RID: 86821 RVA: 0x00827770 File Offset: 0x00825970
		public override int GetHashCode()
		{
			return this.m_hashValue;
		}

		// Token: 0x0400DC2D RID: 56365
		private int m_Year;

		// Token: 0x0400DC2E RID: 56366
		private int m_Month;

		// Token: 0x0400DC2F RID: 56367
		private int m_Day;

		// Token: 0x0400DC30 RID: 56368
		private int m_Era;

		// Token: 0x0400DC31 RID: 56369
		private int m_hashValue;
	}
}
