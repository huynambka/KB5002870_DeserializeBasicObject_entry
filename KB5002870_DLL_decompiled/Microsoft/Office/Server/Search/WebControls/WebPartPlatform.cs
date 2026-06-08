using System;
using System.Globalization;
using System.Security;
using System.Web;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

internal class WebPartPlatform : ISearchWebPartPlatform
{
	private static ISearchWebPartPlatform s_platform;

	internal static ISearchWebPartPlatform Current
	{
		get
		{
			if (s_platform == null)
			{
				s_platform = new WebPartPlatform();
			}
			return s_platform;
		}
	}

	public string ApplicationName => SearchContext.Current.SearchApplication.ApplicationName;

	public string SiteUrl
	{
		get
		{
			string text = null;
			SPWeb val = null;
			if (SPContext.Current != null)
			{
				val = SPContext.Current.Web;
			}
			if (val != null)
			{
				text = val.Url;
			}
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			if (text.EndsWith("/"))
			{
				return text;
			}
			return text + "/";
		}
	}

	public bool NeedCAS => false;

	public bool HasCustomSecurity => false;

	public NamedPermissionSet FullTrustPermissionSet => null;

	public string SharedImagePathRelativeToSite => "_layouts/images/";

	public CultureInfo SiteCulture => SPContext.Current.Web.Locale;

	private WebPartPlatform()
	{
	}

	public IQueryUIError CreateQueryUIErrorObject()
	{
		return new QueryUIError();
	}

	public IUrlBuilder CreateUrlBuilder(string str)
	{
		return new UrlBuilder(str);
	}

	public string HtmlEncode(string str)
	{
		return SPHttpUtility.HtmlEncode(str);
	}

	public string HtmlAttributeEncode(string str)
	{
		return SPHttpUtility.HtmlEncode(str);
	}

	public string HtmlUrlAttributeEncode(string str)
	{
		return SPHttpUtility.HtmlUrlAttributeEncode(str);
	}

	public string UrlPathEncode(string str)
	{
		return HttpEncodingUtility.UrlPathEncode(str);
	}

	public string UrlKeyValueEncode(string str)
	{
		return SPHttpUtility.UrlKeyValueEncode(str);
	}

	public void DemandPermission()
	{
	}

	public bool CustomSecurityCheck()
	{
		return true;
	}

	public IDisposable BeginSecurityContext()
	{
		return null;
	}

	public string GetLocResourceString(LocStringId lsid)
	{
		return StringResourceManager.GetString(lsid);
	}

	public string GetResourceFileUrl(string str)
	{
		string serverRelativeUrl = SPControl.GetContextWeb(HttpContext.Current).ServerRelativeUrl;
		return serverRelativeUrl + "_layouts/images/" + str;
	}

	public string GetStringByStringId(string str)
	{
		return StringResourceManager.GetStringByStringId(str);
	}
}
