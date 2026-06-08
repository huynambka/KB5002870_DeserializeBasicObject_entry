using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x02003500 RID: 13568
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventListViewItemIterator : SPMobileListItemIterator
	{
		// Token: 0x1700A2BD RID: 41661
		// (get) Token: 0x0601F9D6 RID: 129494 RVA: 0x00AF820A File Offset: 0x00AF640A
		public override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardMobileEventDailyViewItemIterator";
			}
		}

		// Token: 0x0601F9D7 RID: 129495 RVA: 0x00AF8214 File Offset: 0x00AF6414
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (SPUtility.IsAnonymousAccess)
			{
				return;
			}
			this.Controls.Clear();
			DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
			string shortDateStringFromGregorianDate = SPUtility.GetShortDateStringFromGregorianDate(currentDate);
			List<ISPCalendarItem> calendarItem = SPMobileUtility.GetCalendarItem(this.View, shortDateStringFromGregorianDate, GroupBoardMobileUtility.GetCurrentUserId().ToString(CultureInfo.InvariantCulture));
			bool flag = false;
			foreach (ISPCalendarItem ispcalendarItem in calendarItem)
			{
				if (flag)
				{
					base.InstantiateItemSeparator();
				}
				else
				{
					flag = true;
				}
				ExpandedCalendarItem expandedCalendarItem = SPMobileUtility.CreateExpandedCalendarItem(ispcalendarItem);
				this.TemplateName = this.DefaultTemplateName;
				SPMobileComponent spmobileComponent = new SPMobileComponent();
				spmobileComponent.Item = expandedCalendarItem;
				this.Template.InstantiateIn(spmobileComponent);
				this.Controls.Add(spmobileComponent);
			}
		}
	}
}
