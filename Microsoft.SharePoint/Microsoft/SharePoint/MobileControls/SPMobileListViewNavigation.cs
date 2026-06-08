using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002670 RID: 9840
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileListViewNavigation : SPMobileLinkNavigation
	{
		// Token: 0x170072F7 RID: 29431
		// (get) Token: 0x06017D3B RID: 97595 RVA: 0x00907A98 File Offset: 0x00905C98
		// (set) Token: 0x06017D3C RID: 97596 RVA: 0x00907B3D File Offset: 0x00905D3D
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
					string @string = SPResource.GetString("MobileNavigationTextWithWebTitle", new object[0]);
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

		// Token: 0x06017D3D RID: 97597 RVA: 0x00907B48 File Offset: 0x00905D48
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetViewUrl(this.List, this.View, this.SharePointContext, this.MobileContext.CurrentFolder);
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
			if (!string.IsNullOrEmpty(filterFieldQueryString))
			{
				string filterValueQueryString = SPMobileUtility.GetFilterValueQueryString();
				text = SPMobileUtility.AppendFilterFieldQueryString(text, filterFieldQueryString);
				text = SPMobileUtility.AppendFilterValueQueryString(text, filterValueQueryString);
			}
			return text;
		}

		// Token: 0x170072F8 RID: 29432
		// (get) Token: 0x06017D3E RID: 97598 RVA: 0x00907BAC File Offset: 0x00905DAC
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
