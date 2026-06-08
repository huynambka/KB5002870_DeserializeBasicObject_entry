using System;
using System.Collections.Generic;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json;

namespace Microsoft.FileServices.FileHandlerApi;

internal class DriveAppCache
{
	private Action ScheduleAsyncDriveAppCacheUpdate;

	private IDriveAppDataProvider Provider { get; set; }

	private IDriveAppCacheSettings Settings { get; set; }

	public DriveAppCache(IDriveAppDataProvider provider, IDriveAppCacheSettings settings, Action scheduleAsyncDriveAppCacheUpdate)
	{
		Provider = provider;
		Settings = settings;
		ScheduleAsyncDriveAppCacheUpdate = scheduleAsyncDriveAppCacheUpdate;
	}

	public List<DriveApp> GetDriveApps(bool forceRefresh)
	{
		object cacheStoreWithElevatedPrivileges = Provider.GetCacheStoreWithElevatedPrivileges(provisionIfMissing: true);
		if (cacheStoreWithElevatedPrivileges == null)
		{
			return null;
		}
		string etag = null;
		List<DriveApp> list = null;
		string text = Provider.ReadObject("vti_vroom_fileHandlers", out etag) as string;
		if (!string.IsNullOrEmpty(text))
		{
			list = new List<DriveApp>();
			Office365AddIn[] array = JsonConvert.DeserializeObject<Office365AddIn[]>(text);
			if (array != null)
			{
				Office365AddIn[] array2 = array;
				foreach (Office365AddIn office365AddIn in array2)
				{
					int result = 1;
					if (office365AddIn.Properties["version"] != null && int.TryParse(((object)office365AddIn.Properties["version"]).ToString(), out result) && result != 1 && result != 2)
					{
						SPTracer.Instance.SendTraceTag(22639433u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid version. Skipping the file handler.");
						continue;
					}
					try
					{
						DriveApp item = new DriveApp(office365AddIn.AddInId, office365AddIn.DisplayName, office365AddIn.AppId, result, office365AddIn.Properties);
						list.Add(item);
					}
					catch (JsonReaderException)
					{
						SPTracer.Instance.SendTraceTag(22639434u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid json detected. Ignoring the addin with id : {0}", office365AddIn.AddInId);
					}
				}
			}
		}
		if (forceRefresh || IsCacheStale())
		{
			SPTracer.Instance.SendTraceTag(22639435u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cache is stale. Initiating refresh in the background.");
			RefreshCache();
		}
		return list;
	}

	public bool IsCacheStale()
	{
		string etag = null;
		if (Provider.ReadObject("vti_vroom_lastCheckedDateTime", out etag) is DateTime dateTime && dateTime.ToUniversalTime() + Settings.GetCacheDuration() > DateTime.UtcNow)
		{
			return false;
		}
		return true;
	}

	public void RefreshCache()
	{
		Provider.WriteObject(DateTime.UtcNow, "vti_vroom_lastCheckedDateTime", null);
		ScheduleAsyncDriveAppCacheUpdate();
	}
}
