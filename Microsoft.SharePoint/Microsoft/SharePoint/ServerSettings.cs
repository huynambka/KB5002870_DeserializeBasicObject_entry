using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011F0 RID: 4592
	[ClientCallableType(ServerTypeId = "{ADFA7B3E-A27C-4288-9B6C-A8EA51BF082D}", SampleUrl = "{apiroot}/sp_serversettings")]
	internal static class ServerSettings
	{
		// Token: 0x0600B718 RID: 46872 RVA: 0x00497FDC File Offset: 0x004961DC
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
				foreach (SPAlternateUrl spalternateUrl in alternateUrls)
				{
					list.Add(new AlternateUrl(new Uri(spalternateUrl.Uri, web.ServerRelativeUrl), spalternateUrl.UrlZone));
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x0600B719 RID: 46873 RVA: 0x004980A4 File Offset: 0x004962A4
		[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		public static Collection<string> GetBlockedFileExtensions()
		{
			SPSite site = SPContext.Current.Site;
			if (site == null)
			{
				throw new SPException(SPResource.GetString("ContextSiteNotFound", new object[0]));
			}
			return site.WebApplication.BlockedFileExtensions;
		}

		// Token: 0x0600B71A RID: 46874 RVA: 0x004980E0 File Offset: 0x004962E0
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public static SPLanguage[] GetGlobalInstalledLanguages(int compatibilityLevel)
		{
			SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(compatibilityLevel);
			SPLanguage[] array = new SPLanguage[globalInstalledLanguages.Count];
			int num = 0;
			foreach (object obj in globalInstalledLanguages)
			{
				SPLanguage splanguage = (SPLanguage)obj;
				array[num] = splanguage;
				num++;
			}
			return array;
		}

		// Token: 0x0600B71B RID: 46875 RVA: 0x00498154 File Offset: 0x00496354
		[ClientCallable]
		public static bool IsSharePointOnline()
		{
			return SPGlobal.IsSPO;
		}
	}
}
