using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x02003508 RID: 13576
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileWhereaboutSharedComponent : SPMobileComponent
	{
		// Token: 0x1700A2CC RID: 41676
		// (get) Token: 0x0601F9F8 RID: 129528 RVA: 0x00AF8908 File Offset: 0x00AF6B08
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "__Whereabout_SharedComponent";
			}
		}

		// Token: 0x1700A2CD RID: 41677
		// (get) Token: 0x0601F9F9 RID: 129529 RVA: 0x00AF8910 File Offset: 0x00AF6B10
		internal SPListItem LoginUserItem
		{
			get
			{
				if (this.m_loginUserItem == null && this.View != null)
				{
					string text = string.Empty;
					foreach (object obj in this.View.ViewFields)
					{
						string text2 = (string)obj;
						text = text + "<FieldRef Name=\"" + text2 + "\"/>";
					}
					string text3 = "Whereabout";
					text = text + "<FieldRef Name=\"" + text3 + "\"/>";
					this.m_loginUserItem = GroupBoardMobileUtility.GetLoginUserItem(this.List, text, this.Web);
				}
				return this.m_loginUserItem;
			}
		}

		// Token: 0x1700A2CE RID: 41678
		// (get) Token: 0x0601F9FA RID: 129530 RVA: 0x00AF89D0 File Offset: 0x00AF6BD0
		internal WhereaboutsWebPart TopPageWhereaboutsWebPart
		{
			get
			{
				if (this.m_topPageWhereaboutsWebPart == null)
				{
					this.m_topPageWhereaboutsWebPart = GroupBoardUtility.TopPageWhereaboutsWebPart;
				}
				return this.m_topPageWhereaboutsWebPart;
			}
		}

		// Token: 0x04019E26 RID: 106022
		private SPListItem m_loginUserItem;

		// Token: 0x04019E27 RID: 106023
		private WhereaboutsWebPart m_topPageWhereaboutsWebPart;
	}
}
