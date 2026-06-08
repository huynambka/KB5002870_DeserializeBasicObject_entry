using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProjectSiteManagedModeAlert : HtmlGenericControl
{
	public ProjectSiteManagedModeAlert()
		: base("div")
	{
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			SPWeb web = SPContext.Current.Web;
			if (web.Features[WSS.PWSManagedFeatureUid] != null && web.AllProperties["MSPWAPROJUID"] is string webPropProjUid)
			{
				string text = FindPWALinkOnQuickLanch(web, webPropProjUid);
				string text2 = (web.AllProperties["PWAURL"] as string) ?? string.Empty;
				string url = web.Site.Url;
				text2 = text2.TrimEnd('/');
				url = url.TrimEnd('/');
				Guid guid = new Guid("614789CC-46BC-45F8-9D7E-91F33E115971");
				if (!SPKillSwitch.IsActivated(guid, "2/4/2018", "ProjectServer_ProjectSiteManagedModeEditProjectLink"))
				{
					text = SPHttpUtility.UrlPathEncode(text, true);
				}
				if (text2.ToLowerInvariant().Equals(url.ToLowerInvariant()))
				{
					base.Attributes.Add("class", "ms-status-yellow ms-status-msg");
					InnerHtml = string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("PROJECT_SITE_MANAGED_MODE_HOME_MESSAGE"), new object[2]
					{
						"<a href='" + text + "'>",
						"</a>"
					});
				}
				else
				{
					base.Attributes.Add("class", "ms-status-yellow ms-status-msg");
					InnerHtml = string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("PROJECT_SITE_MANAGED_MODE_EXTERNAL_HOME_MESSAGE"), new object[2]
					{
						"<a href='" + text + "'>",
						"</a>"
					});
				}
			}
		}
		base.OnPreRender(e);
	}

	private static string FindPWALinkOnQuickLanch(SPWeb targetWeb, string webPropProjUid)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		string text = null;
		foreach (SPNavigationNode item in (SPBaseCollection)targetWeb.Navigation.QuickLaunch)
		{
			SPNavigationNode val = item;
			if (!Uri.TryCreate(val.Url, UriKind.Absolute, out var result))
			{
				Uri baseUri = new Uri("http://fakebaseurl/");
				if (!Uri.TryCreate(baseUri, val.Url, out result))
				{
					result = null;
				}
			}
			if (result != null && Path.GetFileName(result.LocalPath).Equals("ProjectDrillDown.aspx", StringComparison.OrdinalIgnoreCase))
			{
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(result.Query);
				string text2 = nameValueCollection["ProjUid"];
				if (text2 != null && text2.Equals(webPropProjUid, StringComparison.OrdinalIgnoreCase))
				{
					text = val.Url;
					break;
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = PSQuickLaunchHelper.GetQuickLinkUrl(targetWeb);
		}
		return text;
	}
}
