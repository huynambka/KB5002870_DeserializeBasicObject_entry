using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class MobileCache : ThreadSafeCache<string, object>, IMobileCache, ICacheAble
{
	private const string MobileChannelsListDoesNotExist = "MobileChannelsListDoesNotExist";

	private const string MobileChannelsListAllItems = "MobileChannelsListAllItems";

	private const string NoMobileMappingKeyTemplate = "__NoMobileMapping{0}";

	private CacheManager parent;

	private string mobileChannelsListIdAsString;

	private int estimatedSizeOfCachedDeviceChannels;

	private Dictionary<string, int> estimatedSizeOfCachedMappings = new Dictionary<string, int>();

	private Dictionary<string, string> webIdToMasterPageGalleryIdDictionary;

	private static object populatingCachedMobileChannelsLockObject = new object();

	private static object populatingCachedMappingsLockObject = new object();

	public CachedMobileChannelBase[] ActiveMobileChannels
	{
		get
		{
			object value = null;
			if (mobileChannelsListIdAsString == null || !TryGetValue(mobileChannelsListIdAsString, out value))
			{
				PopulateCachedMobileChannels();
				if (mobileChannelsListIdAsString != null)
				{
					TryGetValue(mobileChannelsListIdAsString, out value);
				}
			}
			return value as CachedMobileChannelBase[];
		}
	}

	public Dictionary<string, CachedMobileChannelBase> AllMobileChannels
	{
		get
		{
			object value = null;
			if (mobileChannelsListIdAsString == null || !TryGetValue("MobileChannelsListAllItems", out value))
			{
				PopulateCachedMobileChannels();
				if (mobileChannelsListIdAsString != null)
				{
					TryGetValue("MobileChannelsListAllItems", out value);
				}
			}
			return value as Dictionary<string, CachedMobileChannelBase>;
		}
	}

	internal MobileCache(CacheManager parent)
	{
		this.parent = parent;
		mobileChannelsListIdAsString = null;
		estimatedSizeOfCachedDeviceChannels = 0;
		CacheManager.AdjustEstimatedCacheSize(350L);
	}

	internal void FlushCachedMobileChannels(Guid listGuid)
	{
		string text = listGuid.ToString();
		if (text == mobileChannelsListIdAsString)
		{
			RemoveKey(text);
			RemoveKey("MobileChannelsListAllItems");
			mobileChannelsListIdAsString = null;
			CacheManager.AdjustEstimatedCacheSize(checked(-estimatedSizeOfCachedDeviceChannels));
			estimatedSizeOfCachedDeviceChannels = 0;
			ULS.SendTraceTag(6369732u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Device channels list cache is flushed.");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal void FlushCachedMobileChannels(SPChangeList list)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (ContainsKey("MobileChannelsListDoesNotExist") && (int)((SPChange)list).ChangeType == 1)
		{
			RemoveKey("MobileChannelsListDoesNotExist");
		}
		FlushCachedMobileChannels(list.Id);
	}

	private void PopulateCachedMobileChannels()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		lock (populatingCachedMobileChannelsLockObject)
		{
			if (ContainsKey("MobileChannelsListAllItems") || ContainsKey("MobileChannelsListDoesNotExist"))
			{
				return;
			}
			SPMonitoredScope val = new SPMonitoredScope("PublishingMobile: Cache device channels.", 50u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(1) });
			try
			{
				SPList mobileChannelsListAsSuperUser = Microsoft.SharePoint.Publishing.Mobile.Utilities.GetMobileChannelsListAsSuperUser(parent);
				if (mobileChannelsListAsSuperUser != null)
				{
					IEnumerable<DeviceChannel> enumerable = from mobileChannel in new DeviceChannelCollection(mobileChannelsListAsSuperUser).Values
						orderby mobileChannel.Priority descending, mobileChannel.CreatedDate
						select mobileChannel;
					Dictionary<string, CachedMobileChannelBase> dictionary = new Dictionary<string, CachedMobileChannelBase>();
					List<CachedMobileChannelBase> list = new List<CachedMobileChannelBase>();
					foreach (DeviceChannel item in enumerable)
					{
						CachedMobileChannelBase cachedMobileChannelBase = new CachedMobileChannelBase(item);
						dictionary.Add(item.Alias.ToUpperInvariant(), cachedMobileChannelBase);
						if (item.IsActive)
						{
							list.Add(cachedMobileChannelBase);
						}
					}
					CachedMobileChannelBase[] array = list.ToArray();
					mobileChannelsListIdAsString = mobileChannelsListAsSuperUser.ID.ToString();
					this[mobileChannelsListIdAsString] = array;
					this["MobileChannelsListAllItems"] = dictionary;
					AdjustEstimatedCachedDeviceChannelsSize();
					ULS.SendTraceTag(6369733u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Device channels list cache is populated with {0} elements.", array.Length);
				}
				else
				{
					this["MobileChannelsListDoesNotExist"] = string.Empty;
					string text = string.Empty;
					if (parent != null && parent.SiteUrl != null)
					{
						text = parent.SiteUrl;
					}
					ULS.SendTraceTag(6369734u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "The device channels list wasn't found on site '{0}'. Its absence is cached.", text);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private void AdjustEstimatedCachedDeviceChannelsSize()
	{
		estimatedSizeOfCachedDeviceChannels = 0;
		checked
		{
			estimatedSizeOfCachedDeviceChannels += 35 + CachedObjectUtils.EstimateSize(mobileChannelsListIdAsString);
			int num = 50;
			Dictionary<string, CachedMobileChannelBase> allMobileChannels = AllMobileChannels;
			foreach (string key in allMobileChannels.Keys)
			{
				num += 30 + CachedObjectUtils.EstimateSize(key) + allMobileChannels[key].EstimateSize();
			}
			estimatedSizeOfCachedDeviceChannels = 35 + CachedObjectUtils.EstimateSize("MobileChannelsListAllItems") + num;
			CacheManager.AdjustEstimatedCacheSize(estimatedSizeOfCachedDeviceChannels);
		}
	}

	private void RemoveKeyForWebAndAdjustEstimatedCacheSize(string webId)
	{
		RemoveKey(webId);
		if (estimatedSizeOfCachedMappings.ContainsKey(webId))
		{
			int num = estimatedSizeOfCachedMappings[webId];
			estimatedSizeOfCachedMappings.Remove(webId);
			CacheManager.AdjustEstimatedCacheSize(checked(-num));
		}
	}

	internal void FlushCachedMappingsFile(SPChangeWeb changeWeb)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)((SPChange)changeWeb).ChangeType == 3)
		{
			string text = changeWeb.Id.ToString();
			if (ContainsKey(text))
			{
				RemoveKeyForWebAndAdjustEstimatedCacheSize(text);
				ULS.SendTraceTag(6369735u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Mappings file cache for web {0} is flushed.", changeWeb.Id);
			}
		}
	}

	internal void FlushCachedMappingsFile(SPChangeItem changeItem)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Invalid comparison between Unknown and I4
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Invalid comparison between Unknown and I4
		string text = changeItem.WebId.ToString();
		string value = null;
		if (changeItem.WebId == parent.RootWebId)
		{
			value = parent.MasterPageGalleryListId.ToString();
		}
		else
		{
			if (webIdToMasterPageGalleryIdDictionary == null)
			{
				webIdToMasterPageGalleryIdDictionary = new Dictionary<string, string>();
			}
			if (!webIdToMasterPageGalleryIdDictionary.TryGetValue(text, out value))
			{
				try
				{
					SPWeb val = parent.ObjectFactory.OpenWebFromSuperUserSite(changeItem.WebId);
					if (val != null)
					{
						value = val.GetCatalog((SPListTemplateType)116).ID.ToString();
					}
					if (value != null)
					{
						webIdToMasterPageGalleryIdDictionary[text] = value;
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(6369736u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Could not find web {0}, most likely it has been deleted by the user", text);
				}
			}
		}
		if ((int)((SPChange)changeItem).ChangeType == 2 || (int)((SPChange)changeItem).ChangeType == 3)
		{
			if (value != null)
			{
				if (string.CompareOrdinal(changeItem.AfterListId.ToString(), value) == 0)
				{
					RemoveKeyForWebAndAdjustEstimatedCacheSize(text);
					ULS.SendTraceTag(6369737u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Mappings file cache for web {0} is flushed.", text);
				}
			}
			else
			{
				RemoveKeyForWebAndAdjustEstimatedCacheSize(text);
				ULS.SendTraceTag(6369738u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Mappings file cache for web {0} is flushed.", text);
			}
		}
		else
		{
			if ((int)((SPChange)changeItem).ChangeType != 1 || !TryGetValue(text, out var value2) || value2 != null)
			{
				return;
			}
			if (value != null)
			{
				if (string.CompareOrdinal(changeItem.AfterListId.ToString(), value) == 0)
				{
					RemoveKeyForWebAndAdjustEstimatedCacheSize(text);
					ULS.SendTraceTag(6369739u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Mappings file cache for web {0} is flushed.", text);
				}
			}
			else
			{
				RemoveKeyForWebAndAdjustEstimatedCacheSize(text);
				ULS.SendTraceTag(6369740u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Mappings file cache for web {0} is flushed.", text);
			}
		}
	}

	public Dictionary<string, CachedMappingTargetMasterPage> GetMasterPageMapping(SPWeb web, bool isElevatedWeb = false)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		string text = web.ID.ToString();
		if (!TryGetValue(text, out var value))
		{
			lock (populatingCachedMappingsLockObject)
			{
				if (!TryGetValue(text, out value))
				{
					value = (this[text] = PopulateMasterPageMapping(web, isElevatedWeb));
					ULS.SendTraceTag(6369741u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Mappings file cache for web {0} is populated.", text);
				}
			}
		}
		return value as Dictionary<string, CachedMappingTargetMasterPage>;
	}

	internal static string GetNoMobileMappingKey(SPWeb web)
	{
		return string.Format(CultureInfo.InvariantCulture, "__NoMobileMapping{0}", new object[1] { web.ID.ToString("N") });
	}

	private bool HasNoMobileMapping(SPWeb web, out bool mappingsFileExists)
	{
		string noMobileMappingKey = GetNoMobileMappingKey(web);
		ICachedArea rootArea = parent.ObjectFactory.RootArea;
		bool result = rootArea?.Properties.ContainsKey(noMobileMappingKey) ?? false;
		if (rootArea == null)
		{
			mappingsFileExists = true;
		}
		else
		{
			mappingsFileExists = CommonUtilities.GetBooleanProperty(rootArea.Properties, noMobileMappingKey, defaultValue: true);
		}
		return result;
	}

	private object PopulateMasterPageMapping(SPWeb web, bool isElevatedWeb)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PublishingMobile: Cache master page mappings.", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(1) });
		try
		{
			string text = web.ID.ToString();
			Dictionary<string, CachedMappingTargetMasterPage> dictionary = null;
			if (HasNoMobileMapping(web, out var mappingsFileExists))
			{
				if (mappingsFileExists)
				{
					dictionary = new Dictionary<string, CachedMappingTargetMasterPage>();
				}
			}
			else
			{
				MasterPageMappingsFile masterPageMappingsFile = new MasterPageMappingsFile(web, isElevatedWeb);
				if (masterPageMappingsFile.Exists)
				{
					ULS.SendTraceTag(6369742u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Mappings file cache for web {0} is populated.", text);
					dictionary = new Dictionary<string, CachedMappingTargetMasterPage>();
					foreach (string key in masterPageMappingsFile.Keys)
					{
						dictionary.Add(key, new CachedMappingTargetMasterPage(masterPageMappingsFile[key]));
					}
					AdjustEstimatedCachedMappingsSize(text, dictionary);
				}
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AdjustEstimatedCachedMappingsSize(string webId, Dictionary<string, CachedMappingTargetMasterPage> cachedMappings)
	{
		estimatedSizeOfCachedMappings[webId] = 0;
		checked
		{
			estimatedSizeOfCachedMappings[webId] += 30 + CachedObjectUtils.EstimateSize(webId) + CachedObjectUtils.EstimateSize(estimatedSizeOfCachedMappings[webId]);
			int num = 50;
			foreach (string key in cachedMappings.Keys)
			{
				num += 30 + CachedObjectUtils.EstimateSize(key) + cachedMappings[key].EstimateSize();
			}
			estimatedSizeOfCachedMappings[webId] += 35 + CachedObjectUtils.EstimateSize(webId) + num;
			CacheManager.AdjustEstimatedCacheSize(estimatedSizeOfCachedMappings[webId]);
		}
	}
}
