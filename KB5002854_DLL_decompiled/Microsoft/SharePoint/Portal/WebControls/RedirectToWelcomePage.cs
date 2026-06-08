using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class RedirectToWelcomePage : Control
{
	private const string redirectIndicatorUrlParam = "sdupgwelredir";

	protected override void OnInit(EventArgs e)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		base.OnInit(e);
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "sdupgwelredir");
		if (value != null && value.Length > 0)
		{
			ULS.SendTraceTag(946288995u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "RedirectToWelcomePage control which redirects to the welcome page was placed on the welcome page itself at \"{0}\".", new object[1] { SPAlternateUrl.ContextUri.AbsolutePath }));
			return;
		}
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			throw new Exception(StringResourceManager.GetString((LocStringId)7269));
		}
		SPContext current2 = SPContext.Current;
		if (current2 == null)
		{
			throw new Exception(StringResourceManager.GetString((LocStringId)7270));
		}
		string welcomePageUrl = null;
		string webUrl = null;
		string pageListUrl = null;
		string defaultPageName = null;
		Guid siteId = current2.Site.ID;
		Guid webId = current2.Web.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteId);
			try
			{
				SPWeb val2 = null;
				try
				{
					val2 = val.OpenWeb(webId);
					if (val2 != null)
					{
						webUrl = val2.Url;
						pageListUrl = PublishingWeb.GetPagesListName(val2);
						defaultPageName = PublishingWeb.DefaultDefaultPageName;
						welcomePageUrl = val2.RootFolder.WelcomePage;
						ULS.SendTraceTag(946288996u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "Found welcome page Url: {0}", welcomePageUrl);
					}
				}
				catch (Exception ex)
				{
					welcomePageUrl = null;
					ULS.SendTraceTag(926036837u, ULSCat.msoulscat_siteupgradeutils_cs, ULSTraceLevel.High, "Exception occured trying to get WelcomePage. " + ex.ToString());
				}
				finally
				{
					if (val2 != null)
					{
						val2.Close();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		if (welcomePageUrl == null || welcomePageUrl.Length < 1)
		{
			welcomePageUrl = Path.Combine(Path.Combine(webUrl, pageListUrl), defaultPageName);
			ULS.SendTraceTag(946288997u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Could not find welcome page url for web \"{0}\".  Assuming the welcome page is at \"{1}\" instead.", new object[2] { webUrl, welcomePageUrl }));
		}
		if (welcomePageUrl.Contains("?"))
		{
			welcomePageUrl += "&";
		}
		else
		{
			welcomePageUrl += "?";
		}
		welcomePageUrl += "sdupgwelredir=1";
		string query = SPAlternateUrl.ContextUri.Query;
		if (query != null && query.Length > 0)
		{
			welcomePageUrl = welcomePageUrl + "&" + query.Substring(1);
		}
		ULS.SendTraceTag(946288998u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "RedirectToWelcomePage -- Redirecting to Url: {0}", welcomePageUrl);
		SPUtility.Redirect(welcomePageUrl, (SPRedirectFlags)64, current);
	}
}
