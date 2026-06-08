using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{ADFA7B3E-A27C-4288-9B6C-A8EA51BF082D}", SampleUrl = "{apiroot}/sp_serversettings")]
internal static class ServerSettings
{
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static ReadOnlyCollection<AlternateUrl> GetAlternateUrls()
	{
		SPWeb web = SPContext.Current.Web;
		web.CheckPermissions(SPBasePermissions.OpenItems | SPBasePermissions.ViewPages);
		List<AlternateUrl> list = new List<AlternateUrl>();
		if (web.Site.HostHeaderIsSiteName)
		{
			list.Add(new AlternateUrl(web.Url, web.Site.Zone));
		}
		else
		{
			SPAlternateUrlCollection alternateUrls = web.Site.WebApplication.AlternateUrls;
			foreach (SPAlternateUrl item in alternateUrls)
			{
				list.Add(new AlternateUrl(new Uri(item.Uri, web.ServerRelativeUrl), item.UrlZone));
			}
		}
		return list.AsReadOnly();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public static Collection<string> GetBlockedFileExtensions()
	{
		SPSite site = SPContext.Current.Site;
		if (site == null)
		{
			throw new SPException(SPResource.GetString("ContextSiteNotFound"));
		}
		return site.WebApplication.BlockedFileExtensions;
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public static SPLanguage[] GetGlobalInstalledLanguages(int compatibilityLevel)
	{
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(compatibilityLevel);
		SPLanguage[] array = new SPLanguage[globalInstalledLanguages.Count];
		int num = 0;
		foreach (SPLanguage item in globalInstalledLanguages)
		{
			array[num] = item;
			num++;
		}
		return array;
	}

	[ClientCallable]
	public static bool IsSharePointOnline()
	{
		return SPGlobal.IsSPO;
	}
}
