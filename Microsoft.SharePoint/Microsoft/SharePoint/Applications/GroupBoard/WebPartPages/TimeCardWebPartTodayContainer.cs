using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x0200359B RID: 13723
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class TimeCardWebPartTodayContainer : TimeCardInputContainer
	{
		// Token: 0x0601FE93 RID: 130707 RVA: 0x00B0EC3E File Offset: 0x00B0CE3E
		internal TimeCardWebPartTodayContainer(DateTime date, ITimeCard timeCard)
			: base(date, timeCard, null)
		{
		}

		// Token: 0x0601FE94 RID: 130708 RVA: 0x00B0EC49 File Offset: 0x00B0CE49
		internal TimeCardWebPartTodayContainer(DateTime date, ITimeCard timeCard, SPItem item)
			: base(date, timeCard, item)
		{
		}

		// Token: 0x1700A3E2 RID: 41954
		// (get) Token: 0x0601FE95 RID: 130709 RVA: 0x00B0EC54 File Offset: 0x00B0CE54
		public override string UpdateJSFuncExpression
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (base.IsHoliday)
				{
					return "wpUpdateUserInputHoliday(this)";
				}
				return "wpUpdateUserInput(this)";
			}
		}
	}
}
