using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:IECompatibleMetaTag runat=\"server\" />")]
public sealed class IECompatibleMetaTag : SPControl
{
	private static readonly Guid s_EnableIE11ModeKillSwitchId = new Guid("CEBE7926-D42A-4ED2-89AD-615311C60EDD");

	private static readonly Guid s_ignoreThemeKillSwitchId = new Guid("BCF65976-DD8F-47E8-9A27-2D4784E34E2F");

	private static readonly Guid s_IE11OptOut = Guid.Parse("80E47777-D21C-46E0-9139-7C7741EB4B54");

	private static readonly Guid s_MoreIEEdgeModeKillSwitchId = new Guid("5AF52364-9B7C-4D71-96A7-5ECB88A6ED2B");

	private static readonly Guid s_IEEdgeModeEngagementLoggingKillSwitchId = new Guid("824FF97D-8D80-4A78-A9DB-51DC22FEFE12");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		bool flag = false;
		bool flag2 = false;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (SPKillSwitch.IsActivated(s_EnableIE11ModeKillSwitchId, "07/03/2017", "enable IE edge mode for classic sharepoint pages"))
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IEEdgeMode, new KeyValuePair<string, string>[0]);
				if (expFeature != null && expFeature.Enabled)
				{
					flag = true;
				}
				IExpFeatureToggle expFeature2 = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IEBrowserDetection, new KeyValuePair<string, string>[0]);
				if (expFeature2 != null && expFeature2.Enabled)
				{
					flag2 = true;
				}
			}
		}
		else
		{
			bool flag3 = false;
			HttpContext current = HttpContext.Current;
			HttpRequest httpRequest = current?.Request;
			if (httpRequest != null)
			{
				HttpCookie httpCookie = httpRequest.Cookies["splnu"];
				flag3 = httpCookie != null && httpCookie.Value == "0";
			}
			SPContext current2 = SPContext.Current;
			SPWeb sPWeb = current2?.Web;
			SPSite sPSite = current2?.Site;
			SPList sPList = current2?.List;
			bool flag4 = !SPKillSwitch.IsActivated(s_ignoreThemeKillSwitchId, "01/02/2018", "ignore theme settings for useEdgeMode");
			if (!SPKillSwitch.IsActivated(s_MoreIEEdgeModeKillSwitchId, "03/07/2018", "enable IE edge more more boardly"))
			{
				flag = current2 != null && VariantConfiguration.IsExpFeatureToggleEnabled(current2, ExpFeatureId.ClassicPageIE11) && (!Utility.IsLayoutsRequest() || string.Compare(Path.GetFileName(current.Request.FilePath), "new.aspx", ignoreCase: true) != 0) && sPWeb != null && !sPWeb.SiteSubscriptionSettingsCache.SPListNewUXOff && sPSite != null && sPSite.Features[s_IE11OptOut] == null;
				if (!SPKillSwitch.IsActivated(s_IEEdgeModeEngagementLoggingKillSwitchId, "03/13/2018", "IE edge mode logging") && !flag)
				{
					dictionary.Add("UseEdgeMode", false);
					dictionary.Add("spContextIsNotNull", current2 != null);
					dictionary.Add("ClassicPageIE11FlightEnabled", VariantConfiguration.IsExpFeatureToggleEnabled(current2, ExpFeatureId.ClassicPageIE11));
					dictionary.Add("NotNewAspx", !Utility.IsLayoutsRequest() || string.Compare(Path.GetFileName(current.Request.FilePath), "new.aspx", ignoreCase: true) != 0);
					dictionary.Add("SPListNewUXOn", sPWeb != null && !sPWeb.SiteSubscriptionSettingsCache.SPListNewUXOff);
					dictionary.Add("IE11OptOutFeatureOff", sPSite != null && sPSite.Features[s_IE11OptOut] == null);
				}
			}
			else
			{
				flag = current2 != null && sPWeb != null && VariantConfiguration.IsExpFeatureToggleEnabled(current2, ExpFeatureId.ClassicPageIE11) && !flag3 && (!Utility.IsLayoutsRequest() || string.Compare(Path.GetFileName(current.Request.FilePath), "new.aspx", ignoreCase: true) != 0) && ((sPList != null && sPList.ListExperienceOptions == SPListExperience.NewExperience) || ((sPList == null || sPList.ListExperienceOptions != SPListExperience.ClassicExperience) && !sPWeb.SiteSubscriptionSettingsCache.SPListNewUXOff && sPWeb.Features[SPList.SPListNextWebOptOut] == null && sPSite != null && sPSite.Features[SPList.SPListNextSiteOptOut] == null && (flag4 || sPSite.Features[s_IE11OptOut] == null))) && (flag4 || string.IsNullOrEmpty(sPWeb.ThemedCssFolderUrl)) && (!flag4 || (sPSite != null && sPSite.Features[s_IE11OptOut] == null));
			}
			flag2 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IEBrowserDetection);
		}
		if (flag)
		{
			writer.Write("<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"/>");
			if (!SPKillSwitch.IsActivated(s_IEEdgeModeEngagementLoggingKillSwitchId, "03/13/2018", "IE edge mode logging"))
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("UseEdgeMode", true);
				SPUserEngagement.WriteLog("IE11EdgeMode", dictionary2);
			}
		}
		else
		{
			writer.Write("<meta http-equiv=\"X-UA-Compatible\" content=\"IE=10\"/>");
			if (!SPKillSwitch.IsActivated(s_IEEdgeModeEngagementLoggingKillSwitchId, "03/13/2018", "IE edge mode logging"))
			{
				SPUserEngagement.WriteLog("IE11EdgeMode", dictionary);
			}
		}
		if (flag2)
		{
			writer.Write("<script type='text/javascript'>var _browserisFlight = true;</script>");
		}
	}
}
