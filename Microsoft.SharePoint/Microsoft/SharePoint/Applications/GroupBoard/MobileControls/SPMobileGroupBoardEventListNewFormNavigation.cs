using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034FD RID: 13565
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventListNewFormNavigation : SPMobileNewFormNavigation
	{
		// Token: 0x1700A2B7 RID: 41655
		// (get) Token: 0x0601F9CB RID: 129483 RVA: 0x00AF7FC2 File Offset: 0x00AF61C2
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "newsr.aspx";
			}
		}

		// Token: 0x1700A2B8 RID: 41656
		// (get) Token: 0x0601F9CC RID: 129484 RVA: 0x00AF7FCC File Offset: 0x00AF61CC
		public override string Text
		{
			get
			{
				if (this.List.EnablePeopleSelector)
				{
					return SPResource.GetString("MobileNewPersonalScheduleText", new object[0]);
				}
				if (this.List.BaseTemplate != SPListTemplateType.Events && this.View.Type.ToUpper(CultureInfo.InvariantCulture) == "CALENDAR")
				{
					return SPResource.GetString("MobileNewItemText", new object[0]);
				}
				return SPResource.GetString("MobileNewScheduleText", new object[0]);
			}
		}

		// Token: 0x0601F9CD RID: 129485 RVA: 0x00AF8048 File Offset: 0x00AF6248
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			if (!string.IsNullOrEmpty(text))
			{
				if (this.View != null)
				{
					text = SPMobileUtility.AppendViewQueryString(text, this.View.ID);
				}
				DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
				text = GroupBoardUtility.AppendListItemId(text, this.ListItem);
				text = GroupBoardMobileUtility.AppendDate(text, currentDate);
				int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				return GroupBoardMobileUtility.AppendUserId(text, Convert.ToString(currentUserId, invariantCulture));
			}
			return base.GenerateUrl();
		}

		// Token: 0x1700A2B9 RID: 41657
		// (get) Token: 0x0601F9CE RID: 129486 RVA: 0x00AF80C4 File Offset: 0x00AF62C4
		protected override bool DisplayNavigation
		{
			get
			{
				return !SPUtility.IsAnonymousAccess && GroupBoardMobileUtility.GetCurrentUserId() == GroupBoardUtility.LogonUser.ID;
			}
		}
	}
}
