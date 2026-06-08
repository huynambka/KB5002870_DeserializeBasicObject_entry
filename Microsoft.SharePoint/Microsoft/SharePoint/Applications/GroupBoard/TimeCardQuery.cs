using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034DD RID: 13533
	internal sealed class TimeCardQuery
	{
		// Token: 0x0601F8DA RID: 129242 RVA: 0x00AF5AF4 File Offset: 0x00AF3CF4
		public TimeCardQuery(DateTime begin, DateTime end)
		{
			this.m_begin = begin;
			this.m_end = end;
		}

		// Token: 0x1700A242 RID: 41538
		// (get) Token: 0x0601F8DB RID: 129243 RVA: 0x00AF5B0C File Offset: 0x00AF3D0C
		public SPQuery Query
		{
			get
			{
				return new SPQuery
				{
					RowLimit = 100U,
					Query = this.QueryCondition
				};
			}
		}

		// Token: 0x1700A243 RID: 41539
		// (get) Token: 0x0601F8DC RID: 129244 RVA: 0x00AF5B34 File Offset: 0x00AF3D34
		public string QueryCondition
		{
			get
			{
				return string.Concat(new string[]
				{
					"<OrderBy><FieldRef Name=\"Date\"/></OrderBy> \r\n<Where><And><Eq><FieldRef Name=\"UserName\" /><Value Type=\"\"><UserID /></Value></Eq>\r\n<And><Leq>\r\n<FieldRef Name=\"Date\" />\r\n<Value Type=\"DateTime\">",
					SPUtility.CreateISO8601DateTimeFromSystemDateTime(this.m_end),
					"</Value></Leq><Geq>\r\n<FieldRef Name=\"Date\" />\r\n<Value Type=\"DateTime\">",
					SPUtility.CreateISO8601DateTimeFromSystemDateTime(this.m_begin),
					"</Value></Geq></And></And></Where>"
				});
			}
		}

		// Token: 0x04019DEE RID: 105966
		private DateTime m_begin;

		// Token: 0x04019DEF RID: 105967
		private DateTime m_end;
	}
}
