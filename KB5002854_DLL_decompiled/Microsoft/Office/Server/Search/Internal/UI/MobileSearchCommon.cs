using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MobileSearchCommon
{
	internal const int MaxLengthKeyword = 70;

	internal const int MaxLengthScope = 60;

	internal const int MaxNumberOfScopes = 50;

	internal const int MaxLengthProperty = 50;

	internal const string PageMobileSearch = "MobileSearch.aspx";

	internal const string PageMobileResults = "MobileResults.aspx";

	internal const string UrlKeyResultType = "rt";

	internal const string ResultTypeAll = "All";

	internal const string ResultTypePowerPoint = "PowerPoint";

	internal const string ResultTypeWord = "Word";

	internal const string ResultTypeExcel = "Excel";

	internal const string ScopeThisSite = "This Site";

	internal const string PropertyContentClass = "ContentClass";

	internal const string PropertyIsDocument = "IsDocument";

	internal const string PropertyFileExtension = "FileExtension";

	internal const string PropertyTitle = "Title";

	internal const string PropertyPath = "Path";

	internal const string PropertyUrl = "Url";

	internal const string PropertyDescription = "Description";

	internal const string PropertyBody = "Body";

	internal const string PropertyUserName = "UserName";

	internal const string PropertyJobTitle = "JobTitle";

	internal const string PropertyOrgNames = "OrgNames";

	internal const string PropertyDepartment = "Department";

	internal const string PropertyOfficeNumber = "OfficeNumber";

	internal const string PropertyWorkEmail = "WorkEmail";

	internal const string PropertyWorkPhone = "WorkPhone";

	internal const string PropertyMobilePhone = "MobilePhone";

	internal const string PropertyPictureURL = "PictureURL";

	internal const string PropertySize = "Size";

	internal const string PropertyWrite = "Write";

	internal const string PropertySiteName = "SiteName";

	internal const string PropertySiteTitle = "SiteTitle";

	internal const string PropertyCollapsingStatus = "CollapsingStatus";

	internal const string PropertyWorkId = "WorkId";

	internal const string PropertyHitHighlightedProperties = "HitHighlightedProperties";

	internal const string PropertyHitHighlightedSummary = "HitHighlightedSummary";

	internal const string PropertyHitHighlightedUrl = "hhurl";

	internal const string ContentClassPeople = "urn:content-class:SPSPeople";

	internal const string ContentClassContactItem = "STS_ListItem_Contacts";

	internal const string ContentClassDocumentItem = "STS_ListItem_DocumentLibrary";

	internal static SearchServiceApplicationProxy GetSearchServiceApplicationProxy()
	{
		return (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
	}

	internal static string GetUrlKeyValue(string strConnector, string strKey, string strValue)
	{
		if (string.IsNullOrEmpty(strConnector))
		{
			throw new ArgumentException("strConnector");
		}
		if (string.IsNullOrEmpty(strKey))
		{
			throw new ArgumentException("strKey");
		}
		string text = strConnector + strKey + "=";
		if (!string.IsNullOrEmpty(strValue))
		{
			text += SPMobileUtility.UrlKeyValueEncode(strValue);
		}
		return text;
	}

	internal static string GetUrlKeyValue(string strConnector, string strKey, int iValue)
	{
		if (string.IsNullOrEmpty(strConnector))
		{
			throw new ArgumentException("strConnector");
		}
		if (string.IsNullOrEmpty(strKey))
		{
			throw new ArgumentException("strKey");
		}
		return strConnector + strKey + "=" + iValue.ToString(CultureInfo.InvariantCulture);
	}

	internal static string GetResultsUrl(string strKeyword)
	{
		return SPHttpUtility.UrlPathEncode(SPMobileUtility.GetApplicationPath() + "MobileResults.aspx", true, true) + GetUrlKeyValue("?", "k", strKeyword);
	}

	internal static string GetUrlKeyValueResultType(string strConnector, string strResultType)
	{
		if (string.IsNullOrEmpty(strResultType) || strResultType.Equals("All"))
		{
			return string.Empty;
		}
		return GetUrlKeyValue(strConnector, "rt", strResultType);
	}

	internal static string GetUrlKeyValueContextualScope(string strConnector, string strContextualScope, string strContextualScopeUrl)
	{
		if (string.IsNullOrEmpty(strContextualScope) || string.IsNullOrEmpty(strContextualScopeUrl))
		{
			return string.Empty;
		}
		return GetUrlKeyValue(strConnector, "cs", strContextualScope) + GetUrlKeyValue("&", "u", strContextualScopeUrl);
	}

	internal static string GetUrlKeyValueScopes(string strConnector, string strScopes)
	{
		if (string.IsNullOrEmpty(strScopes))
		{
			return string.Empty;
		}
		return GetUrlKeyValue(strConnector, "s", strScopes);
	}

	internal static string GetUrlKeyValueStart(string strConnector, int iStart)
	{
		if (1 >= iStart)
		{
			return string.Empty;
		}
		return GetUrlKeyValue(strConnector, "start", iStart);
	}

	internal static string FormatThisSite()
	{
		SPWeb web = SPContext.Current.Web;
		if (web == null)
		{
			return string.Empty;
		}
		return string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.MobileSearch_ScopeThisSite), new object[1] { web.Title });
	}

	internal static bool IsPeopleScope(ScopeInformation scopeInfo)
	{
		bool result = false;
		if (scopeInfo != null && !string.IsNullOrEmpty(scopeInfo.AlternateResultsPage) && scopeInfo.AlternateResultsPage.Equals("peopleresults.aspx", StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	internal static bool IsMySite(SPWeb web)
	{
		bool result = false;
		if (web != null && (web.WebTemplate.Equals("SPSPERS", StringComparison.OrdinalIgnoreCase) || web.WebTemplate.Equals("SPSMSITEHOST", StringComparison.OrdinalIgnoreCase)))
		{
			result = true;
		}
		return result;
	}
}
