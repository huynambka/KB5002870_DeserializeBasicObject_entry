using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Utils.Database;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class DbBackedQueryRoutingService : IQueryRoutingService, IDisposable
{
	private const int MaxTimesToRetryDatabase = 150;

	private const int PollInterval = 300000;

	private static readonly LogContext log = new LogContext(typeof(DbBackedQueryRoutingService));

	private readonly ISettingsDbConfigurationService routingConfigurationService;

	private readonly Func<bool> shutdownCheck;

	private readonly IReconfigurableDatabaseConnection dbConnection = (IReconfigurableDatabaseConnection)new ReconfigurableDatabaseConnection((Func<string, IDbConnection>)((string connectionString) => new SqlConnection(connectionString)));

	private DateTime currentTimestamp = DateTime.MinValue;

	private IDictionary<Guid, IList<ConstellationInfo>> cachedIndexRoutingConfig;

	private IDictionary<Guid, IList<ConstellationInfo>> cachedGraphRoutingConfig;

	private readonly object mutex = new object();

	private readonly object configPollerMutex = new object();

	private Timer configPoller;

	private readonly QueryRoutingDatabaseReader reader;

	public DbBackedQueryRoutingService(ISettingsDbConfigurationService routingConfigurationService, Func<bool> shutdownCheck)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		this.routingConfigurationService = routingConfigurationService;
		this.shutdownCheck = shutdownCheck;
		reader = new QueryRoutingDatabaseReader(() => dbConnection.Connect(this.routingConfigurationService.ConnectionString), () => dbConnection.ForceReconnect(this.routingConfigurationService.ConnectionString));
	}

	public IList<ConstellationInfo> GetTargetEndpoints(Guid tenantId, Guid siteCollectionId, bool graphQuery)
	{
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1807183568))
		{
			IDictionary<Guid, IList<ConstellationInfo>> dictionary;
			lock (mutex)
			{
				dictionary = (graphQuery ? cachedGraphRoutingConfig : cachedIndexRoutingConfig);
			}
			if (dictionary != null)
			{
				dictionary.TryGetValue(tenantId, out var value);
				return value;
			}
			lock (configPollerMutex)
			{
				if (configPoller == null && !shutdownCheck())
				{
					configPoller = new Timer(PollDatabaseForNewRoutingConfiguration, null, -1, -1);
					configPoller.Change(300000, -1);
				}
			}
		}
		int num = 10;
		while (num > 0)
		{
			try
			{
				return reader.GetTargetEndpoints(tenantId, graphQuery)?.Select(delegate(Tuple<string, IList<string>> x)
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Expected O, but got Unknown
					ConstellationInfo val = new ConstellationInfo();
					val.Name = x.Item1;
					val.Endpoints = x.Item2;
					return val;
				}).ToList();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(9196360u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, ex, $"Caught exception while reading from db, {num} retries left", new object[0]);
				num--;
				((DatabaseReaderBase)reader).Reconnect();
			}
		}
		return null;
	}

	public IList<ConstellationInfo> GetAllTargetEndpoints()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		List<string> extractedConstellations = new List<string>();
		List<ConstellationInfo> list = new List<ConstellationInfo>();
		foreach (IList<Tuple<string, IList<string>>> value in reader.ReadAllTargetEndpoints().Item1.Values)
		{
			foreach (Tuple<string, IList<string>> item2 in value.Where((Tuple<string, IList<string>> endpointTuple) => !extractedConstellations.Contains(endpointTuple.Item1)))
			{
				ConstellationInfo val = new ConstellationInfo();
				val.Name = item2.Item1;
				val.Endpoints = item2.Item2;
				ConstellationInfo item = val;
				extractedConstellations.Add(item2.Item1);
				if (log.IsVerboseEnabled())
				{
					ULS.SendTraceTag(17877210u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Adding Constellation : {0}", new object[1] { item2.Item1 }));
				}
				list.Add(item);
			}
		}
		if (log.IsVerboseEnabled())
		{
			foreach (ConstellationInfo item3 in list)
			{
				foreach (string endpoint in item3.Endpoints)
				{
					ULS.SendTraceTag(17877211u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Mapped Endpoints : {0}, EP : {1}.", new object[2] { item3.Name, endpoint }));
				}
			}
		}
		return list;
	}

	public void Dispose()
	{
		Dispose(userRequested: false);
		GC.SuppressFinalize(this);
	}

	public void Dispose(bool userRequested)
	{
		if (configPoller != null)
		{
			configPoller.Dispose();
			configPoller = null;
		}
		dbConnection.Close();
	}

	private T ReadFromDatabaseWithRetry<T>(Func<T> read, Func<bool> shutdownCheck)
	{
		T result = default(T);
		bool retry = true;
		int num = 0;
		while (retry)
		{
			if (num > 150)
			{
				ULS.SendTraceTag(8935499u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Giving up reading from database.", new object[0]));
				return default(T);
			}
			if (shutdownCheck())
			{
				ULS.SendTraceTag(8935500u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Shutdown triggered. Not retrying anymore.", new object[0]));
				return default(T);
			}
			result = WrapDbCall(read, out retry);
			num++;
		}
		return result;
	}

	private T WrapDbCall<T>(Func<T> function, out bool retry)
	{
		try
		{
			retry = false;
			return function();
		}
		catch (DbException ex)
		{
			ULS.SendTraceTag(8935501u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Could not open connection to database, retrying.", (Exception)ex));
			retry = !string.IsNullOrEmpty(routingConfigurationService.ConnectionString);
			WorkerMonitor.Sleep(TimeSpan.FromSeconds(10.0));
		}
		return default(T);
	}

	private void PollDatabaseForNewRoutingConfiguration(object o)
	{
		try
		{
			if (log.IsVerboseEnabled())
			{
				ULS.SendTraceTag(8935502u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Polling database for new routing configuration. Current timestamp is {0}", new object[1] { currentTimestamp }));
			}
			if (routingConfigurationService == null || string.IsNullOrEmpty(routingConfigurationService.ConnectionString))
			{
				return;
			}
			QueryRoutingDatabaseReader queryRoutingDatabaseReader = new QueryRoutingDatabaseReader(() => dbConnection.Connect(routingConfigurationService.ConnectionString), () => dbConnection.ForceReconnect(routingConfigurationService.ConnectionString));
			DateTime? dateTime = ReadFromDatabaseWithRetry(queryRoutingDatabaseReader.GetLatestSchemaTimestamp, shutdownCheck);
			if (dateTime.HasValue)
			{
				if (log.IsVerboseEnabled())
				{
					ULS.SendTraceTag(8935503u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Read timestamp from database: {0}", new object[1] { dateTime }));
				}
				if (!(dateTime > currentTimestamp))
				{
					return;
				}
				ULS.SendTraceTag(8935505u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Timestamp from database is newer than current. Reading new routing configuration. Current: {0}, New: {1}", new object[2] { currentTimestamp, dateTime }));
				Tuple<IDictionary<Guid, IList<Tuple<string, IList<string>>>>, IDictionary<Guid, IList<Tuple<string, IList<string>>>>> tuple = ReadFromDatabaseWithRetry(queryRoutingDatabaseReader.ReadAllTargetEndpoints, shutdownCheck);
				if (tuple != null)
				{
					lock (mutex)
					{
						cachedIndexRoutingConfig = ConvertTable(tuple.Item1);
						cachedGraphRoutingConfig = ConvertTable(tuple.Item2);
					}
				}
				currentTimestamp = dateTime.Value;
			}
			else
			{
				ULS.SendTraceTag(8935504u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Could not read timestamp from database. Giving up.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(9196361u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, ex, "Uncaught exception while polling database: {0}", new object[1] { ex });
		}
		finally
		{
			if (shutdownCheck())
			{
				lock (configPollerMutex)
				{
					configPoller = null;
				}
			}
			else
			{
				configPoller.Change(300000, -1);
			}
		}
	}

	private IDictionary<Guid, IList<ConstellationInfo>> ConvertTable(IDictionary<Guid, IList<Tuple<string, IList<string>>>> table)
	{
		if (table == null)
		{
			return null;
		}
		Dictionary<Guid, IList<ConstellationInfo>> dictionary = new Dictionary<Guid, IList<ConstellationInfo>>();
		foreach (KeyValuePair<Guid, IList<Tuple<string, IList<string>>>> item in table)
		{
			dictionary[item.Key] = ((item.Value != null) ? item.Value.Select(delegate(Tuple<string, IList<string>> x)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				ConstellationInfo val = new ConstellationInfo();
				val.Name = x.Item1;
				val.Endpoints = x.Item2;
				return val;
			}).ToList() : null);
		}
		return dictionary;
	}
}
