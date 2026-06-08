using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025BA RID: 9658
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLogoutPageNavigation : SPMobileLinkNavigation
	{
		// Token: 0x17007122 RID: 28962
		// (get) Token: 0x0601792C RID: 96556 RVA: 0x008F8E96 File Offset: 0x008F7096
		protected override string PageFileName
		{
			get
			{
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					return "mbllogout.aspx";
				}
				return "authn_signout.aspx";
			}
		}

		// Token: 0x17007123 RID: 28963
		// (get) Token: 0x0601792D RID: 96557 RVA: 0x008F8EAC File Offset: 0x008F70AC
		public override string Text
		{
			get
			{
				return (string)HttpContext.GetGlobalResourceObject("wss", "mobile_logout_text", CultureInfo.CurrentUICulture);
			}
		}

		// Token: 0x0601792E RID: 96558 RVA: 0x008F8ED4 File Offset: 0x008F70D4
		protected override string GenerateUrl()
		{
			return SPMobileUtility.AppendSourceQueryString(SPMobileUtility.GetPageUrl(this.PageFileName, this.Web), SPMobileUtility.GetCurrentUrl());
		}

		// Token: 0x17007124 RID: 28964
		// (get) Token: 0x0601792F RID: 96559 RVA: 0x008F8EF1 File Offset: 0x008F70F1
		protected override bool DisplayNavigation
		{
			get
			{
				return !SPUtility.IsAnonymousAccess;
			}
		}
	}
}
