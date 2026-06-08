using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchNotification : WebControl
{
	private bool _searchScopeComputed;

	private ScopeInformation _searchScope;

	private bool _searchCenterAddressComputed;

	private Uri _searchCenterAddress;

	private ScopeInformation SearchScope
	{
		get
		{
			if (!_searchScopeComputed)
			{
				ScopeCache current = ScopeCache.Current;
				if (current != null)
				{
					ScopeDisplayGroupInformation group = null;
					current.TryGetScopeDisplayGroup(SPContext.Current.Site.ID, Microsoft.Office.Server.Search.WebControls.SearchCommon.GetSearchDropDownDisplayGroupName(SPContext.Current.Site), out group);
					if (group != null)
					{
						_searchScope = group.DefaultScope;
					}
				}
				_searchScopeComputed = true;
			}
			return _searchScope;
		}
	}

	private Uri SearchCenterAddress
	{
		get
		{
			if (!_searchCenterAddressComputed)
			{
				object currentSiteCollectionProperty = Microsoft.Office.Server.Search.WebControls.SearchCommon.GetCurrentSiteCollectionProperty("SRCH_ENH_FTR_URL");
				if (currentSiteCollectionProperty is string && !string.IsNullOrEmpty(currentSiteCollectionProperty.ToString()))
				{
					string leftPart = new Uri(SPContext.Current.Web.Url).GetLeftPart(UriPartial.Authority);
					if (!Uri.TryCreate(new Uri(leftPart), currentSiteCollectionProperty.ToString(), out _searchCenterAddress))
					{
						_searchCenterAddress = null;
					}
				}
				_searchCenterAddressComputed = true;
			}
			return _searchCenterAddress;
		}
	}

	public SearchNotification()
		: base(HtmlTextWriterTag.Div)
	{
		CssClass = "ms-osssearch-NotificationDiv";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter output)
	{
		try
		{
			if (EnsureConditionsToRender())
			{
				string value = string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchNotification_Message), new object[1] { BuildLink() });
				output.Write(value);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718973494u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in SearchNotification::RenderContents: " + ex.GetType());
		}
	}

	private bool EnsureConditionsToRender()
	{
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Site != null && HasValidQuery() && null != SearchCenterAddress)
		{
			return null != SearchScope;
		}
		return false;
	}

	private string BuildLink()
	{
		string scopeDisplayName = SearchCommon.GetScopeDisplayName(SearchScope);
		string s = string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchNotification_Tooltip), new object[1] { scopeDisplayName });
		return string.Format(CultureInfo.CurrentCulture, "<a href=\"{0}\" class=\"{1}\" title = \"{2}\">{3}</a>", ComputeLinkAddress(), "ms-searchNotification", HttpUtility.HtmlAttributeEncode(s), HttpUtility.HtmlEncode(scopeDisplayName));
	}

	private string ComputeLinkAddress()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		if (!string.IsNullOrEmpty(SearchScope.AlternateResultsPage))
		{
			stringBuilder.Append(SearchScope.AlternateResultsPage);
			if (Uri.TryCreate(SearchScope.AlternateResultsPage, UriKind.RelativeOrAbsolute, out var result) && result.IsAbsoluteUri)
			{
				flag = true;
			}
		}
		else
		{
			stringBuilder.Append("results.aspx");
		}
		stringBuilder.Append("?");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("k"));
		stringBuilder.Append("=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(GetQuery()));
		stringBuilder.Append("&");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("s"));
		stringBuilder.Append("=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SearchScope.Name));
		if (flag)
		{
			return stringBuilder.ToString();
		}
		return StringUtils.ConcatUrls(SearchCenterAddress.ToString(), stringBuilder.ToString());
	}

	private string GetQuery()
	{
		return Page.Request.QueryString["k"];
	}

	private bool HasValidQuery()
	{
		return !string.IsNullOrEmpty(GetQuery());
	}
}
