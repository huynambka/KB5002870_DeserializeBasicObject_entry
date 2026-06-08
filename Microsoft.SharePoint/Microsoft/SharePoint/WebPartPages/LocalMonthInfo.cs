using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D64 RID: 11620
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class LocalMonthInfo
	{
		// Token: 0x170092AE RID: 37550
		// (get) Token: 0x0601C2A6 RID: 115366 RVA: 0x00999BB4 File Offset: 0x00997DB4
		// (set) Token: 0x0601C2A7 RID: 115367 RVA: 0x00999BBC File Offset: 0x00997DBC
		internal string StartDateUtc
		{
			get
			{
				return this.m_startDateUtc;
			}
			set
			{
				this.m_startDateUtc = value;
			}
		}

		// Token: 0x170092AF RID: 37551
		// (get) Token: 0x0601C2A8 RID: 115368 RVA: 0x00999BC5 File Offset: 0x00997DC5
		// (set) Token: 0x0601C2A9 RID: 115369 RVA: 0x00999BCD File Offset: 0x00997DCD
		internal string EndDateUtc
		{
			get
			{
				return this.m_endDateUtc;
			}
			set
			{
				this.m_endDateUtc = value;
			}
		}

		// Token: 0x170092B0 RID: 37552
		// (get) Token: 0x0601C2AA RID: 115370 RVA: 0x00999BD6 File Offset: 0x00997DD6
		// (set) Token: 0x0601C2AB RID: 115371 RVA: 0x00999BDE File Offset: 0x00997DDE
		internal string LocalMonthName
		{
			get
			{
				return this.m_localMonthName;
			}
			set
			{
				this.m_localMonthName = value;
			}
		}

		// Token: 0x170092B1 RID: 37553
		// (get) Token: 0x0601C2AC RID: 115372 RVA: 0x00999BE7 File Offset: 0x00997DE7
		// (set) Token: 0x0601C2AD RID: 115373 RVA: 0x00999BEF File Offset: 0x00997DEF
		internal int LocalMonthNumber
		{
			get
			{
				return this.m_localMonthNumber;
			}
			set
			{
				this.m_localMonthNumber = value;
			}
		}

		// Token: 0x170092B2 RID: 37554
		// (get) Token: 0x0601C2AE RID: 115374 RVA: 0x00999BF8 File Offset: 0x00997DF8
		// (set) Token: 0x0601C2AF RID: 115375 RVA: 0x00999C00 File Offset: 0x00997E00
		internal string LocalYearName
		{
			get
			{
				return this.m_localYearName;
			}
			set
			{
				this.m_localYearName = value;
			}
		}

		// Token: 0x170092B3 RID: 37555
		// (get) Token: 0x0601C2B0 RID: 115376 RVA: 0x00999C09 File Offset: 0x00997E09
		// (set) Token: 0x0601C2B1 RID: 115377 RVA: 0x00999C11 File Offset: 0x00997E11
		internal int LocalYearNumber
		{
			get
			{
				return this.m_localYearNumber;
			}
			set
			{
				this.m_localYearNumber = value;
			}
		}

		// Token: 0x170092B4 RID: 37556
		// (get) Token: 0x0601C2B2 RID: 115378 RVA: 0x00999C1A File Offset: 0x00997E1A
		// (set) Token: 0x0601C2B3 RID: 115379 RVA: 0x00999C22 File Offset: 0x00997E22
		internal string LocalMonthYearString
		{
			get
			{
				return this.m_localMonthYearString;
			}
			set
			{
				this.m_localMonthYearString = value;
			}
		}

		// Token: 0x040177BD RID: 96189
		private string m_startDateUtc;

		// Token: 0x040177BE RID: 96190
		private string m_endDateUtc;

		// Token: 0x040177BF RID: 96191
		private string m_localMonthName;

		// Token: 0x040177C0 RID: 96192
		private int m_localMonthNumber;

		// Token: 0x040177C1 RID: 96193
		private string m_localYearName;

		// Token: 0x040177C2 RID: 96194
		private int m_localYearNumber;

		// Token: 0x040177C3 RID: 96195
		private string m_localMonthYearString;
	}
}
