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
	// Token: 0x020034F5 RID: 13557
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventListCancelNavigation : SPMobileCancelNavigation
	{
		// Token: 0x1700A2A0 RID: 41632
		// (get) Token: 0x0601F99F RID: 129439 RVA: 0x00AF7834 File Offset: 0x00AF5A34
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = GroupBoardMobileUtility.AppendDate(base.RedirectUrl, GroupBoardMobileUtility.GetCurrentDate());
				if (!SPUtility.IsAnonymousAccess)
				{
					int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					return GroupBoardMobileUtility.AppendUserId(text, Convert.ToString(currentUserId, invariantCulture));
				}
				return text;
			}
		}
	}
}
