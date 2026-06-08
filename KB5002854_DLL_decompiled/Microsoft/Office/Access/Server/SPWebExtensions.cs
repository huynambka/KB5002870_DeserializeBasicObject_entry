using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal static class SPWebExtensions
{
	internal static SPList GetBindableList(this SPWeb web, string name)
	{
		if (string.Equals(name, "UserInfo", StringComparison.Ordinal) || string.Equals(name, web.SiteUserInfoList.Title, StringComparison.Ordinal))
		{
			return web.SiteUserInfoList;
		}
		return web.Lists[name];
	}

	internal static SPList GetBindableList(this SPWeb web, Guid guid)
	{
		if (guid == web.SiteUserInfoList.ID)
		{
			return web.SiteUserInfoList;
		}
		return web.Lists[guid];
	}

	internal static int GetAccessDataLCID(this SPWeb web)
	{
		SPContext context = SPContext.GetContext(web);
		return (int)context.RegionalSettings.LocaleId;
	}
}
