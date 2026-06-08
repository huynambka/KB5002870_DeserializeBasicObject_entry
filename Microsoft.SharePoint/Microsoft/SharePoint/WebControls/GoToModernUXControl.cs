using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023CD RID: 9165
	public class GoToModernUXControl : Control
	{
		// Token: 0x06016860 RID: 92256 RVA: 0x0089ECDC File Offset: 0x0089CEDC
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (SPKillSwitch.IsActivated(GoToModernUXControl.ShowGoBackToModernButtonKillSwitch, "05/14/2017", "ShowGoBackToModernButton") || SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShowGoBackToModernButton) || HttpContext.Current == null || SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "ExplorerWindowUrl") || SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
			{
				this.Visible = false;
				return;
			}
			if (!SPKillSwitch.IsActivated(GoToModernUXControl.SitePageShowButtonKillSwitch, "07/04/2017", "ShowGoBackToModernButton in Site Pages") && HttpContext.Current != null && HttpContext.Current.Request.Path != null && HttpContext.Current.Request.Path.EndsWith(SPUtility.ContextLayoutsFolder + "/viewlsts.aspx", StringComparison.OrdinalIgnoreCase))
			{
				HttpCookie httpCookie = HttpContext.Current.Request.Cookies["splnu"];
				if (!WebPartPage.OptOutCookieIsOn(httpCookie))
				{
					this.Visible = false;
					return;
				}
				this.ShowReturnToModernLink(true);
				return;
			}
			else
			{
				if (SPContext.Current.Web == null || SPContext.Current.Web.WebPartManager == null || SPContext.Current.Web.WebPartManager.WebParts == null || SPContext.Current.List == null || SPContext.Current.Web.FileType == SPTemplateFileType.WikiPage || !SPContext.Current.List.CanRenderNewExperience)
				{
					this.Visible = false;
					return;
				}
				WebPartCollection webParts = SPContext.Current.Web.WebPartManager.WebParts;
				if (webParts.Count != 1)
				{
					this.Visible = false;
					return;
				}
				XsltListViewWebPart xsltListViewWebPart = webParts[0] as XsltListViewWebPart;
				XsltListFormWebPart xsltListFormWebPart = webParts[0] as XsltListFormWebPart;
				if (xsltListViewWebPart == null && xsltListFormWebPart == null)
				{
					this.Visible = false;
					return;
				}
				if ((SPContext.Current.Web.SiteSubscriptionSettingsCache.SPListNewUXOff || SPContext.Current.Web.Features[SPList.SPListNextWebOptOut] != null || SPContext.Current.Web.Site.Features[SPList.SPListNextSiteOptOut] != null || SPContext.Current.List.ListExperienceOptions == SPListExperience.ClassicExperience) && SPContext.Current.List.ListExperienceOptions != SPListExperience.NewExperience)
				{
					this.Visible = false;
					return;
				}
				HttpCookie httpCookie = HttpContext.Current.Request.Cookies["splnu"];
				this.ShowReturnToModernLink(WebPartPage.OptOutCookieIsOn(httpCookie));
				return;
			}
		}

		// Token: 0x06016861 RID: 92257 RVA: 0x0089EF3C File Offset: 0x0089D13C
		private void ShowReturnToModernLink(bool bReturn)
		{
			string @string = SPResource.GetString("ReturnToModernSharePoint", new object[0]);
			this.Controls.Add(new LiteralControl(string.Format(CultureInfo.CurrentUICulture, "<div style='padding-top:30px'><hr style='margin-left:-5px'/><a onclick='GoToModern({0})' href='#'>{1}</a></div>", new object[]
			{
				bReturn ? "true" : "false",
				SPHttpUtility.HtmlEncode(@string)
			})));
		}

		// Token: 0x0400E67F RID: 59007
		private static readonly Guid ShowGoBackToModernButtonKillSwitch = new Guid("EF048E8A-2D61-4D47-82DA-2C6B63533841");

		// Token: 0x0400E680 RID: 59008
		private static readonly Guid SitePageShowButtonKillSwitch = new Guid("DA735347-968B-4176-B564-EB7EF778F90D");
	}
}
