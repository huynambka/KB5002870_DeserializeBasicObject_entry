using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002679 RID: 9849
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobilePostsDeleteNavigation : SPMobileDeleteNavigation
	{
		// Token: 0x1700730D RID: 29453
		// (get) Token: 0x06017D65 RID: 97637 RVA: 0x009082FC File Offset: 0x009064FC
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = "bloghome.aspx";
				return SPMobileUtility.GetPageUrl(text, this.Web);
			}
		}
	}
}
