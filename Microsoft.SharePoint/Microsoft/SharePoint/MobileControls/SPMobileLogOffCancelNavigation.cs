using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002685 RID: 9861
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLogOffCancelNavigation : SPMobileCancelNavigation
	{
		// Token: 0x17007323 RID: 29475
		// (get) Token: 0x06017D95 RID: 97685 RVA: 0x00908A28 File Offset: 0x00906C28
		// (set) Token: 0x06017D96 RID: 97686 RVA: 0x00908A58 File Offset: 0x00906C58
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
