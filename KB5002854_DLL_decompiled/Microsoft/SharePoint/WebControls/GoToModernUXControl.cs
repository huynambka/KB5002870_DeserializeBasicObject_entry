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

namespace Microsoft.SharePoint.WebControls;

public class GoToModernUXControl : Control
{
	private static readonly Guid ShowGoBackToModernButtonKillSwitch = new Guid("EF048E8A-2D61-4D47-82DA-2C6B63533841");

	private static readonly Guid SitePageShowButtonKillSwitch = new Guid("DA735347-968B-4176-B564-EB7EF778F90D");

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (SPKillSwitch.IsActivated(ShowGoBackToModernButtonKillSwitch, "05/14/2017", "ShowGoBackToModernButton") || SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShowGoBackToModernButton) || HttpContext.Current == null || SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "ExplorerWindowUrl") || SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
		{
			Visible = false;
			return;
		}
		HttpCookie cookie;
		if (!SPKillSwitch.IsActivated(SitePageShowButtonKillSwitch, "07/04/2017", "ShowGoBackToModernButton in Site Pages") && HttpContext.Current != null && HttpContext.Current.Request.Path != null && HttpContext.Current.Request.Path.EndsWith(SPUtility.ContextLayoutsFolder + "/viewlsts.aspx", StringComparison.OrdinalIgnoreCase))
		{
			cookie = HttpContext.Current.Request.Cookies["splnu"];
			if (!WebPartPage.OptOutCookieIsOn(cookie))
			{
				Visible = false;
			}
			else
			{
				ShowReturnToModernLink(bReturn: true);
			}
			return;
		}
		if (SPContext.Current.Web == null || SPContext.Current.Web.WebPartManager == null || SPContext.Current.Web.WebPartManager.WebParts == null || SPContext.Current.List == null || SPContext.Current.Web.FileType == SPTemplateFileType.WikiPage || !SPContext.Current.List.CanRenderNewExperience)
		{
			Visible = false;
			return;
		}
		WebPartCollection webParts = SPContext.Current.Web.WebPartManager.WebParts;
		if (webParts.Count != 1)
		{
			Visible = false;
			return;
		}
		XsltListViewWebPart xsltListViewWebPart = webParts[0] as XsltListViewWebPart;
		XsltListFormWebPart xsltListFormWebPart = webParts[0] as XsltListFormWebPart;
		if (xsltListViewWebPart == null && xsltListFormWebPart == null)
		{
			Visible = false;
			return;
		}
		if ((SPContext.Current.Web.SiteSubscriptionSettingsCache.SPListNewUXOff || SPContext.Current.Web.Features[SPList.SPListNextWebOptOut] != null || SPContext.Current.Web.Site.Features[SPList.SPListNextSiteOptOut] != null || SPContext.Current.List.ListExperienceOptions == SPListExperience.ClassicExperience) && SPContext.Current.List.ListExperienceOptions != SPListExperience.NewExperience)
		{
			Visible = false;
			return;
		}
		cookie = HttpContext.Current.Request.Cookies["splnu"];
		ShowReturnToModernLink(WebPartPage.OptOutCookieIsOn(cookie));
	}

	private void ShowReturnToModernLink(bool bReturn)
	{
		string valueToEncode = SPResource.GetString("ReturnToModernSharePoint");
		Controls.Add(new LiteralControl(string.Format(CultureInfo.CurrentUICulture, "<div style='padding-top:30px'><hr style='margin-left:-5px'/><a onclick='GoToModern({0})' href='#'>{1}</a></div>", new object[2]
		{
			bReturn ? "true" : "false",
			SPHttpUtility.HtmlEncode(valueToEncode)
		})));
	}
}
