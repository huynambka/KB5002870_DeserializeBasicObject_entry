using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.Internal;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal class AnalyticsUsageDataImporter
{
	private Dictionary<Guid, SearchServiceApplicationProxy> _proxyCache = new Dictionary<Guid, SearchServiceApplicationProxy>();

	private AnalyticsDataQueueCollection _queueCollection;

	private static readonly int MaxBatchSize = 1000;

	internal AnalyticsUsageDataImporter()
	{
		_queueCollection = new AnalyticsDataQueueCollection(MaxBatchSize);
	}

	internal void ImportRequestUsageEntries(IEnumerator<SPUsageEntry> usageEntries, AnalyticsUsageType analyticsType, UsageReceiverLogger usageReceiverLogger)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			DateTime dateTime = DateTime.MaxValue;
			int[] array = new int[4];
			int[] array2 = new int[12];
			int[] array3 = new int[33];
			for (int i = 0; i < 3; i++)
			{
				array[i] = 0;
			}
			for (int j = 0; j < 11; j++)
			{
				array2[j] = 0;
			}
			for (int k = 0; k < 32; k++)
			{
				array3[k] = 0;
			}
			while (usageEntries.MoveNext())
			{
				num++;
				SPRequestUsageDefinition local = SPRequestUsageDefinition.Local;
				AnalyticsUsageEvent analyticsUsageEvent = null;
				bool flag = true;
				SearchServiceApplicationProxy val = null;
				dateTime = ((usageEntries.Current.TimestampUtc < dateTime) ? usageEntries.Current.TimestampUtc : dateTime);
				try
				{
					switch (analyticsType)
					{
					case AnalyticsUsageType.SPRequestUsageEntry:
					{
						SPUsageEntry current2 = usageEntries.Current;
						SPRequestUsageEntry val3 = (SPRequestUsageEntry)(object)((current2 is SPRequestUsageEntry) ? current2 : null);
						if (val3 == null)
						{
							break;
						}
						string user2 = ((SPUsageEntry)val3).User;
						if (!AnalyticsDataFilter.FilterOutRequestUsageEntry(local, val3))
						{
							val = GetCachedServiceApplicationProxy(val3.WebApplicationId, val3.SiteId);
							if ((SPPersistedObject)(object)val != (SPPersistedObject)null && !AnalyticsDataFilter.FilterOutRequestUsageEntryCustom(val3, val))
							{
								analyticsUsageEvent = new AnalyticsUsageEvent(val3);
								analyticsUsageEvent.UserIdRaw = user2;
								flag = false;
							}
						}
						break;
					}
					case AnalyticsUsageType.SPAnalyticsUsageEntry:
					{
						SPUsageEntry current = usageEntries.Current;
						SPAnalyticsUsageEntry val2 = (SPAnalyticsUsageEntry)(object)((current is SPAnalyticsUsageEntry) ? current : null);
						if (val2 == null)
						{
							break;
						}
						string user = ((SPUsageEntry)val2).User;
						if (!AnalyticsDataFilter.FilterOutAnalyticsUsageEntry(val2))
						{
							val = GetCachedServiceApplicationProxy(val2.WebApplicationId, val2.SiteId);
							if ((SPPersistedObject)(object)val != (SPPersistedObject)null && !AnalyticsDataFilter.FilterOutAnalyticsUsageEntryCustom(val2, val))
							{
								analyticsUsageEvent = new AnalyticsUsageEvent(val2);
								analyticsUsageEvent.UserIdRaw = user;
								flag = false;
							}
						}
						break;
					}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3991171u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AnalyticsUsageDataImporter: Error filtering entry, skipping. " + ex);
				}
				if (analyticsUsageEvent == null || flag)
				{
					num2++;
					continue;
				}
				if (!EnqueueEntry(analyticsUsageEvent, val))
				{
					num2++;
				}
				else if (analyticsUsageEvent.UserIdRaw.StartsWith("anon:", StringComparison.OrdinalIgnoreCase))
				{
					usageReceiverLogger.NumberOfAnonEntries++;
				}
				if (analyticsType == AnalyticsUsageType.SPAnalyticsUsageEntry)
				{
					int eventTypeId = analyticsUsageEvent.EventTypeId;
					if (eventTypeId >= 1 && eventTypeId <= 4)
					{
						array[eventTypeId - 1]++;
					}
					else if (eventTypeId >= 256 && eventTypeId <= 267)
					{
						array2[eventTypeId - 256]++;
					}
					else if (eventTypeId >= 512 && eventTypeId <= 544)
					{
						array3[eventTypeId - 512]++;
					}
				}
			}
			ULS.SendTraceTag(99525u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsUsageDataImporter: Entries received: {0} Entries filtered out: {1}", num, num2);
			usageReceiverLogger.NumberOfEntries = num;
			usageReceiverLogger.NumberOfEntriesFilteredOut = num2;
			usageReceiverLogger.NumberOfEntriesToSend = num - num2;
			usageReceiverLogger.MaxEventLatencySeconds = ((dateTime != DateTime.MaxValue) ? ((int)(DateTime.UtcNow - dateTime).TotalSeconds) : 0);
			if (analyticsType != AnalyticsUsageType.SPAnalyticsUsageEntry)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("AnalyticsUsageDataImporter (StandardEventTypeId). ");
			for (int l = 0; l < 3; l++)
			{
				if (l != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append((l + 1).ToString(CultureInfo.InvariantCulture) + ":" + array[l]);
			}
			ULS.SendTraceTag(2212545u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, stringBuilder.ToString());
			stringBuilder.Clear();
			stringBuilder.Append("AnalyticsUsageDataImporter (CustomEventTypeId). ");
			for (int m = 0; m < 11; m++)
			{
				if (m != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append((m + 256).ToString(CultureInfo.InvariantCulture) + ":" + array2[m]);
			}
			ULS.SendTraceTag(2212546u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, stringBuilder.ToString());
			stringBuilder.Clear();
			stringBuilder.Append("AnalyticsUsageDataImporter (InternalEventTypeId). ");
			for (int n = 0; n < 32; n++)
			{
				if (n != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append((n + 512).ToString(CultureInfo.InvariantCulture) + ":" + array3[n]);
			}
			ULS.SendTraceTag(2212547u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, stringBuilder.ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(99526u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AnalyticsUsageDataImporter: Error importing SPRequestUsageEntries.  " + ex2);
			throw;
		}
		finally
		{
			_queueCollection.ClearCollection();
		}
	}

	private bool EnqueueEntry(AnalyticsUsageEvent rawEventStoreEntry, SearchServiceApplicationProxy proxy)
	{
		if (rawEventStoreEntry == null)
		{
			throw new ArgumentNullException("rawEventStoreEntry");
		}
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			try
			{
				proxy = GetCachedServiceApplicationProxy(rawEventStoreEntry.WebApplicationId, rawEventStoreEntry.SiteId);
			}
			catch (Exception)
			{
				proxy = null;
			}
		}
		if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null)
		{
			_queueCollection.AddRawStoreEntry(rawEventStoreEntry, proxy);
			return true;
		}
		ULS.SendTraceTag(99527u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsUsageDataImporter: Can't find the SearchApplicationProxy for the Web Application with ID {0}", rawEventStoreEntry.WebApplicationId.ToString());
		return false;
	}

	private SearchServiceApplicationProxy GetCachedServiceApplicationProxy(Guid webApplicationId, Guid siteId)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		if (webApplicationId == Guid.Empty || siteId == Guid.Empty)
		{
			return null;
		}
		SsaProxyResolveMethod ssaProxyResolveMethod = SsaProxyResolveMethod.None;
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			SearchServiceApplicationProxy value = null;
			_proxyCache.TryGetValue(webApplicationId, out value);
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				try
				{
					value = UsageDataUtils.GetSsaProxyForWebApplication(webApplicationId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6345749u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AnalyticsUsageDataImporter.GetCachedServiceApplicationProxy: Caught exception using GetSsaProxyForWebApplication, using fallback: {0}}", ex);
				}
				if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
				{
					ssaProxyResolveMethod = SsaProxyResolveMethod.WebApplicationId;
					_proxyCache[webApplicationId] = value;
				}
				else
				{
					SPSite val = null;
					try
					{
						if (siteId != Guid.Empty)
						{
							try
							{
								val = new SPSite(siteId);
							}
							catch (FileNotFoundException)
							{
								val = null;
							}
						}
						if (val != null)
						{
							SPServiceContext context = SPServiceContext.GetContext(val);
							SPServiceApplicationProxy defaultProxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
							value = (SearchServiceApplicationProxy)(object)((defaultProxy is SearchServiceApplicationProxy) ? defaultProxy : null);
							if ((SPPersistedObject)(object)defaultProxy != (SPPersistedObject)null)
							{
								ssaProxyResolveMethod = SsaProxyResolveMethod.SiteId;
								_proxyCache[webApplicationId] = value;
							}
						}
					}
					finally
					{
						if (val != null)
						{
							val.Dispose();
							val = null;
						}
					}
				}
			}
			return value;
		}
		finally
		{
			ULS.SendTraceTag(6345750u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AnalyticsUsageDataImporter.GetCachedServiceApplicationProxy: method used: {0}, used {1} seconds", ssaProxyResolveMethod, stopwatch.Elapsed.TotalSeconds);
		}
	}
}
