using System;
using Microsoft.Exchange.OfficeGraph.SpoolsScaleOutMapper.Cache;
using Microsoft.Exchange.OfficeGraph.SpoolsScaleOutMapper.MailboxMapper;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;

namespace Microsoft.Vroom.Application.Cache;

internal class MailboxMapperDistributedCache : IMailboxMapperCache
{
	private SPAnalyticsMailboxMappingCache cache;

	public MailboxMapperDistributedCache(SPAnalyticsMailboxMappingCache cache)
	{
		this.cache = cache;
	}

	public IMailboxMapper Get(string key)
	{
		IMailboxMapper result = null;
		try
		{
			if (!string.IsNullOrWhiteSpace(key))
			{
				result = ((SPDistributedCache)cache).GetObject<IMailboxMapper>(key);
			}
			else
			{
				ULS.SendTraceTag(36541198u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "MailboxMapperDistributedCache: TryGet called with null or empty cacheEntryKey.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36541199u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "MailboxMapperDistributedCache: " + ex.ToString());
		}
		return result;
	}

	public void Set(string key, IMailboxMapper mapper)
	{
		try
		{
			if (string.IsNullOrEmpty(key))
			{
				ULS.SendTraceTag(36541200u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "MailboxMapperDistributedCache: Key cannot be null or empty.");
			}
			else if (mapper == null)
			{
				ULS.SendTraceTag(36541201u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "MailboxMapperDistributedCache: Value cannot be null or empty.");
			}
			else
			{
				((SPDistributedCache)cache).Put(key, (object)mapper);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36541202u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "MailboxMapperDistributedCache: " + ex.ToString());
		}
	}

	public void Remove(string key)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(key))
			{
				((SPDistributedCache)cache).Remove(key);
			}
			else
			{
				ULS.SendTraceTag(36541203u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "MailboxMapperDistributedCache: TryGet called with null or empty cacheEntryKey.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36541204u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "MailboxMapperDistributedCache: " + ex.ToString());
		}
	}
}
