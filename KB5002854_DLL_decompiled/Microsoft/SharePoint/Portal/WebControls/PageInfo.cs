using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PageInfo
{
	public const string PageInfoCacheKey = "SPS_PageInfo";

	private string m_strAnchorCategoryIdParam;

	private string m_strCategoryIdParam;

	private bool m_fIsCurrentCultureTurkish;

	private PageContext pageContext = PageContext.SitePage;

	private PageType pageType = PageType.Portal;

	private string m_strRequestUrl;

	private string m_strCurrentDocument;

	private string m_strUrlReferer;

	private bool m_fIsInEditMode;

	private bool m_fIsInMultiSelectMode;

	private Guid m_guidCategoryId = Guid.Empty;

	private Guid m_guidListingId = Guid.Empty;

	private Guid m_guidAnchorCategoryId = Guid.Empty;

	private int m_nExpandLevel = 1;

	private bool m_fPreSetBestBet;

	public PageContext PageContext
	{
		get
		{
			return pageContext;
		}
		set
		{
			pageContext = value;
		}
	}

	public PageType PageType
	{
		get
		{
			return pageType;
		}
		set
		{
			pageType = value;
		}
	}

	public string RequestUrl => m_strRequestUrl;

	public string CurrentDocument => m_strCurrentDocument;

	public string UrlReferer
	{
		get
		{
			if (m_strUrlReferer == null)
			{
				m_strUrlReferer = GetUrlReferer();
			}
			return m_strUrlReferer;
		}
	}

	public bool IsInEditMode => m_fIsInEditMode;

	public bool IsInMultiSelectMode => m_fIsInMultiSelectMode;

	public Guid CategoryId
	{
		get
		{
			if (Guid.Empty == m_guidCategoryId)
			{
				m_guidCategoryId = GetEffectiveCategoryId(Guid.Empty);
			}
			return m_guidCategoryId;
		}
	}

	public Guid ListingId => m_guidListingId;

	public Guid AnchorCategoryId => m_guidAnchorCategoryId;

	public int ExpandLevel => m_nExpandLevel;

	public bool PreSetBestBet => m_fPreSetBestBet;

	public Guid GetEffectiveCategoryId(Guid userSetID)
	{
		Guid result = userSetID;
		if (userSetID.Equals(Guid.Empty))
		{
			try
			{
				if (m_strCategoryIdParam != null && m_strCategoryIdParam.Length > 0)
				{
					result = new Guid(m_strCategoryIdParam);
				}
			}
			catch (FormatException)
			{
				result = Guid.Empty;
			}
			if (result.Equals(Guid.Empty))
			{
				try
				{
					if (RequestUrl.EndsWith("/reqacc.aspx?type=web"))
					{
						result = Guid.Empty;
					}
					else
					{
						SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
						if (contextWeb != null)
						{
							result = contextWeb.ID;
						}
					}
				}
				catch
				{
					result = Guid.Empty;
				}
			}
		}
		return result;
	}

	public Guid GetEffectiveAnchorCategoryId(Guid userSetAnchorID)
	{
		Guid result = userSetAnchorID;
		if (userSetAnchorID.Equals(Guid.Empty))
		{
			try
			{
				if (m_strAnchorCategoryIdParam != null && m_strAnchorCategoryIdParam.Length > 0)
				{
					result = new Guid(m_strAnchorCategoryIdParam);
				}
			}
			catch (FormatException)
			{
				result = Guid.Empty;
			}
		}
		return result;
	}

	private PageInfo()
	{
	}

	public static string GetValueIgnoreCase(string strKey, bool fIsCurrentCultureTurkish)
	{
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, strKey);
		if ((value == null || value.Length < 1) && fIsCurrentCultureTurkish)
		{
			return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, strKey.ToLower(CultureInfo.InvariantCulture));
		}
		return value;
	}

	public static Uri GetUrlRefererAsUri()
	{
		string urlReferer = GetUrlReferer();
		if (urlReferer != null && urlReferer.Length > 0)
		{
			try
			{
				return new Uri(urlReferer);
			}
			catch (UriFormatException)
			{
				return null;
			}
		}
		return null;
	}

	public static string GetUrlReferer()
	{
		string text = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Source");
		if (text != null)
		{
			return SPHttpUtility.UrlKeyValueDecode(text);
		}
		try
		{
			text = HttpContext.Current.Request.ServerVariables["HTTP_REFERER"];
		}
		catch (Exception)
		{
		}
		if (text == null || text.Length < 1)
		{
			Uri urlReferrer = HttpContext.Current.Request.UrlReferrer;
			if (!(urlReferrer != null))
			{
				return null;
			}
			text = urlReferrer.AbsoluteUri;
			if (text == null || text.Length < 1)
			{
				return text;
			}
		}
		int num = text.ToLower(CultureInfo.CurrentCulture).IndexOf(".aspx");
		if (num == -1)
		{
			return text;
		}
		string text2 = text.Substring(0, num);
		string text3 = text.Substring(num);
		num = text2.IndexOf('?');
		if (num == -1)
		{
			return text;
		}
		string empty = string.Empty;
		try
		{
			SPWeb val = ServerApplication.CurrentWeb();
			empty = ((!val.IsRootWeb) ? ("/" + val.Name + "/") : "/");
		}
		catch (Exception)
		{
			return text;
		}
		if (empty == null || empty.Length < 1)
		{
			return text;
		}
		Regex regex = new Regex("/[^/]*[?][^/]*/", RegexOptions.ExplicitCapture | RegexOptions.Compiled);
		string text4 = regex.Replace(text2, empty, 1);
		text4 = ((text4.IndexOf('?') == -1) ? (text4 + text3) : "/");
		ULS.SendTraceTag(930116215u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "\r\n\t\t\t\tAn attempt was made to fix an invalid referrer url:\r\n\t\t\t\tInvalid Url: " + text + "\r\n\t\t\t\tFixed Url: " + text4 + "\r\n\t\t\t\t");
		return text4;
	}

	public static PageInfo GetPageInfo()
	{
		HttpContext current = HttpContext.Current;
		if (current.Items["SPS_PageInfo"] is PageInfo result)
		{
			return result;
		}
		PageInfo pageInfo = new PageInfo();
		current.Items["SPS_PageInfo"] = pageInfo;
		pageInfo.m_fIsCurrentCultureTurkish = Thread.CurrentThread.CurrentCulture.LCID == 1055;
		if (pageInfo.PageContext == PageContext.ServerAdminPage)
		{
			pageInfo.m_strRequestUrl = SPAlternateUrl.ContextUri.ToString();
		}
		else
		{
			pageInfo.m_strRequestUrl = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority);
			pageInfo.m_strRequestUrl += SPUtility.OriginalServerRelativeRequestUrl;
		}
		Uri uri = new Uri(pageInfo.m_strRequestUrl);
		string[] segments = uri.Segments;
		pageInfo.m_strCurrentDocument = segments[checked(segments.Length - 1)];
		string valueIgnoreCase = GetValueIgnoreCase("Mode", pageInfo.m_fIsCurrentCultureTurkish);
		if (valueIgnoreCase != null && StringSupport.StringCompareInvariantCulture(valueIgnoreCase, "Edit", ignoreCase: true) == 0)
		{
			pageInfo.m_fIsInEditMode = true;
		}
		pageInfo.m_strCategoryIdParam = GetValueIgnoreCase("CatID", pageInfo.m_fIsCurrentCultureTurkish);
		string valueIgnoreCase2 = GetValueIgnoreCase("LstID", pageInfo.m_fIsCurrentCultureTurkish);
		if (valueIgnoreCase2 != null && valueIgnoreCase2.Length > 0)
		{
			try
			{
				pageInfo.m_guidListingId = new Guid(valueIgnoreCase2);
			}
			catch (FormatException)
			{
				pageInfo.m_guidListingId = Guid.Empty;
			}
		}
		pageInfo.m_strAnchorCategoryIdParam = GetValueIgnoreCase("AnchorID", pageInfo.m_fIsCurrentCultureTurkish);
		pageInfo.m_guidAnchorCategoryId = pageInfo.GetEffectiveAnchorCategoryId(Guid.Empty);
		string valueIgnoreCase3 = GetValueIgnoreCase("MultiSelect", pageInfo.m_fIsCurrentCultureTurkish);
		if (valueIgnoreCase3 != null && valueIgnoreCase3.Length > 0)
		{
			try
			{
				pageInfo.m_fIsInMultiSelectMode = bool.Parse(valueIgnoreCase3);
			}
			catch (FormatException)
			{
				pageInfo.m_fIsInMultiSelectMode = false;
			}
		}
		string valueIgnoreCase4 = GetValueIgnoreCase("ExpandLevel", pageInfo.m_fIsCurrentCultureTurkish);
		if (valueIgnoreCase4 != null && valueIgnoreCase4.Length > 0)
		{
			try
			{
				pageInfo.m_nExpandLevel = int.Parse(valueIgnoreCase4, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				pageInfo.m_nExpandLevel = 1;
			}
			if (pageInfo.m_nExpandLevel > 9)
			{
				pageInfo.m_nExpandLevel = 9;
			}
		}
		string valueIgnoreCase5 = GetValueIgnoreCase("PreSetBestBet", pageInfo.m_fIsCurrentCultureTurkish);
		if (valueIgnoreCase5 != null && valueIgnoreCase5.Length > 0)
		{
			if (valueIgnoreCase5.Equals("1"))
			{
				pageInfo.m_fPreSetBestBet = true;
			}
			else
			{
				pageInfo.m_fPreSetBestBet = false;
			}
		}
		return pageInfo;
	}
}
