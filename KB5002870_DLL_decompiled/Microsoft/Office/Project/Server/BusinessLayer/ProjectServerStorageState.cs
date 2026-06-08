using System;
using System.Globalization;
using System.Runtime.Caching;
using System.Web;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class ProjectServerStorageState
{
	private static Func<bool> _isProjectServerLicenseValid = IsProjectServerLicenseValid;

	public static bool GetReadOnlyMode(Guid siteId, Func<WebAdminDataSet> getAdminDataSet, Func<bool> getSiteMaintenanceMode)
	{
		return GetReadOnlyMode(siteId, () => new ReadOnlyServerSettings(getAdminDataSet()), getSiteMaintenanceMode);
	}

	public static bool GetReadOnlyMode(Guid siteId, Func<ReadOnlyServerSettings> getReadOnlyServerSettings, Func<bool> getSiteMaintenanceMode)
	{
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("ProjectServerStorageState.GetReadOnlyMode");
		try
		{
			if (!_isProjectServerLicenseValid())
			{
				return true;
			}
			SPMonitoredScope val2 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("ProjectServerStorageState.GetReadOnlyMode.GetLogicalReadOnly");
			try
			{
				if (GetLogicalReadOnly(siteId, getReadOnlyServerSettings))
				{
					return true;
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SPMonitoredScope val3 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("ProjectServerStorageState.GetReadOnlyMode.GetMaintenanceMode");
			try
			{
				bool? cachedMaintenanceMode = GetCachedMaintenanceMode(siteId);
				if (!cachedMaintenanceMode.HasValue)
				{
					bool flag = getSiteMaintenanceMode();
					CacheMaintenanceMode(siteId, flag);
					if (flag)
					{
						return true;
					}
				}
				else if (cachedMaintenanceMode.Value)
				{
					return true;
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return false;
	}

	internal static bool GetLogicalReadOnly(Guid siteId, Func<ReadOnlyServerSettings> getReadOnlyServerSettings)
	{
		ReadOnlyServerSettings readOnlyServerSettings = getReadOnlyServerSettings();
		if (readOnlyServerSettings != null && readOnlyServerSettings.HasData())
		{
			bool flag = false;
			if (SPFarm.IsSPO)
			{
				flag = !readOnlyServerSettings.IsNull("WADMIN_OVER_QUOTA") && readOnlyServerSettings.GetValue<bool>("WADMIN_OVER_QUOTA");
			}
			if (ProjectInstanceDataUtil.ShouldUseSuspendedLicenseFeature())
			{
				if ((!readOnlyServerSettings.IsNull("WADMIN_LOGICAL_READONLY") && readOnlyServerSettings.GetValue<bool>("WADMIN_LOGICAL_READONLY")) || flag || (!readOnlyServerSettings.IsNull("WADMIN_IS_LICENSE_SUSPENDED") && readOnlyServerSettings.GetValue<bool>("WADMIN_IS_LICENSE_SUSPENDED")))
				{
					return true;
				}
			}
			else if ((!readOnlyServerSettings.IsNull("WADMIN_LOGICAL_READONLY") && readOnlyServerSettings.GetValue<bool>("WADMIN_LOGICAL_READONLY")) || flag)
			{
				return true;
			}
		}
		return false;
	}

	internal static void SetLicenseValidationDelegateForUnitTest(Func<bool> isProjectServerLicenseValid)
	{
		_isProjectServerLicenseValid = isProjectServerLicenseValid;
	}

	private static string GetMaintenanceModeCacheKey(Guid siteId)
	{
		return "PWAMAINT-" + siteId.ToString();
	}

	private static void CacheMaintenanceMode(Guid siteId, bool maintenanceMode)
	{
		string maintenanceModeCacheKey = GetMaintenanceModeCacheKey(siteId);
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			current.Items[maintenanceModeCacheKey] = maintenanceMode;
			return;
		}
		MemoryCache memoryCache = PSMemoryCache.Default;
		CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
		cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(1.0);
		memoryCache.Set(maintenanceModeCacheKey, maintenanceMode, cacheItemPolicy);
	}

	private static bool? GetCachedMaintenanceMode(Guid siteId)
	{
		string maintenanceModeCacheKey = GetMaintenanceModeCacheKey(siteId);
		object obj = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			if (current.Items.Contains(maintenanceModeCacheKey))
			{
				obj = current.Items[maintenanceModeCacheKey];
			}
		}
		else
		{
			MemoryCache memoryCache = PSMemoryCache.Default;
			obj = memoryCache.Get(maintenanceModeCacheKey);
		}
		if (obj != null)
		{
			return (bool)obj;
		}
		return null;
	}

	public static SPObjectStatus GetProjectServerDatabaseStatus(IPlatformContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return GetProjectServerDatabaseStatus(context, isRetry: false);
	}

	private static SPObjectStatus GetProjectServerDatabaseStatus(IPlatformContext context, bool isRetry)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ProjectInstance projectInstance = context.GetProjectInstance();
		IProjectDataStorage projectDataStorage = null;
		if (projectInstance != null)
		{
			projectDataStorage = projectInstance.ProjectServiceDatabase;
		}
		if (projectDataStorage != null)
		{
			SPDatabase sPDatabase = projectDataStorage.SPDatabase;
			if ((SPPersistedObject)(object)sPDatabase != (SPPersistedObject)null)
			{
				if ((int)((SPPersistedObject)sPDatabase).Status != 5)
				{
					return ((SPPersistedObject)sPDatabase).Status;
				}
				MemoryCache memoryCache = PSMemoryCache.Default;
				string text = "DBSTATUS-" + ((SPPersistedObject)sPDatabase).Id.ToString("D", CultureInfo.InvariantCulture);
				if (!memoryCache.Contains(text))
				{
					((SPPersistedObject)sPDatabase).Uncache();
					SPPersistedObject obj = SPFarm.Local.GetObject(((SPPersistedObject)sPDatabase).Id);
					SPDatabase val = (SPDatabase)(object)((obj is SPDatabase) ? obj : null);
					if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
					{
						if (!isRetry)
						{
							context.RefreshSiteAndDBCache();
							return GetProjectServerDatabaseStatus(context, isRetry: true);
						}
						ULS.SendTraceTag(7197642u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Unexpected, "Unable to get the refreshed database associated with IPlatformContext - regarding as Offline.");
						return (SPObjectStatus)2;
					}
					if (((SPPersistedObject)sPDatabase).Status != ((SPPersistedObject)val).Status)
					{
						ULS.SendTraceTag(4046880u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, "ProjectDatabase object was stale and refreshed.");
					}
					else
					{
						ULS.SendTraceTag(4046881u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "ProjectDatabase object is refreshed.");
					}
					CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
					cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(2.0);
					memoryCache.Add(text, text, cacheItemPolicy);
					return ((SPPersistedObject)val).Status;
				}
				return ((SPPersistedObject)sPDatabase).Status;
			}
		}
		ULS.SendTraceTag(3486797u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Unexpected, "Unable to get the database (either Project or Content) associated with IPlatformContext - regarding as Offline.");
		return (SPObjectStatus)2;
	}

	private static bool IsProjectServerLicenseValid()
	{
		return ProjectServerLicenseManager.IsLicenseValid;
	}
}
