using System;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SocialUIHelper
{
	internal static string BuildOnlineHelpLink()
	{
		string text = StringResourceManager.GetString((LocStringId)7640);
		string text2 = StringResourceManager.GetString((LocStringId)7641);
		string text3 = "WSSEndUser_SuggestedKeyWords";
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			return string.Empty;
		}
		string text4 = "<a href=\"javascript:HelpWindowKey('" + text3 + "');\"onclick=\"HelpWindowKey('" + text3 + "'); return false;\" >" + SPHttpUtility.HtmlEncode(text2) + "</a>";
		return string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(text), new object[1] { text4 });
	}

	internal static string GetBookmarkletLink()
	{
		return GetBookmarkletLink(StringResourceManager.GetString((LocStringId)7580));
	}

	internal static string GetBookmarkletLink(string text)
	{
		string empty = string.Empty;
		SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
		if (contextSite == null)
		{
			return string.Empty;
		}
		empty = ((contextSite.RootWeb.UIVersion < 4) ? GetV4BookmarkletUrl() : StringUtils.ConcatUrls(contextSite.Url, "/_layouts/SocialDataFrame.aspx"));
		return GetBookmarkletLink(empty, text);
	}

	internal static string GetV4BookmarkletUrl()
	{
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		Guid rawPartitionID = UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current);
		Guid partitionID = rawPartitionID;
		string mySitePortalUrl = proxy.GetMySitePortalUrl((SPUrlZone)0, partitionID);
		if (string.IsNullOrEmpty(mySitePortalUrl))
		{
			return string.Empty;
		}
		return PersonalSpaceGlobal.EnsureNoTrailingSlash(mySitePortalUrl) + "/_layouts/SocialDataFrame.aspx";
	}

	private static string GetBookmarkletLink(string url, string text)
	{
		if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		string attributeToEncode = "javascript:var%20d=document,l=d.location,e=encodeURIComponent,du='" + SPHttpUtility.EcmaScriptStringLiteralEncode(url) + "',u=du+'?Title='+e(d.title)+'&Src=bm'+'&DisplayUrl='+e(l.href)+'&Url='+e(l.href);if (typeof(OpenTagDialog)=='function'){OpenTagDialog(du);}else{window.open(u,null,'toolbar=0,status=0,resizable=0,scrollbars=1,width=650,height=400')}void(0);";
		return "<a title=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7579)) + "\"href=\"" + HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode) + "\">" + SPHttpUtility.HtmlEncode(text) + "</a>";
	}

	internal static bool IsExternalSite(Page page)
	{
		if (page == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(page.Request["Src"]) && page.Request["Src"] == "bm")
		{
			return true;
		}
		return false;
	}

	internal static string GetImageFromTermLabel(string termLabel)
	{
		if (string.IsNullOrEmpty(termLabel))
		{
			return null;
		}
		string strB = StringResourceManager.GetString("SocialTag_QuickTag_ILikeIt");
		if (string.Compare(termLabel, strB, StringComparison.CurrentCulture) == 0)
		{
			return "QuickTagILikeIt_16.png";
		}
		return "socialtag.png";
	}

	internal static string GetImage(SocialTag tag)
	{
		if (tag == null)
		{
			return null;
		}
		string name = tag.Term.Name;
		return GetImageFromTermLabel(name);
	}

	internal static string GetImage(SocialComment comment)
	{
		if (comment == null)
		{
			return null;
		}
		return "noteboard_16x16.png";
	}

	internal static string GetHierarchicalRepresentation(Term term)
	{
		string text = "[";
		if (term.TermSet != null)
		{
			text += term.TermSet.Name;
			text += ":";
		}
		text += term.GetPath();
		return text + "]";
	}

	internal static Uri CreateTagProfileUrl(Uri mySiteHostUrl, Guid termId)
	{
		string value = PersonalSpaceGlobal.EnsureTrailingSlash(mySiteHostUrl.AbsoluteUri);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(value);
		stringBuilder.Append("tagprofile.aspx");
		stringBuilder.Append("?");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("termid", termId.ToString()));
		return new Uri(stringBuilder.ToString());
	}

	internal static string CreateTagProfileUrl(string baseUrl, Guid termId)
	{
		return baseUrl + "?" + SPHttpUtility.UrlKeyValueEncode(SocialTagUtility.TermIDQueryString, termId.ToString("D", CultureInfo.InvariantCulture));
	}
}
