using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("15F9766F-745D-4142-B4D8-AFB8260A33AA")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:searchadmindashboardwebpart")]
public sealed class SearchApplicationShortcutsList : WebPart
{
	private static string format_begin = "<table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td><table id='{0}' summary='{1}' >";

	private static string format_item = " \r\n            <tr>\r\n                <td style='padding-bottom: 5px' class='ms-vb'><img src='/_layouts/images/square.gif' alt='' />&nbsp;</td>\r\n                <td style='padding-bottom: 5px;padding-left: 5px;' class='ms-vb'>\r\n                    <a  href='{0}' >{1}</a>\r\n                </td>\r\n            </tr>\r\n        ";

	private static string format_end = "\r\n            </table></td></tr></table>\r\n            <table width='100%' cellpadding='0' cellspacing='0' border='0' style='' >\r\n            <tr><td colspan='2' class='ms-partline'><img src='/_layouts/images/blank.gif' width='1' height='1' alt='' /></td></tr>\r\n            </table>\r\n            \r\n            <div class='tb'>\r\n            <span style='height:10px;width:10px;position:relative;display:inline-block;overflow:hidden;'><img src='/_layouts/images/fgimg.png' alt='' style='left:-0px !important;top:-32px !important;position:absolute;' />\r\n            </span>\r\n            &nbsp;\r\n            <a class='ms-addnew' id='idHomePageNewLink' \r\n                href=/_layouts/listform.aspx?PageType=8&amp;ListId={0}&amp;RootFolder=' \r\n                onclick='javascript:NewItem2(event, &quot;/_layouts/listform.aspx?PageType=8&amp;ListId={0}&amp;RootFolder=&quot;);javascript:return false;' \r\n                target='_self'>\r\n                {1}\r\n            </a>\r\n            &nbsp;\r\n            <a class='ms-addnew' id='idHomePageEditLink' \r\n                href=/_layouts/listform.aspx?PageType=0&amp;ListId={0}&amp;RootFolder=' \r\n                onclick='javascript:NewItem2(event, &quot;/_layouts/listform.aspx?PageType=0&amp;ListId={0}&amp;RootFolder=&quot;);javascript:return false;' \r\n                target='_self'>\r\n                {2}\r\n            </a>\r\n            </div>\r\n        ";

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected O, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		SearchServiceApplication currentSearchApplication = SearchApplicationAdminPageBase.GetCurrentSearchApplication(HttpContext.Current.Request, cached: false);
		string text = ((SPPersistedObject)currentSearchApplication).Id.ToString();
		text = "SSA" + text.Replace("-", "").Replace("{", "").Replace("}", "");
		SPList val;
		try
		{
			val = SPControl.GetContextWeb(((Control)(object)this).Context).Lists[text];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714841655u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchApplicationShortcutsList:Error occurred while getting Link list {1} - error: {0}.", ex.GetType(), text);
			val = null;
		}
		if (val == null)
		{
			return;
		}
		writer.Write(string.Format(CultureInfo.InvariantCulture, format_begin, new object[2]
		{
			val.ID.ToString("N", CultureInfo.InvariantCulture),
			text
		}));
		currentSearchApplication.ShortcutsSites(out var searchCenterUrl, out var centralAdminUrl);
		if (!string.IsNullOrEmpty(searchCenterUrl))
		{
			writer.Write(string.Format(CultureInfo.InvariantCulture, format_item, new object[2]
			{
				searchCenterUrl,
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Dashboard_SearchCenter))
			}));
			writer.Write(string.Format(CultureInfo.InvariantCulture, format_item, new object[2]
			{
				searchCenterUrl + "/_layouts/listkeywords.aspx",
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Dashboard_SearchCenterKeywords))
			}));
			writer.Write(string.Format(CultureInfo.InvariantCulture, format_item, new object[2]
			{
				searchCenterUrl + "/_layouts/viewscopes.aspx",
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Dashboard_SearchCenterScopes))
			}));
		}
		if (!string.IsNullOrEmpty(centralAdminUrl))
		{
			writer.Write(string.Format(CultureInfo.InvariantCulture, format_item, new object[2]
			{
				centralAdminUrl + "/_admin/search/MSSWelcome.aspx",
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Dashboard_WelcomeToS2LinkText))
			}));
		}
		foreach (SPListItem item in (SPBaseCollection)val.Items)
		{
			SPListItem val2 = item;
			SPFieldUrlValue val3 = new SPFieldUrlValue((string)((SPItem)val2)["URL"]);
			if (val3 != null && !string.IsNullOrEmpty(val3.Url) && !string.IsNullOrEmpty(val3.Description))
			{
				writer.Write(string.Format(CultureInfo.InvariantCulture, format_item, new object[2]
				{
					val3.Url,
					SPHttpUtility.HtmlEncode(val3.Description)
				}));
			}
		}
		writer.Write(string.Format(CultureInfo.InvariantCulture, format_end, new object[3]
		{
			val.ID.ToString("D", CultureInfo.InvariantCulture),
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.S2Admin_LinksForYouList_NewLink)),
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.S2Admin_LinksForYouList_ManageLink))
		}));
	}
}
