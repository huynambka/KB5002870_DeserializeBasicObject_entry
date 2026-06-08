using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class UrlMapper
{
	private sealed class MappingCacheEntry
	{
		public IDictionary<string, string> UrlMapping { get; set; }

		public IDictionary<string, string> ReverseUrlMapping { get; set; }
	}

	private static readonly UrlMapper instance = new UrlMapper();

	private readonly ConcurrentDictionary<Tuple<Guid, SPUrlZone, string>, MappingCacheEntry> cache = new ConcurrentDictionary<Tuple<Guid, SPUrlZone, string>, MappingCacheEntry>();

	private readonly Timer cacheRefresher;

	private int started;

	public static UrlMapper Instance()
	{
		instance.Start();
		return instance;
	}

	private void Start()
	{
		if (Interlocked.CompareExchange(ref started, 1, 0) == 0)
		{
			cacheRefresher.Change(300000, -1);
		}
	}

	private UrlMapper()
	{
		cacheRefresher = new Timer(RefreshCache, null, -1, -1);
	}

	private void RefreshCache(object state)
	{
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			ICollection<Tuple<Guid, SPUrlZone, string>> keys = cache.Keys;
			int num = 0;
			foreach (Tuple<Guid, SPUrlZone, string> item in keys)
			{
				try
				{
					cache[item] = GetNewCacheEntry(item);
					num++;
				}
				catch (ThreadAbortException)
				{
				}
				catch (OutOfMemoryException outOfMemoryException)
				{
					CleanAndStop(outOfMemoryException);
					return;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(3539392u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Caught exception while refreshing cache entry {0}: {1}", item, ex2);
					cache.TryRemove(item, out var _);
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				DateTime utcNow2 = DateTime.UtcNow;
				ULS.SendTraceTag(2623139u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Refreshed {0} cache entries in {1} ms.", num, (utcNow2 - utcNow).TotalMilliseconds);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException outOfMemoryException2)
		{
			CleanAndStop(outOfMemoryException2);
			return;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(3539393u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Caught exception while refreshing cache: {0}", ex4);
		}
		cacheRefresher.Change(600000, -1);
	}

	private void CleanAndStop(OutOfMemoryException outOfMemoryException)
	{
		ULS.SendTraceTag(3539394u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "OutOfMemoryException caught: {0}. Cleaning cache and stopping worker.", outOfMemoryException);
		cache.Clear();
		Interlocked.Exchange(ref started, 0);
	}

	internal void GetUrlMapping(QueryProperties properties, UrlZoneOverride urlZoneOverride = null)
	{
		GetUrlMapping(properties, useCache: true, urlZoneOverride);
	}

	internal void GetUrlMapping(QueryProperties properties, bool useCache, UrlZoneOverride urlZoneOverride = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if ((int)properties.UrlZone == 0)
		{
			return;
		}
		if (urlZoneOverride != null && urlZoneOverride.IsActive())
		{
			ULS.SendTraceTag(9000088u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "UrlMapper is using Url Zone Override Mappings.");
			IDictionary<string, string> dictionary = urlZoneOverride.Get(properties.UrlZone);
			IDictionary<string, string> reverse = urlZoneOverride.GetReverse(properties.UrlZone);
			if (dictionary == null)
			{
				ULS.SendTraceTag(9000089u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Override URL zone mapping for default zone is null.");
			}
			if (reverse == null)
			{
				ULS.SendTraceTag(9000090u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Override URL zone mapping for target zone is null.");
			}
			properties._Properties.InternalSet("defaultUrl", dictionary);
			properties._Properties.InternalSet("zoneUrl", reverse);
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		MappingCacheEntry value;
		if (useCache)
		{
			string cacheKey = (string)properties["UrlMapSiteCollection"];
			string sha256CacheKey = GetSha256CacheKey(cacheKey);
			Tuple<Guid, SPUrlZone, string> key = new Tuple<Guid, SPUrlZone, string>(properties.PartitionId, properties.UrlZone, sha256CacheKey);
			if (!cache.TryGetValue(key, out value))
			{
				value = cache.GetOrAdd(key, GetNewCacheEntry);
			}
		}
		else
		{
			Tuple<Guid, SPUrlZone, string> key2 = new Tuple<Guid, SPUrlZone, string>(properties.PartitionId, properties.UrlZone, string.Empty);
			value = GetNewCacheEntry(key2);
		}
		properties._Properties.InternalSet("defaultUrl", value.UrlMapping);
		properties._Properties.InternalSet("zoneUrl", value.ReverseUrlMapping);
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			DateTime utcNow2 = DateTime.UtcNow;
			ULS.SendTraceTag(2623168u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Created mapping structures in {0} ms. UrlMapping: {1}, ReverseUrlMapping: {2}", (utcNow2 - utcNow).TotalMilliseconds, ToStringUtils.ConcatenateToString<string, string>(value.UrlMapping), ToStringUtils.ConcatenateToString<string, string>(value.ReverseUrlMapping));
		}
	}

	private static MappingCacheEntry GetNewCacheEntry(Tuple<Guid, SPUrlZone, string> key)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		SPSiteSubscription val = null;
		if (key.Item1 != Guid.Empty)
		{
			val = SPFarm.Local.SiteSubscriptions[key.Item1];
		}
		if (val != null)
		{
			IEnumerator<SPSite> typedEnumerator = ((SPBaseCollection)val.Sites).GetTypedEnumerator<SPSite>();
			while (typedEnumerator.MoveNext())
			{
				SPSite current = typedEnumerator.Current;
				try
				{
					ExtractMapping(key, current, dictionary, dictionary2);
				}
				finally
				{
					((IDisposable)current)?.Dispose();
				}
			}
		}
		else
		{
			SPFarm local = SPFarm.Local;
			SPWebServiceCollection val2 = new SPWebServiceCollection(local);
			foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val2)
			{
				SPWebApplicationCollection webApplications = item.WebApplications;
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)webApplications)
				{
					if (item2.IsAdministrationWebApplication)
					{
						continue;
					}
					foreach (SPSite item3 in (SPBaseCollection)item2.Sites)
					{
						SPSite val3 = item3;
						SPSite val4 = val3;
						try
						{
							ExtractMapping(key, val3, dictionary, dictionary2);
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
				}
			}
			foreach (SPAlternateUrlCollection item4 in (SPPersistedObjectCollection<SPAlternateUrlCollection>)(object)local.AlternateUrlCollections)
			{
				SPAlternateUrl responseUrl = item4.GetResponseUrl(key.Item2, false);
				if (responseUrl == null)
				{
					continue;
				}
				string leftPart = new Uri(responseUrl.IncomingUrl).GetLeftPart(UriPartial.Authority);
				if (dictionary2.ContainsKey(leftPart))
				{
					continue;
				}
				SPAlternateUrl responseUrl2 = item4.GetResponseUrl((SPUrlZone)0);
				if (responseUrl2 != null)
				{
					string leftPart2 = responseUrl2.Uri.GetLeftPart(UriPartial.Authority);
					if (!dictionary.ContainsKey(leftPart2))
					{
						dictionary[leftPart2] = leftPart;
						dictionary2[leftPart] = leftPart2;
					}
				}
			}
		}
		MappingCacheEntry mappingCacheEntry = new MappingCacheEntry();
		mappingCacheEntry.ReverseUrlMapping = dictionary2;
		mappingCacheEntry.UrlMapping = dictionary;
		return mappingCacheEntry;
	}

	private static void ExtractMapping(Tuple<Guid, SPUrlZone, string> key, SPSite site, IDictionary<string, string> urlMapping, IDictionary<string, string> reverseUrlMapping)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Uri uri = new Uri(site.Url);
		Uri uri2 = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri, (SPUrlZone?)key.Item2);
		if (uri != uri2)
		{
			string leftPart = uri.GetLeftPart(UriPartial.Authority);
			string key2 = (urlMapping[leftPart] = uri2.GetLeftPart(UriPartial.Authority));
			reverseUrlMapping[key2] = leftPart;
		}
	}

	internal static string GetSha256CacheKey(string cacheKey)
	{
		if (string.IsNullOrEmpty(cacheKey))
		{
			return null;
		}
		byte[] inArray;
		using (SHA256 sHA = SHA256.Create())
		{
			inArray = sHA.ComputeHash(Encoding.UTF8.GetBytes(cacheKey));
		}
		return Convert.ToBase64String(inArray);
	}
}
