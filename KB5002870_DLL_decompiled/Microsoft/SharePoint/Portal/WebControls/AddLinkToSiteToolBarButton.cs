using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AddLinkToSiteToolBarButton : ToolBarButton
{
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SPRights permissionMask = (SPRights)2;
		if (!SiteInfo.HasPermissions(permissionMask))
		{
			Visible = false;
		}
		base.OnPreRender(e);
	}

	protected override string GetHrefString()
	{
		string text = "";
		string text2 = SPAlternateUrl.ContextUri.ToString();
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		SPList siteDirectoryList = GetSiteDirectoryList(contextWeb);
		if (siteDirectoryList == null)
		{
			return string.Empty;
		}
		string url = contextWeb.Url;
		string url2 = siteDirectoryList.RootFolder.Url;
		return url + "/" + url2 + "/NewForm.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(text2);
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
