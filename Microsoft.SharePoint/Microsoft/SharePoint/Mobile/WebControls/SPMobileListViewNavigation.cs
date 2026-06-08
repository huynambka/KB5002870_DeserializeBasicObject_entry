using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025B3 RID: 9651
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileListViewNavigation : SPMobileLinkNavigation
	{
		// Token: 0x17007113 RID: 28947
		// (get) Token: 0x0601790D RID: 96525 RVA: 0x008F89BC File Offset: 0x008F6BBC
		// (set) Token: 0x0601790E RID: 96526 RVA: 0x008F8A66 File Offset: 0x008F6C66
		public override string Text
		{
			get
			{
				if (!string.IsNullOrEmpty(base.Text))
				{
					return base.Text;
				}
				string text = ((this.List != null) ? this.List.Title : string.Empty);
				if (string.IsNullOrEmpty(text))
				{
					return string.Empty;
				}
				if (this.AppendWebTitleToText && this.Web != null)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNavigationTextWithWebTitle", new object[0]);
					string ellipsisString = SPMobileUtility.GetEllipsisString(this.Web.Title, base.WebTitleLimit);
					return string.Format(invariantCulture, @string, new object[] { text, ellipsisString });
				}
				return text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x0601790F RID: 96527 RVA: 0x008F8A70 File Offset: 0x008F6C70
		protected override string GenerateUrl()
		{
			string viewUrl = SPMobileUtility.GetViewUrl(this.List, this.View, this.SharePointContext, this.MobileContext.CurrentFolder);
			if (string.IsNullOrEmpty(viewUrl))
			{
				return string.Empty;
			}
			return viewUrl;
		}

		// Token: 0x17007114 RID: 28948
		// (get) Token: 0x06017910 RID: 96528 RVA: 0x008F8AB0 File Offset: 0x008F6CB0
		protected override bool DisplayNavigation
		{
			get
			{
				bool flag = this.List.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems);
				return flag && null != this.View;
			}
		}
	}
}
