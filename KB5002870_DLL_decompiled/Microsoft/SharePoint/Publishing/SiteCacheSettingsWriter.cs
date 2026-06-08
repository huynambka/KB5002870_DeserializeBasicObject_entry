using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteCacheSettingsWriter : SiteCacheSettings
{
	private SPSite currentSite;

	private Hashtable properties;

	private bool updateWebApp;

	public new bool CreateCachePerRequest
	{
		get
		{
			return base.CreateCachePerRequest;
		}
		set
		{
			SetBooleanProperty("CreateCachePerRequest", value);
		}
	}

	public new bool EnableCache
	{
		get
		{
			return base.EnableCache;
		}
		set
		{
			SetBooleanProperty("EnableCache", value);
		}
	}

	public new bool CbqFlushOnSiteChange
	{
		get
		{
			return base.CbqFlushOnSiteChange;
		}
		set
		{
			SetBooleanProperty("CBQFlushOnSiteChange", value);
		}
	}

	public new bool CbqFlushOnTimeChange
	{
		get
		{
			return base.CbqFlushOnTimeChange;
		}
		set
		{
			SetBooleanProperty("CBQFlushOnTimeChange", value);
		}
	}

	public new int CbqMultiplier
	{
		get
		{
			return base.CbqMultiplier;
		}
		set
		{
			if (value < 1)
			{
				value = 1;
			}
			SetIntProperty("CBQMultiplier", value);
		}
	}

	public new int CbqTimeToLive
	{
		get
		{
			return base.CbqTimeToLive;
		}
		set
		{
			if (value < 1)
			{
				value = 1;
			}
			SetIntProperty("CBQTimeToLive", value);
		}
	}

	public new bool EnableDebuggingOutput
	{
		get
		{
			return base.EnableDebuggingOutput;
		}
		set
		{
			SetBooleanProperty("EnableDebuggingOutput", value);
		}
	}

	public new bool AllowPublishingWebPageOverrides
	{
		get
		{
			return base.AllowPublishingWebPageOverrides;
		}
		set
		{
			SetBooleanProperty("AllowAreaPageOverrides", value);
		}
	}

	public new bool AllowLayoutPageOverrides
	{
		get
		{
			return base.AllowLayoutPageOverrides;
		}
		set
		{
			SetBooleanProperty("AllowLayoutPageOverrides", value);
		}
	}

	public new int ObjectCacheSize
	{
		get
		{
			return base.ObjectCacheSize;
		}
		set
		{
			if (value < 1)
			{
				value = 1;
			}
			SetIntProperty("MaxObjectCacheSize", value);
		}
	}

	internal new int FarmCacheFlushCount
	{
		get
		{
			return base.FarmCacheFlushCount;
		}
		private set
		{
			SetIntProperty("ObjectCacheFlushCount", value);
		}
	}

	internal new int FarmBlobCacheFlushCount
	{
		get
		{
			return base.FarmBlobCacheFlushCount;
		}
		private set
		{
			SetIntProperty("blobcacheflushcount", value);
		}
	}

	internal new bool IsImportInProgress
	{
		get
		{
			return base.IsImportInProgress;
		}
		private set
		{
			SetBooleanProperty("IsImportInProgress", value);
		}
	}

	internal new long LastImportStatusUpdateTicks
	{
		get
		{
			return base.LastImportStatusUpdateTicks;
		}
		private set
		{
			SetLongProperty("LastImportStatusUpdateTicks", value);
		}
	}

	public SiteCacheSettingsWriter(SPSite site)
		: base(site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		CommonUtilities.ConfirmNotNull(site.RootWeb, "site.RootWeb");
		currentSite = site;
		properties = site.RootWeb.AllProperties;
	}

	public void Update()
	{
		//IL_007a: Expected O, but got Unknown
		currentSite.RootWeb.Update();
		if (updateWebApp)
		{
			((SPPersistedObject)currentSite.WebApplication).Update();
		}
		try
		{
			if (currentSite.RootWeb.AllProperties["__CacheProfileListId"] is string g)
			{
				SPList list = currentSite.RootWeb.Lists[new Guid(g)];
				SPListItem anyListItemInList = ContentIterator.GetAnyListItemInList(list);
				if (anyListItemInList != null)
				{
					((SPItem)anyListItemInList).Update();
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode != -2130575322)
			{
				throw;
			}
		}
		catch (ArgumentException)
		{
		}
	}

	public void SetAnonymousPageCacheProfileId(SPSite site, int value)
	{
		string text = null;
		if (value == -1)
		{
			text = "";
		}
		else
		{
			ICacheProfile cacheProfile = CacheProfileFactory.GetCacheProfile(site, value);
			if (cacheProfile != null)
			{
				text = cacheProfile.Url;
			}
		}
		if (text != null)
		{
			SetStringProperty("AnonymousPageCacheProfileUrl", text);
			return;
		}
		throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidCacheProfileId", value));
	}

	public void SetAuthenticatedPageCacheProfileId(SPSite site, int value)
	{
		string text = null;
		if (value == -1)
		{
			text = "";
		}
		else
		{
			ICacheProfile cacheProfile = CacheProfileFactory.GetCacheProfile(site, value);
			if (cacheProfile != null)
			{
				text = cacheProfile.Url;
			}
		}
		if (text != null)
		{
			SetStringProperty("AuthenticatedPageCacheProfileUrl", text);
			return;
		}
		throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidCacheProfileId", value));
	}

	public void SetFarmCacheFlushFlag()
	{
		int intProperty = GetIntProperty("ObjectCacheFlushCount", 0);
		SetIntProperty("ObjectCacheFlushCount", checked(intProperty + 1));
	}

	public void SetFarmBlobCacheFlushFlag()
	{
		string s = "0";
		if (((SPPersistedObject)currentSite.WebApplication).Properties.ContainsKey("blobcacheflushcount"))
		{
			s = ((SPPersistedObject)currentSite.WebApplication).Properties["blobcacheflushcount"] as string;
		}
		int num = int.Parse(s, CultureInfo.InvariantCulture);
		num = checked(num + 1);
		((SPPersistedObject)currentSite.WebApplication).Properties["blobcacheflushcount"] = num.ToString(CultureInfo.InvariantCulture);
		updateWebApp = true;
	}

	public void SetIsImportInProgress(bool value)
	{
		SetBooleanProperty("IsImportInProgress", value);
	}

	public void SetLastImportStatusUpdateTicks(long value)
	{
		SetLongProperty("LastImportStatusUpdateTicks", value);
	}

	private int GetIntProperty(string propName, int defaultValue)
	{
		return CommonUtilities.GetIntProperty(properties, propName, defaultValue);
	}

	private void SetIntProperty(string propName, int currentValue)
	{
		CommonUtilities.SetIntProperty(properties, propName, currentValue);
	}

	private void SetStringProperty(string propName, string currentValue)
	{
		CommonUtilities.SetStringProperty(properties, propName, currentValue);
	}

	private void SetLongProperty(string propName, long currentValue)
	{
		CommonUtilities.SetLongProperty(properties, propName, currentValue);
	}

	private void SetBooleanProperty(string propName, bool currentValue)
	{
		CommonUtilities.SetBooleanProperty(properties, propName, currentValue);
	}

	public static void UpdateCacheSettingsDuringImport(string importSiteUrl, bool isImportInProgress)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(importSiteUrl);
		try
		{
			SiteCacheSettingsWriter siteCacheSettingsWriter = new SiteCacheSettingsWriter(val);
			siteCacheSettingsWriter.SetIsImportInProgress(isImportInProgress);
			long num = (isImportInProgress ? DateTime.UtcNow.Ticks : 0);
			siteCacheSettingsWriter.SetLastImportStatusUpdateTicks(num);
			siteCacheSettingsWriter.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static SavedCacheSettings SaveCacheSettingsBeforeImport(string importSiteUrl)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(importSiteUrl);
		try
		{
			ULS.SendTraceTag(959931705u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Saving CachingSettings for SiteUrl '{0}'", importSiteUrl);
			SiteCacheSettingsWriter siteCacheSettingsWriter = new SiteCacheSettingsWriter(val);
			SavedCacheSettings result = new SavedCacheSettings
			{
				enableDebuggingOutput = siteCacheSettingsWriter.EnableDebuggingOutput,
				objectCacheSize = siteCacheSettingsWriter.ObjectCacheSize,
				createCachePerRequest = siteCacheSettingsWriter.CreateCachePerRequest,
				farmBlobCacheFlushCount = siteCacheSettingsWriter.FarmBlobCacheFlushCount,
				farmCacheFlushCount = siteCacheSettingsWriter.FarmCacheFlushCount,
				isImportInProgress = siteCacheSettingsWriter.IsImportInProgress,
				lastImportStatusUpdateTicks = siteCacheSettingsWriter.LastImportStatusUpdateTicks,
				cbqFlushOnSiteChange = siteCacheSettingsWriter.CbqFlushOnSiteChange,
				cbqFlushOnTimeChange = siteCacheSettingsWriter.CbqFlushOnTimeChange,
				cbqTimeToLive = siteCacheSettingsWriter.CbqTimeToLive,
				cbqMultiplier = siteCacheSettingsWriter.CbqMultiplier
			};
			ULS.SendTraceTag(959931745u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Saved CachingSettings for SiteUrl '{0}'", importSiteUrl);
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void RestoreCacheSettingsOnImport(string importSiteUrl, SavedCacheSettings savedCacheSettings)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(importSiteUrl);
		try
		{
			ULS.SendTraceTag(959931746u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Restoring CachingSettings for SiteUrl '{0}'", importSiteUrl);
			SiteCacheSettingsWriter siteCacheSettingsWriter = new SiteCacheSettingsWriter(val);
			siteCacheSettingsWriter.EnableDebuggingOutput = savedCacheSettings.enableDebuggingOutput;
			siteCacheSettingsWriter.ObjectCacheSize = savedCacheSettings.objectCacheSize;
			siteCacheSettingsWriter.CreateCachePerRequest = savedCacheSettings.createCachePerRequest;
			siteCacheSettingsWriter.FarmBlobCacheFlushCount = savedCacheSettings.farmBlobCacheFlushCount;
			siteCacheSettingsWriter.FarmCacheFlushCount = savedCacheSettings.farmCacheFlushCount;
			siteCacheSettingsWriter.IsImportInProgress = savedCacheSettings.isImportInProgress;
			siteCacheSettingsWriter.LastImportStatusUpdateTicks = savedCacheSettings.lastImportStatusUpdateTicks;
			siteCacheSettingsWriter.CbqFlushOnSiteChange = savedCacheSettings.cbqFlushOnSiteChange;
			siteCacheSettingsWriter.CbqFlushOnTimeChange = savedCacheSettings.cbqFlushOnTimeChange;
			siteCacheSettingsWriter.CbqTimeToLive = savedCacheSettings.cbqTimeToLive;
			siteCacheSettingsWriter.CbqMultiplier = savedCacheSettings.cbqMultiplier;
			siteCacheSettingsWriter.Update();
			ULS.SendTraceTag(959931747u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Restored CachingSettings for SiteUrl '{0}'", importSiteUrl);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
