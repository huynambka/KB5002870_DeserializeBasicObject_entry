using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class MobileCacheByRequest : IMobileCache, ICacheAble
{
	private CachedMobileChannelBase[] activeMobileChannels;

	private Dictionary<string, CachedMobileChannelBase> allMobileChannels;

	private readonly ICacheManager cacheManager;

	public Dictionary<string, CachedMobileChannelBase> AllMobileChannels
	{
		get
		{
			if (allMobileChannels == null)
			{
				PopulateMobileChannels();
			}
			return allMobileChannels;
		}
	}

	public CachedMobileChannelBase[] ActiveMobileChannels
	{
		get
		{
			if (activeMobileChannels == null)
			{
				PopulateMobileChannels();
			}
			return activeMobileChannels;
		}
	}

	public MobileCacheByRequest(ICacheManager cacheManager)
	{
		this.cacheManager = cacheManager;
	}

	public Dictionary<string, CachedMappingTargetMasterPage> GetMasterPageMapping(SPWeb web, bool isElevatedWeb = false)
	{
		Dictionary<string, CachedMappingTargetMasterPage> dictionary = new Dictionary<string, CachedMappingTargetMasterPage>();
		MasterPageMappingsFile masterPageMappingsFile = new MasterPageMappingsFile(web, isElevatedWeb);
		if (masterPageMappingsFile.Exists)
		{
			ULS.SendTraceTag(6369549u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Mappings file cache for web {0} is populated.", web.ID);
			foreach (string key in masterPageMappingsFile.Keys)
			{
				dictionary.Add(key, new CachedMappingTargetMasterPage(masterPageMappingsFile[key]));
			}
		}
		return dictionary;
	}

	private void PopulateMobileChannels()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PublishingMobileByRequest: Cache device channels.", 50u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(1) });
		try
		{
			SPList mobileChannelsListAsSuperUser = Microsoft.SharePoint.Publishing.Mobile.Utilities.GetMobileChannelsListAsSuperUser(cacheManager);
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
				CachedMobileChannelBase[] array = (activeMobileChannels = list.ToArray());
				allMobileChannels = dictionary;
				ULS.SendTraceTag(6369550u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Device channels list cache is populated with {0} elements.", array.Length);
			}
			else
			{
				activeMobileChannels = new CachedMobileChannelBase[0];
				allMobileChannels = new Dictionary<string, CachedMobileChannelBase>(0);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
