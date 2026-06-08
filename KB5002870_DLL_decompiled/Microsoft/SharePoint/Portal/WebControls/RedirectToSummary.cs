using System;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("This class is obsolete.")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RedirectToSummary : Page
{
	private string webUrl = "";

	private string viewCacheKey = "SitesListView";

	private Cache cache = HttpContext.Current.Cache;

	private string m_strRedirectUrl = string.Empty;

	private string strLogMessage = string.Empty;

	public string UrlToredirectTo
	{
		get
		{
			return m_strRedirectUrl;
		}
		set
		{
			m_strRedirectUrl = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected I4, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			webUrl = contextWeb.Url;
			SPList val = null;
			string text = "";
			if (!SiteInfo.HasPermissions((SPRights)1073741824) && cache[viewCacheKey] != null)
			{
				string text2 = (string)cache[viewCacheKey];
				SPUtility.Redirect(text2, (SPRedirectFlags)64, HttpContext.Current);
			}
			if (((SPBaseCollection)contextWeb.Lists).Count > 0)
			{
				contextWeb.Lists.IncludeRootFolder = true;
				foreach (SPList item in (SPBaseCollection)contextWeb.Lists)
				{
					SPList val2 = item;
					if (((int)val2.BaseTemplate).Equals(300))
					{
						if (val2.RootFolder.Url.Equals("Lists/Sites"))
						{
							val = val2;
							break;
						}
						if (val == null)
						{
							val = val2;
						}
					}
				}
				text = GenerateRedirectUrl(val);
				if (string.IsNullOrEmpty(text))
				{
					strLogMessage = "No valid view to redirect to was found in the list : " + val.Title + ". Valid views include Summary.aspx or a default view for the list";
					Exception ex = new Exception(strLogMessage);
					ULS.SendExceptionTag(930115962u, ULSCat.msoulscat_SPS_WebParts, ex, strLogMessage);
					throw new SPException(StringResourceManager.GetString((LocStringId)5836));
				}
				SPUtility.Redirect(text, (SPRedirectFlags)64, HttpContext.Current);
				return;
			}
			strLogMessage = "No list was found in the web : " + contextWeb.Name;
			Exception ex2 = new Exception(strLogMessage);
			ULS.SendExceptionTag(930115961u, ULSCat.msoulscat_SPS_WebParts, ex2, strLogMessage);
			throw new SPException(StringResourceManager.GetString((LocStringId)5836));
		}
		catch (ThreadAbortException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			strLogMessage = "There was an error trying to redirect to either the Summary.aspx page of the default view for the list. Please check the call stack";
			ULS.SendExceptionTag(930116144u, ULSCat.msoulscat_SPS_WebParts, ex4, strLogMessage);
			throw new SPException(StringResourceManager.GetString((LocStringId)5836));
		}
	}

	private string GenerateRedirectUrl(SPList lst)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		string text = lst.RootFolder.Url + "/" + m_strRedirectUrl;
		string text2 = "";
		SPViewCollection views = lst.Views;
		foreach (SPView item in (SPBaseCollection)views)
		{
			SPView val = item;
			if (val.Url.Equals(text))
			{
				text2 = webUrl + "/" + text;
				text2 = AttachUrlParams(text2);
				cache.Insert(viewCacheKey, text2, null, DateTime.Now.AddMinutes(3.0), TimeSpan.Zero);
				return text2;
			}
		}
		if (!lst.DefaultViewUrl.Equals(null))
		{
			text2 = lst.DefaultViewUrl;
			text2 = AttachUrlParams(text2);
			cache.Insert(viewCacheKey, text2, null, DateTime.Now.AddSeconds(2.0), TimeSpan.Zero);
			return text2;
		}
		strLogMessage = "No valid view to redirect to was found in the list : " + lst.Title + ". Valid views include Summary.aspx or a default view for the list";
		Exception ex = new Exception(strLogMessage);
		ULS.SendExceptionTag(930116145u, ULSCat.msoulscat_SPS_WebParts, ex, strLogMessage);
		throw new SPException(StringResourceManager.GetString((LocStringId)5836));
	}

	private string AttachUrlParams(string url)
	{
		CURLBuilder cURLBuilder = new CURLBuilder(url);
		cURLBuilder.CopyAllParams();
		url = cURLBuilder.URL;
		return url;
	}
}
