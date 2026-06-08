using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDiagnosticsEventProcessor
{
	public struct ScopeKey : IEquatable<ScopeKey>
	{
		public Guid CorrelationId;

		public long ScopeId;

		public ScopeKey(Guid correlationId, long scopeId)
		{
			CorrelationId = correlationId;
			ScopeId = scopeId;
		}

		public ScopeKey(SPMonitoredScopeData data)
		{
			CorrelationId = data.CorrelationId;
			ScopeId = data.Id;
		}

		public static bool operator ==(ScopeKey a, ScopeKey b)
		{
			return a.Equals(b);
		}

		public static bool operator !=(ScopeKey a, ScopeKey b)
		{
			return !a.Equals(b);
		}

		public override bool Equals(object obj)
		{
			bool result = false;
			if (obj is ScopeKey scopeKey)
			{
				result = CorrelationId == scopeKey.CorrelationId && ScopeId == scopeKey.ScopeId;
			}
			return result;
		}

		public bool Equals(ScopeKey key)
		{
			if (CorrelationId == key.CorrelationId)
			{
				return ScopeId == key.ScopeId;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return CorrelationId.GetHashCode() ^ ScopeId.GetHashCode();
		}
	}

	private const int MAXQUEUESIZE = 50;

	private Dictionary<ScopeKey, SPMonitoredScopeData> scopeDict = new Dictionary<ScopeKey, SPMonitoredScopeData>();

	private Dictionary<ScopeKey, IList<SPDiagnosticsData>> diagnosticsDataDict = new Dictionary<ScopeKey, IList<SPDiagnosticsData>>();

	private Dictionary<Guid, IList<ScopeKey>> scopeKeyDict = new Dictionary<Guid, IList<ScopeKey>>();

	private RealTimeETWTraceSource traceSource;

	private SharePointDiagnosticsProviderTraceEventParser traceParser;

	private static DateTime UTCMINTIME = new DateTime(0L, DateTimeKind.Utc);

	private ConcurrentQueue<List<SPMonitoredScopeData>> dataStoreQueue = new ConcurrentQueue<List<SPMonitoredScopeData>>();

	private DateTime lastCacheCheckTimeUtc = UTCMINTIME;

	public SPDiagnosticDataStore DataStore { get; set; }

	public SPDiagnosticsEventProcessor(RealTimeETWTraceSource source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		traceSource = source;
		traceParser = new SharePointDiagnosticsProviderTraceEventParser(traceSource);
		traceParser.SPMonitoredScopeStart += ProcessScopeStart;
		traceParser.SPMonitoredScopeStop += ProcessScopeEnd;
		traceParser.SPDiagnosticsDataEvent += ProcessScopeData;
	}

	public void Start()
	{
		ThreadPool.QueueUserWorkItem(delegate
		{
			DataPushRoutine();
		});
		traceSource.Process();
	}

	public void ProcessScopeStart(SPMonitorScopeStartTraceData scopeStart)
	{
		if (scopeStart == null || scopeStart.ActivityId == Guid.Empty)
		{
			return;
		}
		ULS.SendTraceTag(2373539u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Receive Scope Start event Name :{0} Correlation Id: {1}, Scope Id: {2} Parent Id {3}", scopeStart.Name, scopeStart.ActivityId, scopeStart.Id, scopeStart.ParentId);
		EnsureScopeCacheSize();
		SPMonitoredScopeData sPMonitoredScopeData = new SPMonitoredScopeData();
		sPMonitoredScopeData.Name = scopeStart.Name;
		sPMonitoredScopeData.CorrelationId = scopeStart.ActivityId;
		sPMonitoredScopeData.Id = scopeStart.Id;
		sPMonitoredScopeData.ParentId = scopeStart.ParentId;
		sPMonitoredScopeData.StartTimeUtc = scopeStart.TimeStamp.ToUniversalTime();
		sPMonitoredScopeData.EndTimeUtc = UTCMINTIME;
		try
		{
			ScopeKey scopeKey = new ScopeKey(sPMonitoredScopeData);
			if (!scopeDict.ContainsKey(scopeKey))
			{
				scopeDict.Add(scopeKey, sPMonitoredScopeData);
				if (scopeKeyDict.TryGetValue(sPMonitoredScopeData.CorrelationId, out var value))
				{
					value.Add(scopeKey);
					return;
				}
				List<ScopeKey> list = new List<ScopeKey>();
				list.Add(scopeKey);
				value = list;
				scopeKeyDict.Add(sPMonitoredScopeData.CorrelationId, value);
			}
			else
			{
				ULS.SendTraceTag(267152u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Found duplicated start event with correlation id {0}, scope id {1}", scopeKey.CorrelationId, scopeKey.ScopeId);
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(1802057583u, ULSCatBase.msoulscat_Unknown, ex);
		}
	}

	public void ProcessScopeEnd(SPMonitoredScopeStopTraceData scopeStop)
	{
		if (scopeStop == null || scopeStop.ActivityId == Guid.Empty)
		{
			return;
		}
		ULS.SendTraceTag(2373568u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Receive Scope Stop event Name :{0} Correlation Id: {1}, Scope Id: {2}", scopeStop.Name, scopeStop.ActivityId, scopeStop.Id);
		if (scopeDict.TryGetValue(new ScopeKey(scopeStop.ActivityId, scopeStop.Id), out var value))
		{
			value.EndTimeUtc = scopeStop.TimeStamp.ToUniversalTime();
			if (value.ParentId == -1)
			{
				PushDataToStore(value.CorrelationId);
			}
			else if ((value.Name.StartsWith("InitializeWcfServerOperation", StringComparison.Ordinal) || value.Name.StartsWith("Request", StringComparison.Ordinal)) && value.ParentId >> 20 != value.Id >> 20)
			{
				PushDataToStore(value.CorrelationId);
			}
		}
	}

	public void ProcessScopeData(SPDiagnosticsDataTraceData scopeData)
	{
		if (scopeData == null || scopeData.ActivityId == Guid.Empty)
		{
			return;
		}
		ULS.SendTraceTag(2373569u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Receive Diagnostics Data Name :{0} Value: {1}", scopeData.Name, scopeData.Value);
		SPDiagnosticsData sPDiagnosticsData = new SPDiagnosticsData();
		sPDiagnosticsData.CorrelationId = scopeData.ActivityId;
		sPDiagnosticsData.ScopeId = scopeData.ScopeId;
		sPDiagnosticsData.Name = scopeData.Name;
		sPDiagnosticsData.Value = scopeData.Value;
		sPDiagnosticsData.TimeStampUtc = scopeData.TimeStamp.ToUniversalTime();
		ScopeKey key = new ScopeKey(sPDiagnosticsData.CorrelationId, sPDiagnosticsData.ScopeId);
		if (scopeDict.ContainsKey(key))
		{
			if (diagnosticsDataDict.TryGetValue(key, out var value))
			{
				value.Add(sPDiagnosticsData);
				return;
			}
			List<SPDiagnosticsData> list = new List<SPDiagnosticsData>();
			list.Add(sPDiagnosticsData);
			List<SPDiagnosticsData> value2 = list;
			diagnosticsDataDict.Add(key, value2);
		}
	}

	private void PushDataToStore(Guid correlationId)
	{
		IList<ScopeKey> list = scopeKeyDict[correlationId];
		List<SPMonitoredScopeData> list2 = new List<SPMonitoredScopeData>();
		List<ScopeKey> list3 = new List<ScopeKey>();
		foreach (ScopeKey item in list)
		{
			SPMonitoredScopeData sPMonitoredScopeData = scopeDict[item];
			if (sPMonitoredScopeData.EndTimeUtc != UTCMINTIME)
			{
				if (diagnosticsDataDict.ContainsKey(item))
				{
					sPMonitoredScopeData.DiagnosticsData = diagnosticsDataDict[item] as List<SPDiagnosticsData>;
				}
				list2.Add(sPMonitoredScopeData);
				scopeDict.Remove(item);
				diagnosticsDataDict.Remove(item);
			}
			else
			{
				list3.Add(item);
			}
		}
		scopeKeyDict[correlationId] = list3;
		if (DataStore != null && list2.Count > 0)
		{
			if (dataStoreQueue.Count < 50)
			{
				dataStoreQueue.Enqueue(list2);
				return;
			}
			ULS.SendTraceTag(1066061u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Too many diagnostics data are pending to push the data store. Have to drop this one correlation id:{0}", correlationId);
		}
	}

	private void DataPushRoutine()
	{
		if (DataStore == null)
		{
			return;
		}
		while (true)
		{
			if (dataStoreQueue.Count > 0)
			{
				if (dataStoreQueue.TryDequeue(out var result))
				{
					try
					{
						ULS.SendTraceTag(640593u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Push Diagnostics data for correlation id {0} to store. Scope count is {1}", (result.Count > 0) ? result[0].CorrelationId : Guid.Empty, result.Count);
						DataStore.Add(result);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1802057584u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Fail to write to the data store {0} {1}", ex.Message, ex.StackTrace);
					}
				}
			}
			else
			{
				Thread.Sleep(100);
			}
		}
	}

	private void EnsureScopeCacheSize()
	{
		DateTime utcNow = DateTime.UtcNow;
		if (lastCacheCheckTimeUtc.AddMinutes(5.0) > utcNow)
		{
			return;
		}
		lastCacheCheckTimeUtc = utcNow;
		ULS.SendTraceTag(1108064u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Diagnostics data held in memory. We have {0} scopes {1} data", scopeDict.Count, diagnosticsDataDict.Count);
		List<ScopeKey> list = new List<ScopeKey>();
		foreach (KeyValuePair<ScopeKey, SPMonitoredScopeData> item in scopeDict)
		{
			if (item.Value.StartTimeUtc.AddMinutes(10.0) < utcNow)
			{
				list.Add(item.Key);
			}
		}
		ULS.SendTraceTag(1108065u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Remove {0} scopes and its data", list.Count);
		foreach (ScopeKey item2 in list)
		{
			scopeDict.Remove(item2);
			scopeKeyDict.Remove(item2.CorrelationId);
			diagnosticsDataDict.Remove(item2);
		}
	}
}
