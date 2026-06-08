using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200237A RID: 9082
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WikiEditMobilePageButton : FormButton
	{
		// Token: 0x170069F4 RID: 27124
		// (get) Token: 0x0601633A RID: 90938 RVA: 0x00882496 File Offset: 0x00880696
		// (set) Token: 0x0601633B RID: 90939 RVA: 0x0088249E File Offset: 0x0088069E
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601633C RID: 90940 RVA: 0x008824A8 File Offset: 0x008806A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible && string.IsNullOrEmpty(base.NavigateUrl))
			{
				string text = SPAlternateUrl.ContextUri.ToString();
				base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/mwpsettings.aspx");
				base.NavigateUrl = SPMobileUtility.AppendUrlQueryString(base.NavigateUrl, text);
				base.NavigateUrl = WebPartMobileUtility.AppendPageViewQueryString(base.NavigateUrl, PageView.Shared);
			}
		}
	}
}
