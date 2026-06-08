using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.SocialData;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SocialDataFrame : Page
{
	protected HtmlGenericControl socialDataFrameTitle;

	protected HtmlTitle socialDataFrameTitle2;

	protected ApplicationPageLink ExplicitLogon;

	protected SocialTabControl TabControl;

	protected SocialDataFrameManager DataFrameManager;

	protected SocialRecentItemControl RecentItemControl;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		CssRegistration.Register("webtaggingui.css");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		base.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		if (UserProfileServiceHandler.GetHandler(Context).IsAnonymousAccess)
		{
			ULS.SendTraceTag(3541024u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "FeatureUsageEvent: SocialDataFrame Loaded in Mode : AnonymousAccess");
			((Control)(object)ExplicitLogon).Visible = true;
			TabControl.Visible = false;
			DataFrameManager.Visible = false;
			RecentItemControl.Visible = false;
			return;
		}
		SocialListItemHandler socialListItemHandler = new SocialListItemHandler(this);
		if (socialListItemHandler.IsItemAvailable)
		{
			ULS.SendTraceTag(3541025u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "FeatureUsageEvent: SocialDataFrame Loaded in Mode : ItemAccess");
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7741), new object[2] { socialListItemHandler.ListTitle, socialListItemHandler.ItemName });
			if (socialDataFrameTitle != null)
			{
				socialDataFrameTitle.InnerText = text;
			}
			if (socialDataFrameTitle2 != null)
			{
				socialDataFrameTitle2.Text = SPHttpUtility.HtmlEncode(text);
			}
		}
		else
		{
			ULS.SendTraceTag(3541026u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Medium, "FeatureUsageEvent: SocialDataFrame Loaded in Mode : No Item Handler");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnError(EventArgs e)
	{
		base.OnError(e);
		Exception lastError = base.Server.GetLastError();
		base.Server.ClearError();
		if (lastError is SqlException)
		{
			string text = SPContext.Current.Web.Language.ToString(CultureInfo.InvariantCulture);
			string text2 = StringResourceManager.GetString((LocStringId)7671);
			string format = "\r\n                    <html>\r\n                      <head><script type='text/javascript' src='/_layouts/{0}/init.js'></script></head>\r\n                      <body><span style='color: red;'>{1}</span></body>\r\n                    </html>\r\n                                     ";
			string text3 = string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				text,
				SPHttpUtility.HtmlEncode(text2)
			});
			SPEncode.WriteNoEncode(base.Response, text3);
			return;
		}
		throw lastError;
	}
}
