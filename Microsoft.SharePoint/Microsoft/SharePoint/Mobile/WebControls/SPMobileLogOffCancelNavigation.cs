using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025BD RID: 9661
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileLogOffCancelNavigation : SPMobileCancelNavigation
	{
		// Token: 0x17007129 RID: 28969
		// (get) Token: 0x0601793C RID: 96572 RVA: 0x008F90DC File Offset: 0x008F72DC
		// (set) Token: 0x0601793D RID: 96573 RVA: 0x008F910C File Offset: 0x008F730C
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = SPMobileUtility.GetSourceQueryString();
				text = SPHttpUtility.UrlPathEncode(text, true, true);
				text = SPMobileUtility.EncodeQueryStrings(text);
				base.RedirectUrl = text;
				return base.RedirectUrl;
			}
			set
			{
				base.RedirectUrl = value;
			}
		}
	}
}
