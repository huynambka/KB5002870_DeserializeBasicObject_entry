using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Utils.Azure.TenantRouting;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public class AzureBackedQueryRoutingService : IQueryRoutingService, IDisposable
{
	private sealed class StartedMutex
	{
	}

	private const int PollInterval = 300000;

	private const int ShortPollInterval = 60000;

	private const int LongPollIntervalFromUsrVm = 600000;

	private const int CacheAcquireLockTimeout = 5;

	private static readonly LogContext log = new LogContext(typeof(AzureBackedQueryRoutingService));

	private ITenantRoutingClient tenantRoutingClient;

	private readonly Func<bool> shutdownCheck;

	private IDictionary<string, ConstellationInfo> allConstellationInfos;

	private IList<KeyValuePair<string, int>> allConstellations;

	private RoutingTable routingTable;

	private string defaultConstellation;

	private Timer configPoller;

	private readonly ReaderWriterLock cacheLock = new ReaderWriterLock();

	private readonly StartedMutex startedMutex = new StartedMutex();

	private bool started;

	private volatile bool useShortPollInterval;

	private volatile string constellation;

	public bool LongPollInterval { get; set; }

	public string Constellation
	{
		get
		{
			return constellation;
		}
		set
		{
			constellation = value;
		}
	}

	public AzureBackedQueryRoutingService(ITenantRoutingClient tenantRoutingClient, Func<bool> shutdownCheck)
	{
		this.tenantRoutingClient = tenantRoutingClient;
		this.shutdownCheck = shutdownCheck;
		configPoller = new Timer(PollAzureForNewRoutingConfiguration, null, -1, -1);
	}

	public void StartPolling()
	{
		lock (startedMutex)
		{
			if (!started)
			{
				try
				{
					ReadData();
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (ThreadAbortException)
				{
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(17909535u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Uncaught exception while reading data from azure. {0}", new object[1] { Logs.ExceptionInfo(ex3) }));
				}
				configPoller.Change(LongPollInterval ? 600000 : (useShortPollInterval ? 60000 : 300000), 0);
				started = true;
			}
		}
	}

	public void Dispose()
	{
		Timer timer;
		lock (startedMutex)
		{
			timer = configPoller;
			configPoller = null;
		}
		timer?.Dispose();
		if (tenantRoutingClient != null)
		{
			((IDisposable)tenantRoutingClient).Dispose();
			tenantRoutingClient = null;
		}
	}

	public IList<ConstellationInfo> GetTargetEndpoints(Guid tenantId, Guid siteCollectionId, bool graphQuery)
	{
		return GetEndpointsForConstellations(GetConstellationsForTenant(tenantId, siteCollectionId, graphQuery));
	}

	public IList<ConstellationInfo> GetAllTargetEndpoints()
	{
		return GetEndpointsForConstellations(allConstellations);
	}

	internal void PollAzureForNewRoutingConfiguration(object state)
	{
		if (shutdownCheck())
		{
			ULS.SendTraceTag(16847898u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Shutdown triggered. Not fetching any anything from Azure.", new object[0]));
			return;
		}
		try
		{
			ReadData();
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(16847900u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, ex3, "Uncaught exception while polling routing information for Azure", new object[0]);
		}
		finally
		{
			lock (startedMutex)
			{
				if (configPoller != null)
				{
					configPoller.Change(LongPollInterval ? 600000 : (useShortPollInterval ? 60000 : 300000), -1);
				}
			}
		}
	}

	private void ReadData()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		ULS.SendTraceTag(16847899u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Retrieving query routing information from Azure", new object[0]));
		useShortPollInterval = false;
		IList<Tuple<string, IList<string>>> imsEndpoints = tenantRoutingClient.GetImsEndpoints();
		RoutingTable newRoutingTable = tenantRoutingClient.GetRoutingTable();
		string newDefaultConstellation = FindDefaultConstellation(imsEndpoints);
		IList<string> list = null;
		if (imsEndpoints != null && imsEndpoints.Count > 0)
		{
			list = imsEndpoints.Select((Tuple<string, IList<string>> endpointMap) => endpointMap.Item1).ToList();
		}
		if (!ValidateConfig(imsEndpoints, newRoutingTable, list, newDefaultConstellation))
		{
			return;
		}
		try
		{
			Dictionary<string, ConstellationInfo> dictionary = new Dictionary<string, ConstellationInfo>();
			foreach (Tuple<string, IList<string>> item2 in imsEndpoints)
			{
				string item = item2.Item1;
				ConstellationInfo val = new ConstellationInfo();
				val.Name = item2.Item1;
				val.Endpoints = item2.Item2;
				dictionary[item] = val;
			}
			cacheLock.AcquireWriterLock(5);
			try
			{
				allConstellationInfos = dictionary;
				routingTable = newRoutingTable;
				defaultConstellation = newDefaultConstellation;
				allConstellations = list.Select((string x) => new KeyValuePair<string, int>(x, 1)).ToList();
			}
			finally
			{
				cacheLock.ReleaseWriterLock();
			}
		}
		catch (ApplicationException)
		{
			ULS.SendTraceTag(17073240u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Timeout while acquiring writer lock");
		}
	}

	private bool ValidateConfig(IList<Tuple<string, IList<string>>> newEndpoints, RoutingTable newRoutingTable, IList<string> newConstellations, string newDefaultConstellation)
	{
		if (newEndpoints == null || newEndpoints.Count == 0 || newRoutingTable == null || newRoutingTable.Size == 0 || newConstellations == null || newConstellations.Count == 0 || newDefaultConstellation == null)
		{
			ULS.SendTraceTag(17691998u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Empty config returned from Azure. Keeping exising config for now.");
			useShortPollInterval = true;
			return false;
		}
		string text = Constellation;
		HashSet<string> hashSet = new HashSet<string>(newRoutingTable.Constellations);
		if (text != null && !hashSet.Contains(text))
		{
			ULS.SendTraceTag(19947969u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Local constellation not contained within the routing config. Keeping exising config for now.");
			useShortPollInterval = true;
			return false;
		}
		if (!hashSet.IsSubsetOf(newEndpoints.Select((Tuple<string, IList<string>> x) => x.Item1)))
		{
			ULS.SendTraceTag(19947970u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Endpoint configuration not overlapping with routing table config. Keeping exising config for now.");
			useShortPollInterval = true;
			return false;
		}
		return true;
	}

	private static string FindDefaultConstellation(IEnumerable<Tuple<string, IList<string>>> endpoints)
	{
		int num = 0;
		if (endpoints != null)
		{
			List<Tuple<string, IList<string>>> source = endpoints.Where((Tuple<string, IList<string>> e) => !e.Item1.StartsWith("i", StringComparison.InvariantCultureIgnoreCase)).ToList();
			num = source.Count();
			if (num == 1)
			{
				return source.First().Item1;
			}
		}
		ULS.SendTraceTag(16857280u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Found {0} default constellations, need exactly one in order to route graph queries.", new object[1] { num }));
		return null;
	}

	private IEnumerable<KeyValuePair<string, int>> GetConstellationsForTenant(Guid tenantId, Guid siteCollectionId, bool graphQuery)
	{
		try
		{
			cacheLock.AcquireReaderLock(5);
			try
			{
				if (graphQuery)
				{
					return (defaultConstellation == null) ? Enumerable.Empty<KeyValuePair<string, int>>() : new KeyValuePair<string, int>[1]
					{
						new KeyValuePair<string, int>(defaultConstellation, 1)
					};
				}
				if (routingTable == null)
				{
					ULS.SendTraceTag(16857281u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Routing table not set, cannot determine constellation for tenant.", new object[0]));
					return Enumerable.Empty<KeyValuePair<string, int>>();
				}
				ICollection<KeyValuePair<string, int>> collection = ((siteCollectionId != Guid.Empty) ? routingTable.RouteQuery(tenantId, siteCollectionId) : routingTable.RouteQuery(tenantId));
				if (!Flighting.IsFeatureEnabled("MultiLevelDispatchAzureRoutingDisableIncludeDefault"))
				{
					List<KeyValuePair<string, int>> list = collection.Select((KeyValuePair<string, int> x) => new KeyValuePair<string, int>(x.Key, x.Value)).ToList();
					if (defaultConstellation != null && !collection.Any((KeyValuePair<string, int> x) => x.Key.Equals(defaultConstellation, StringComparison.Ordinal)))
					{
						list.Add(new KeyValuePair<string, int>(defaultConstellation, 1));
					}
					collection = list;
				}
				return collection;
			}
			finally
			{
				cacheLock.ReleaseReaderLock();
			}
		}
		catch (ApplicationException)
		{
			ULS.SendTraceTag(17151513u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, "Timed out while aquiring read lock");
			return Enumerable.Empty<KeyValuePair<string, int>>();
		}
	}

	private IList<ConstellationInfo> GetEndpointsForConstellations(IEnumerable<KeyValuePair<string, int>> constellations)
	{
		try
		{
			cacheLock.AcquireReaderLock(5);
			try
			{
				if (allConstellationInfos == null)
				{
					ULS.SendTraceTag(16857282u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, "IMS endpoints list not set, cannot determine endpoints for constellations.");
					return (IList<ConstellationInfo>)(object)new ConstellationInfo[0];
				}
				return constellations.Select((KeyValuePair<string, int> constellation) => ConstellationInfo.CreateFrom(allConstellationInfos[constellation.Key], constellation.Value)).ToList();
			}
			finally
			{
				cacheLock.ReleaseReaderLock();
			}
		}
		catch (ApplicationException)
		{
			ULS.SendTraceTag(17151514u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, "Timed out while aquiring read lock");
			return (IList<ConstellationInfo>)(object)new ConstellationInfo[0];
		}
	}

	internal bool IsClientOutdated()
	{
		if (tenantRoutingClient != null)
		{
			return tenantRoutingClient.IsClientOutdated();
		}
		return false;
	}
}
