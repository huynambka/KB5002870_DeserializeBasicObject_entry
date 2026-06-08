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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200242E RID: 9262
	[ToolboxData("<{0}:IECompatibleMetaTag runat=\"server\" />")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class IECompatibleMetaTag : SPControl
	{
		// Token: 0x06016C4B RID: 93259 RVA: 0x008B11C0 File Offset: 0x008AF3C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			bool flag = false;
			bool flag2 = false;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (SPKillSwitch.IsActivated(IECompatibleMetaTag.s_EnableIE11ModeKillSwitchId, "07/03/2017", "enable IE edge mode for classic sharepoint pages"))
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
				HttpContext httpContext = HttpContext.Current;
				HttpRequest httpRequest = ((httpContext != null) ? httpContext.Request : null);
				if (httpRequest != null)
				{
					HttpCookie httpCookie = httpRequest.Cookies["splnu"];
					flag3 = httpCookie != null && httpCookie.Value == "0";
				}
				SPContext spcontext = SPContext.Current;
				SPWeb spweb = ((spcontext != null) ? spcontext.Web : null);
				SPSite spsite = ((spcontext != null) ? spcontext.Site : null);
				SPList splist = ((spcontext != null) ? spcontext.List : null);
				bool flag4 = !SPKillSwitch.IsActivated(IECompatibleMetaTag.s_ignoreThemeKillSwitchId, "01/02/2018", "ignore theme settings for useEdgeMode");
				if (!SPKillSwitch.IsActivated(IECompatibleMetaTag.s_MoreIEEdgeModeKillSwitchId, "03/07/2018", "enable IE edge more more boardly"))
				{
					flag = spcontext != null && VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.ClassicPageIE11) && (!Utility.IsLayoutsRequest() || string.Compare(Path.GetFileName(httpContext.Request.FilePath), "new.aspx", true) != 0) && spweb != null && !spweb.SiteSubscriptionSettingsCache.SPListNewUXOff && spsite != null && spsite.Features[IECompatibleMetaTag.s_IE11OptOut] == null;
					if (!SPKillSwitch.IsActivated(IECompatibleMetaTag.s_IEEdgeModeEngagementLoggingKillSwitchId, "03/13/2018", "IE edge mode logging") && !flag)
					{
						dictionary.Add("UseEdgeMode", false);
						dictionary.Add("spContextIsNotNull", spcontext != null);
						dictionary.Add("ClassicPageIE11FlightEnabled", VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.ClassicPageIE11));
						dictionary.Add("NotNewAspx", !Utility.IsLayoutsRequest() || string.Compare(Path.GetFileName(httpContext.Request.FilePath), "new.aspx", true) != 0);
						dictionary.Add("SPListNewUXOn", spweb != null && !spweb.SiteSubscriptionSettingsCache.SPListNewUXOff);
						dictionary.Add("IE11OptOutFeatureOff", spsite != null && spsite.Features[IECompatibleMetaTag.s_IE11OptOut] == null);
					}
				}
				else
				{
					flag = spcontext != null && spweb != null && VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.ClassicPageIE11) && !flag3 && (!Utility.IsLayoutsRequest() || string.Compare(Path.GetFileName(httpContext.Request.FilePath), "new.aspx", true) != 0) && ((splist != null && splist.ListExperienceOptions == SPListExperience.NewExperience) || ((splist == null || splist.ListExperienceOptions != SPListExperience.ClassicExperience) && !spweb.SiteSubscriptionSettingsCache.SPListNewUXOff && spweb.Features[SPList.SPListNextWebOptOut] == null && spsite != null && spsite.Features[SPList.SPListNextSiteOptOut] == null && (flag4 || spsite.Features[IECompatibleMetaTag.s_IE11OptOut] == null))) && (flag4 || string.IsNullOrEmpty(spweb.ThemedCssFolderUrl)) && (!flag4 || (spsite != null && spsite.Features[IECompatibleMetaTag.s_IE11OptOut] == null));
				}
				flag2 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IEBrowserDetection);
			}
			if (flag)
			{
				writer.Write("<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"/>");
				if (!SPKillSwitch.IsActivated(IECompatibleMetaTag.s_IEEdgeModeEngagementLoggingKillSwitchId, "03/13/2018", "IE edge mode logging"))
				{
					SPUserEngagement.WriteLog("IE11EdgeMode", new Dictionary<string, object> { { "UseEdgeMode", true } });
				}
			}
			else
			{
				writer.Write("<meta http-equiv=\"X-UA-Compatible\" content=\"IE=10\"/>");
				if (!SPKillSwitch.IsActivated(IECompatibleMetaTag.s_IEEdgeModeEngagementLoggingKillSwitchId, "03/13/2018", "IE edge mode logging"))
				{
					SPUserEngagement.WriteLog("IE11EdgeMode", dictionary);
				}
			}
			if (flag2)
			{
				writer.Write("<script type='text/javascript'>var _browserisFlight = true;</script>");
			}
		}

		// Token: 0x0400E8A7 RID: 59559
		private static readonly Guid s_EnableIE11ModeKillSwitchId = new Guid("CEBE7926-D42A-4ED2-89AD-615311C60EDD");

		// Token: 0x0400E8A8 RID: 59560
		private static readonly Guid s_ignoreThemeKillSwitchId = new Guid("BCF65976-DD8F-47E8-9A27-2D4784E34E2F");

		// Token: 0x0400E8A9 RID: 59561
		private static readonly Guid s_IE11OptOut = Guid.Parse("80E47777-D21C-46E0-9139-7C7741EB4B54");

		// Token: 0x0400E8AA RID: 59562
		private static readonly Guid s_MoreIEEdgeModeKillSwitchId = new Guid("5AF52364-9B7C-4D71-96A7-5ECB88A6ED2B");

		// Token: 0x0400E8AB RID: 59563
		private static readonly Guid s_IEEdgeModeEngagementLoggingKillSwitchId = new Guid("824FF97D-8D80-4A78-A9DB-51DC22FEFE12");
	}
}
