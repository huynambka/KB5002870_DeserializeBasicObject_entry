using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CreateSiteToolBarButton : ToolBarButton
{
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPRights permissionMask = (SPRights)4194304;
		if (!SiteInfo.HasPermissions(permissionMask))
		{
			Visible = false;
		}
		base.OnPreRender(e);
	}

	protected override string GetHrefString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		PortalContext context = PortalApplication.GetContext();
		string text = "";
		bool flag = false;
		Cache cache = HttpContext.Current.Cache;
		string key = "CreateSiteTBBReturnUrlCacheKey";
		bool flag2 = true;
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return "http://www.microsoft.com";
		}
		if (!SiteInfo.HasPermissions((SPRights)1073741824) && cache[key] != null)
		{
			flag2 = false;
		}
		if (flag2)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			string text2 = "";
			string strValue = "";
			if (string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SiteAdminPage, "scsignup.aspx"));
				text = (contextWeb.IsRootWeb ? contextWeb.ServerRelativeUrl : contextWeb.ParentWeb.ServerRelativeUrl);
				strValue = (contextWeb.IsRootWeb ? contextWeb.Title : contextWeb.ParentWeb.Title);
			}
			else
			{
				stringBuilder.Append(text2);
				text = context.SiteUrl;
				if (text2.IndexOf("?") > 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				stringBuilder.Append("&");
			}
			else
			{
				stringBuilder.Append("?");
			}
			stringBuilder.Append("ReturnUrl");
			stringBuilder.Append("=");
			SPList siteDirectoryList = GetSiteDirectoryList(contextWeb);
			if (siteDirectoryList == null)
			{
				return string.Empty;
			}
			string url = contextWeb.Url;
			string url2 = siteDirectoryList.RootFolder.Url;
			string title = siteDirectoryList.Title;
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(url + "/" + url2 + "/NewForm.aspx"));
			AddParam(stringBuilder, "Data", title);
			AddParam(stringBuilder, "PortalName", strValue);
			AddParam(stringBuilder, "PortalUrl", PersonalSpaceGlobal.EnsureTrailingSlash(text));
			cache.Insert(key, stringBuilder.ToString(), null, DateTime.Now.AddMinutes(3.0), TimeSpan.Zero);
			return stringBuilder.ToString();
		}
		return cache[key].ToString();
	}

	private void AddParam(StringBuilder sb, string strKey, string strValue)
	{
		sb.Append("&");
		sb.Append(strKey);
		sb.Append("=");
		sb.Append(SPHttpUtility.UrlKeyValueEncode(strValue));
	}

	private SPList GetSiteDirectoryList(SPWeb currentWeb)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		SPListCollection lists = currentWeb.Lists;
		if (lists == null)
		{
			return null;
		}
		foreach (SPList item in (SPBaseCollection)lists)
		{
			SPList val = item;
			if (val != null)
			{
				int num = (int)val.BaseTemplate;
				if (num == 300)
				{
					return val;
				}
			}
		}
		return null;
	}
}
