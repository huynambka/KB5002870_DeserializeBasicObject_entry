using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034FC RID: 13564
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventListEditFormNavigation : SPMobileEditFormNavigation
	{
		// Token: 0x1700A2B6 RID: 41654
		// (get) Token: 0x0601F9C8 RID: 129480 RVA: 0x00AF7F4B File Offset: 0x00AF614B
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "editsr.aspx";
			}
		}

		// Token: 0x0601F9C9 RID: 129481 RVA: 0x00AF7F54 File Offset: 0x00AF6154
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			if (!string.IsNullOrEmpty(text))
			{
				DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
				text = GroupBoardUtility.AppendListItemId(text, this.ListItem);
				if (this.View != null)
				{
					text = SPMobileUtility.AppendViewQueryString(text, this.View.ID);
				}
				text = GroupBoardMobileUtility.AppendDate(text, currentDate);
			}
			else
			{
				text = base.GenerateUrl();
			}
			return text;
		}
	}
}
