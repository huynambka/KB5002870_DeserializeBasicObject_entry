using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchArea : SPControl
{
	internal const string SearchInputID = "idSearchInput";

	private string resultsPage = "/" + SPUtility.ContextLayoutsFolder + "/searchresults.aspx";

	public string SearchTextToolTip
	{
		get
		{
			string text = ViewState["SearchTextToolTip"] as string;
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("SearchAreaSearchThisSite");
			}
			return text;
		}
		set
		{
			ViewState["SearchTextToolTip"] = value;
		}
	}

	public string SearchImageToolTip
	{
		get
		{
			string text = ViewState["SearchImageToolTip"] as string;
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("SearchAreaGo");
			}
			return text;
		}
		set
		{
			ViewState["SearchImageToolTip"] = value;
		}
	}

	public string SearchScopeToolTip
	{
		get
		{
			string text = ViewState["SearchScopeToolTip"] as string;
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("SearchScopeToolTip");
			}
			return text;
		}
		set
		{
			ViewState["SearchScopeToolTip"] = value;
		}
	}

	public string SearchTextValue
	{
		get
		{
			string text = ViewState["SearchTextValue"] as string;
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("SearchTextValue");
			}
			return text;
		}
		set
		{
			ViewState["SearchTextValue"] = value;
		}
	}

	private string EncodedUrl
	{
		get
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			return SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(contextWeb.Url + resultsPage, allowHashParameter: false, encodeUnicodeCharacters: false));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	private bool IsInResultsPage()
	{
		return SPAlternateUrl.ContextUri.ToString().IndexOf(resultsPage, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SearchAreaHyperlink searchAreaHyperlink = new SearchAreaHyperlink();
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			searchAreaHyperlink.ImageUrl = "/_layouts/15/images/fgimg.png?rev=43";
			searchAreaHyperlink.Width = 13;
			searchAreaHyperlink.Height = 13;
			searchAreaHyperlink.OffsetX = 0;
			searchAreaHyperlink.OffsetY = 232;
		}
		else
		{
			searchAreaHyperlink.ImageUrl = "/_layouts/images/fgimg.png";
			searchAreaHyperlink.Width = 13;
			searchAreaHyperlink.Height = 13;
			searchAreaHyperlink.OffsetX = 0;
			searchAreaHyperlink.OffsetY = 296;
		}
		searchAreaHyperlink.Text = SPHttpUtility.HtmlEncode(SearchImageToolTip);
		searchAreaHyperlink.NavigateUrl = "javascript:";
		searchAreaHyperlink.Attributes["onclick"] = GetHyperlinkOnClickAttribute();
		Controls.Add(searchAreaHyperlink);
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPPageContentManager.RegisterStartupScript(this, typeof(SearchArea), "searchAreaUrl", "var searchAreaUrl = '" + EncodedUrl + "';");
		string function = "SearchAreaPageUpdate(ctrl,data);";
		string strScopeList;
		bool flag = IsListScope(SPContext.Current.List, out strScopeList);
		string json = "{\r\n\"Site\" : {\"text\" : \"" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "search_Scope_Site", CultureInfo.CurrentUICulture)) + "\",\r\n            \"value\" : \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Web.Url) + "\"},\r\n\"List\" : {\"text\" : \"" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "search_Scope_List", CultureInfo.CurrentUICulture)) + "\",\r\n            \"value\" : \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(strScopeList) + "\",\r\n            \"isValid\" : " + flag.ToString().ToLowerInvariant() + "},\r\n\"SearchAreaUrl\" : \"" + EncodedUrl + "\"\r\n};\r\n";
		MdsChromeControl.RegisterPageUpdateFunction(function, this);
		MdsChromeControl.RegisterPageUpdateJson(json, this);
		base.OnPreRender(e);
	}

	private static bool IsListScope(SPList list, out string strScopeList)
	{
		strScopeList = string.Empty;
		if (list != null && !list.NoCrawl && ((list.BaseTemplate != SPListTemplateType.DocumentLibrary && list.BaseTemplate != SPListTemplateType.WebPageLibrary) || SPContext.Current.ItemId <= 0))
		{
			strScopeList = list.ID.ToString();
		}
		return !string.IsNullOrEmpty(strScopeList);
	}

	private string GetOnKeyDownAttribute()
	{
		return "return SearchKeyDown(event, searchAreaUrl);";
	}

	private string GetHyperlinkOnClickAttribute()
	{
		return "javascript:return SubmitSearchRedirect(searchAreaUrl)";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		output.WriteLine("<span id=\"" + ClientID + "\">");
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPList list = SPContext.Current.List;
		string text = "'" + SPHttpUtility.HtmlEncode(contextWeb.Url) + "'";
		string strScopeList = null;
		string text2 = null;
		if (!IsListScope(list, out strScopeList))
		{
			text2 = "selected=\"selected\"";
		}
		bool flag = !IsInResultsPage();
		output.WriteLine("<select id='idSearchScope' name='SearchScope' class='ms-searchbox' " + (flag ? "style='display:none' " : "") + "title=\"" + SPHttpUtility.HtmlEncode(SearchScopeToolTip) + "\">");
		output.WriteLine("<option value=" + text + " " + text2 + "> " + SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "search_Scope_Site", CultureInfo.CurrentUICulture)) + " </option>");
		if (!string.IsNullOrEmpty(strScopeList))
		{
			output.WriteLine("<option value='" + strScopeList + "' selected=\"selected\"> " + SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "search_Scope_List", CultureInfo.CurrentUICulture)) + " </option>");
		}
		output.WriteLine("</select>");
		output.WriteLine("<input type=\"text\" id='idSearchInput' size=\"25\" name='SearchString' maxlength=\"255\" accesskey=\"S\" value=\"" + SearchTextValue + "\" class='ms-searchbox' onkeydown=\"" + GetOnKeyDownAttribute() + "\" onblur=\"CoreInvoke('SearchOnBlur');\" onfocus=\"CoreInvoke('SearchOnFocus');\" title=\"" + SPHttpUtility.HtmlEncode(SearchTextToolTip) + "\" />");
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.WriteLine("<div class=\"ms-searchimage\">");
		}
		else
		{
			output.WriteLine("<div class=\"ms-search-image\">");
		}
		RenderChildren(output);
		output.WriteLine("</div>");
		output.WriteLine("</span>");
	}
}
