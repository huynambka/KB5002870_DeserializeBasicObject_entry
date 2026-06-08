using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class Store
{
	internal static SPListCollection GetListCollection(SPWeb web)
	{
		return web.Lists;
	}

	internal static SPWeb GetParentWeb(SPWeb web)
	{
		return web.ParentWeb;
	}

	internal static SPList GetListIfExists(SPListCollection lists, string listName)
	{
		SPList result = null;
		try
		{
			result = lists[listName];
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

	internal static SPList GetListByUrl(SPWeb web, string listUrlName)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		CommonUtilities.ConfirmNotNullOrEmpty(listUrlName, "listUrlName");
		string text = CommonUtilities.ConcatUrls(web.Url, listUrlName);
		return web.GetList(text);
	}

	internal static SPWebService GetAdminWssService()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		return (SPWebService)((SPPersistedObject)local).Parent;
	}

	internal static SPSite GetAdminSite()
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		SPSiteCollection sites = ((SPWebApplication)local).Sites;
		return sites[0];
	}

	internal static SPWeb GetAdminRootWeb()
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		SPSiteCollection sites = ((SPWebApplication)local).Sites;
		return sites[0].RootWeb;
	}

	internal static bool IsAdminRootWeb(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		if (web.IsRootWeb)
		{
			SPSite adminSite = GetAdminSite();
			try
			{
				SPWeb rootWeb = adminSite.RootWeb;
				return web.ID == rootWeb.ID;
			}
			finally
			{
				((IDisposable)adminSite)?.Dispose();
			}
		}
		return false;
	}

	internal static SPWeb GetRootWeb(SPWeb web)
	{
		if (web.IsRootWeb)
		{
			return web;
		}
		return web.Site.RootWeb;
	}

	internal static bool GetBooleanFromWssBooleanFieldValue(object fieldValue)
	{
		if (fieldValue == null)
		{
			return false;
		}
		int num = int.Parse(fieldValue.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture);
		return num != 0;
	}

	internal static object GetWssBooleanFieldValueFromBoolean(bool boolValue)
	{
		int num = (boolValue ? 1 : 0);
		return num;
	}
}
