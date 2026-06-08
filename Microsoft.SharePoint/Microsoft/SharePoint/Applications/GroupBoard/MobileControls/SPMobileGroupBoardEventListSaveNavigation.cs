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
	// Token: 0x020034FF RID: 13567
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventListSaveNavigation : SPMobileSaveNavigation
	{
		// Token: 0x1700A2BC RID: 41660
		// (get) Token: 0x0601F9D3 RID: 129491 RVA: 0x00AF814C File Offset: 0x00AF634C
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

		// Token: 0x0601F9D4 RID: 129492 RVA: 0x00AF818C File Offset: 0x00AF638C
		public override bool TrySaveItem()
		{
			if (this.List.BaseTemplate == SPListTemplateType.Events && this.PageType == PAGETYPE.PAGE_NEWFORM && this.List.ContentTypesEnabled && this.List.ContentTypes.Count > 0)
			{
				this.ListItem["ContentTypeId"] = this.List.ContentTypes[0].Id;
			}
			return base.TrySaveItem();
		}
	}
}
