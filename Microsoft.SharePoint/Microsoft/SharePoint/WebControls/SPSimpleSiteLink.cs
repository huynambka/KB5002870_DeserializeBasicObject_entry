using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002230 RID: 8752
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPSimpleSiteLink : HyperLink
	{
		// Token: 0x060157A5 RID: 87973 RVA: 0x00840CB0 File Offset: 0x0083EEB0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			SPWeb web = SPContext.Current.Web;
			base.NavigateUrl = web.ServerRelativeUrl;
			this.ToolTip = web.Title;
			if (DeltaPage.IsRenderingDelta(this.Page))
			{
				base.Attributes["onclick"] = "if (typeof(SPUpdatePage) !== 'undefined') return SPUpdatePage(slNavUrl);";
			}
			string text = "ctrl.href = slNavUrl;";
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPSimpleSiteLink), "smpsl", "var slNavUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.NavigateUrl) + "';");
			MdsChromeControl.RegisterPageUpdateOnLoad(this);
			MdsChromeControl.RegisterPageUpdateFunction(text, this);
			base.OnPreRender(e);
		}
	}
}
