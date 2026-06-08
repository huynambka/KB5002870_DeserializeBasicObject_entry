using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002676 RID: 9846
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsCancelNavigation : SPMobileCancelNavigation
	{
		// Token: 0x17007309 RID: 29449
		// (get) Token: 0x06017D5C RID: 97628 RVA: 0x00907F98 File Offset: 0x00906198
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = string.Empty;
				string text2 = "ID";
				int urlKeyValueAsInt = SPMobileUtility.GetUrlKeyValueAsInt(HttpContext.Current, text2);
				if (urlKeyValueAsInt == -1)
				{
					string text3 = "bloghome.aspx";
					text = SPMobileUtility.GetPageUrl(text3, this.Web);
					if (!string.IsNullOrEmpty(text))
					{
						text = MoblogUtility.AppendViewType(text, false);
						text = MoblogUtility.AppendCategory(text);
					}
				}
				else
				{
					string text4 = "disppost.aspx";
					text = SPMobileUtility.GetUrlWithListId(text4, this.List);
					if (!string.IsNullOrEmpty(text))
					{
						return SPMobileUtility.AppendListItemId(text, this.ListItem, this.SharePointContext);
					}
				}
				return text;
			}
		}
	}
}
