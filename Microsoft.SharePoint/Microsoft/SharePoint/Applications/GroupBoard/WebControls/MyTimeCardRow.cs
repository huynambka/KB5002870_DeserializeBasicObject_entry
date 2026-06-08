using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200358E RID: 13710
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MyTimeCardRow : TimeCardInputContainer
	{
		// Token: 0x0601FE05 RID: 130565 RVA: 0x00B0C08D File Offset: 0x00B0A28D
		internal MyTimeCardRow(int dayOfMonth, string shortDayName, DateTime date, ITimeCard timeCard)
			: this(dayOfMonth, shortDayName, date, timeCard, null)
		{
		}

		// Token: 0x0601FE06 RID: 130566 RVA: 0x00B0C09B File Offset: 0x00B0A29B
		internal MyTimeCardRow(int dayOfMonth, string shortDayName, DateTime date, ITimeCard timeCard, SPItem item)
			: base(date, timeCard, item)
		{
			this.m_shortDayName = shortDayName;
			this.m_dayOfMonth = dayOfMonth;
		}

		// Token: 0x1700A3AF RID: 41903
		// (get) Token: 0x0601FE07 RID: 130567 RVA: 0x00B0C0B6 File Offset: 0x00B0A2B6
		public string DayName
		{
			get
			{
				return this.m_shortDayName;
			}
		}

		// Token: 0x1700A3B0 RID: 41904
		// (get) Token: 0x0601FE08 RID: 130568 RVA: 0x00B0C0BE File Offset: 0x00B0A2BE
		public int DayOfMonth
		{
			get
			{
				return this.m_dayOfMonth;
			}
		}

		// Token: 0x1700A3B1 RID: 41905
		// (get) Token: 0x0601FE09 RID: 130569 RVA: 0x00B0C0C6 File Offset: 0x00B0A2C6
		public string CssDayRowClassName
		{
			get
			{
				if (base.IsHoliday)
				{
					return "ms-gb-tc-holiday-tr";
				}
				return "ms-gb-tc-day-tr";
			}
		}

		// Token: 0x1700A3B2 RID: 41906
		// (get) Token: 0x0601FE0A RID: 130570 RVA: 0x00B0C0DB File Offset: 0x00B0A2DB
		public override string UpdateJSFuncExpression
		{
			get
			{
				if (base.IsHoliday)
				{
					return "updateUserInputHoliday(this)";
				}
				return "updateUserInput(this)";
			}
		}

		// Token: 0x04019FE2 RID: 106466
		private int m_dayOfMonth;

		// Token: 0x04019FE3 RID: 106467
		private string m_shortDayName;
	}
}
