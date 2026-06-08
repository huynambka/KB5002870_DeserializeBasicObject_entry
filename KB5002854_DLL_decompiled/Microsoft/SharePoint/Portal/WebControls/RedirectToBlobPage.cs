using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class RedirectToBlobPage : Control
{
	private const string redirectIndicatorUrlParam = "sdupgblobredir";

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "sdupgblobredir");
		if (value != null && value.Length > 0)
		{
			ULS.SendTraceTag(946288951u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "RedirectToBlobPage control which redirects to the blob content page was placed on the blob content page itself at \"{0}\".", SPAlternateUrl.ContextUri.AbsolutePath);
			return;
		}
		Guid listingId = PageInfo.GetPageInfo().ListingId;
		if (listingId == Guid.Empty)
		{
			ULS.SendTraceTag(946288952u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "Listing Id missing from query string");
			ErrorUtils.RedirectToStandardErrorPage((LocStringId)2746);
		}
		DataTable v2ListItemCrossWeb = SPSCategoryUtil.GetV2ListItemCrossWeb("GUID", listingId.ToString(), SPContext.Current.Site);
		if (v2ListItemCrossWeb.Rows.Count < 1)
		{
			ErrorUtils.RedirectToStandardErrorPage((LocStringId)2746);
			return;
		}
		if (v2ListItemCrossWeb.Rows.Count > 1)
		{
			ULS.SendTraceTag(946288953u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "More than one list item found with the same tp_GUID {0}", listingId.ToString());
		}
		DataRow dataRow = v2ListItemCrossWeb.Rows[0];
		string text = dataRow["URL"] as string;
		ULS.SendTraceTag(946288993u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "redirect Url is: {0}", text);
		if (!string.IsNullOrEmpty(text))
		{
			text = SPSCategoryUtil.GetUrlFromWSSUrlFormat(text);
			if (SPUrlUtility.IsProtocolAllowed(text))
			{
				HttpContext current = HttpContext.Current;
				if (current == null)
				{
					throw new ArgumentException(StringResourceManager.GetString((LocStringId)7269));
				}
				text = ((!text.Contains("?")) ? (text + "?") : (text + "&"));
				text += "sdupgblobredir=1";
				string query = SPAlternateUrl.ContextUri.Query;
				if (query != null && query.Length > 0)
				{
					text = text + "&" + query.Substring(1);
				}
				ULS.SendTraceTag(946288994u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "RedirectToBlobPage -- Redirecting to Url: {0}", text);
				SPUtility.Redirect(text, (SPRedirectFlags)64, current);
			}
		}
		ErrorUtils.RedirectToStandardErrorPage((LocStringId)2746);
	}
}
