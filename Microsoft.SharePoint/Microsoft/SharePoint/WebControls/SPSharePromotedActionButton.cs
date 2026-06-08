using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002430 RID: 9264
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPSharePromotedActionButton : SPPromotedActionButton
	{
		// Token: 0x06016C51 RID: 93265 RVA: 0x008B16CC File Offset: 0x008AF8CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!SPKillSwitch.IsActivated(SPSharePromotedActionButton.checkClientRenderlKillSwitch, "3/23/2017", "Return if ClientRender"))
			{
				DeltaPage deltaPage = this.Page as DeltaPage;
				if (deltaPage != null && deltaPage.IsClientRender)
				{
					return;
				}
			}
			this.ThemeKey = "spcommon";
			this.ImageUrl = SPUtility.GetThemedImageUrl(SPUtility.ContextImagesRoot + "spcommon.png", "spcommon");
			this.OffsetX = 200;
			this.OffsetY = 48;
			this.HoverOffsetX = 91;
			this.HoverOffsetY = 232;
			this.Width = 16;
			this.Height = 16;
			this.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "ShareActionButtonText", new object[0]);
			this.AlternateText = SPResource.GetString(CultureInfo.CurrentUICulture, "ShareActionButtonAltText", new object[0]);
			this.ToolTip = SPResource.GetString(CultureInfo.CurrentUICulture, "ShareActionButtonTooltip", new object[0]);
			this.ID = "site_share_button";
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if ((SPAccessRequestsUtility.CanUserShareWeb(contextWeb) || SPAccessRequestsUtility.CanUserForwardWeb(contextWeb)) && !SPUtility.IsGroupWeb(contextWeb))
			{
				this.OnClientClick = string.Format(CultureInfo.InvariantCulture, "EnsureScriptFunc('sharing.js', 'DisplaySharingDialog', function(){{DisplaySharingDialog('{0}')}}); return false;", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(contextWeb.ServerRelativeUrl) });
			}
			else
			{
				this.Visible = false;
			}
			this.Page.Items[typeof(SPSharePromotedActionButton)] = this;
		}

		// Token: 0x06016C52 RID: 93266 RVA: 0x008B1847 File Offset: 0x008AFA47
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SPSharePromotedActionButton GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SPSharePromotedActionButton)] as SPSharePromotedActionButton;
		}

		// Token: 0x0400E8AE RID: 59566
		private const string c_onclickscript = "EnsureScriptFunc('sharing.js', 'DisplaySharingDialog', function(){{DisplaySharingDialog('{0}')}}); return false;";

		// Token: 0x0400E8AF RID: 59567
		internal static readonly Guid checkClientRenderlKillSwitch = new Guid("312D46CB-4127-4A18-9924-19B50077F90D");
	}
}
