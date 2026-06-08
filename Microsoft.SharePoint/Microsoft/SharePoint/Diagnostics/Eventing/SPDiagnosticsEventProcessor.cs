using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019BF RID: 6591
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDiagnosticsEventProcessor
	{
		// Token: 0x1700526B RID: 21099
		// (get) Token: 0x060109DC RID: 68060 RVA: 0x0065F3F9 File Offset: 0x0065D5F9
		// (set) Token: 0x060109DD RID: 68061 RVA: 0x0065F401 File Offset: 0x0065D601
		public SPDiagnosticDataStore DataStore { get; set; }

		// Token: 0x060109DE RID: 68062 RVA: 0x0065F40C File Offset: 0x0065D60C
		public SPDiagnosticsEventProcessor(RealTimeETWTraceSource source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			this.traceSource = source;
			this.traceParser = new SharePointDiagnosticsProviderTraceEventParser(this.traceSource);
			this.traceParser.SPMonitoredScopeStart += this.ProcessScopeStart;
			this.traceParser.SPMonitoredScopeStop += this.ProcessScopeEnd;
			this.traceParser.SPDiagnosticsDataEvent += this.ProcessScopeData;
		}

		// Token: 0x060109DF RID: 68063 RVA: 0x0065F4C9 File Offset: 0x0065D6C9
		public void Start()
		{
			ThreadPool.QueueUserWorkItem(delegate(object param0)
			{
				this.DataPushRoutine();
			});
			this.traceSource.Process();
		}

		// Token: 0x060109E0 RID: 68064 RVA: 0x0065F4EC File Offset: 0x0065D6EC
		public void ProcessScopeStart(SPMonitorScopeStartTraceData scopeStart)
		{
			if (scopeStart == null || scopeStart.ActivityId == Guid.Empty)
			{
				return;
			}
			ULS.SendTraceTag(2373539U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Receive Scope Start event Name :{0} Correlation Id: {1}, Scope Id: {2} Parent Id {3}", new object[] { scopeStart.Name, scopeStart.ActivityId, scopeStart.Id, scopeStart.ParentId });
			this.EnsureScopeCacheSize();
			SPMonitoredScopeData spmonitoredScopeData = new SPMonitoredScopeData();
			spmonitoredScopeData.Name = scopeStart.Name;
			spmonitoredScopeData.CorrelationId = scopeStart.ActivityId;
			spmonitoredScopeData.Id = scopeStart.Id;
			spmonitoredScopeData.ParentId = scopeStart.ParentId;
			spmonitoredScopeData.StartTimeUtc = scopeStart.TimeStamp.ToUniversalTime();
			spmonitoredScopeData.EndTimeUtc = SPDiagnosticsEventProcessor.UTCMINTIME;
			try
			{
				SPDiagnosticsEventProcessor.ScopeKey scopeKey = new SPDiagnosticsEventProcessor.ScopeKey(spmonitoredScopeData);
				if (!this.scopeDict.ContainsKey(scopeKey))
				{
					this.scopeDict.Add(scopeKey, spmonitoredScopeData);
					IList<SPDiagnosticsEventProcessor.ScopeKey> list;
					if (this.scopeKeyDict.TryGetValue(spmonitoredScopeData.CorrelationId, out list))
					{
						list.Add(scopeKey);
					}
					else
					{
						list = new List<SPDiagnosticsEventProcessor.ScopeKey> { scopeKey };
						this.scopeKeyDict.Add(spmonitoredScopeData.CorrelationId, list);
					}
				}
				else
				{
					ULS.SendTraceTag(267152U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Found duplicated start event with correlation id {0}, scope id {1}", new object[] { scopeKey.CorrelationId, scopeKey.ScopeId });
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1802057583U, ULSCatBase.msoulscat_Unknown, ex);
			}
		}

		// Token: 0x060109E1 RID: 68065 RVA: 0x0065F690 File Offset: 0x0065D890
		public void ProcessScopeEnd(SPMonitoredScopeStopTraceData scopeStop)
		{
			if (scopeStop == null || scopeStop.ActivityId == Guid.Empty)
			{
				return;
			}
			ULS.SendTraceTag(2373568U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Receive Scope Stop event Name :{0} Correlation Id: {1}, Scope Id: {2}", new object[] { scopeStop.Name, scopeStop.ActivityId, scopeStop.Id });
			SPMonitoredScopeData spmonitoredScopeData;
			if (this.scopeDict.TryGetValue(new SPDiagnosticsEventProcessor.ScopeKey(scopeStop.ActivityId, scopeStop.Id), out spmonitoredScopeData))
			{
				spmonitoredScopeData.EndTimeUtc = scopeStop.TimeStamp.ToUniversalTime();
				if (spmonitoredScopeData.ParentId == -1L)
				{
					this.PushDataToStore(spmonitoredScopeData.CorrelationId);
					return;
				}
				if ((spmonitoredScopeData.Name.StartsWith("InitializeWcfServerOperation", StringComparison.Ordinal) || spmonitoredScopeData.Name.StartsWith("Request", StringComparison.Ordinal)) && spmonitoredScopeData.ParentId >> 20 != spmonitoredScopeData.Id >> 20)
				{
					this.PushDataToStore(spmonitoredScopeData.CorrelationId);
				}
			}
		}

		// Token: 0x060109E2 RID: 68066 RVA: 0x0065F788 File Offset: 0x0065D988
		public void ProcessScopeData(SPDiagnosticsDataTraceData scopeData)
		{
			if (scopeData == null || scopeData.ActivityId == Guid.Empty)
			{
				return;
			}
			ULS.SendTraceTag(2373569U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Receive Diagnostics Data Name :{0} Value: {1}", new object[] { scopeData.Name, scopeData.Value });
			SPDiagnosticsData spdiagnosticsData = new SPDiagnosticsData();
			spdiagnosticsData.CorrelationId = scopeData.ActivityId;
			spdiagnosticsData.ScopeId = scopeData.ScopeId;
			spdiagnosticsData.Name = scopeData.Name;
			spdiagnosticsData.Value = scopeData.Value;
			spdiagnosticsData.TimeStampUtc = scopeData.TimeStamp.ToUniversalTime();
			SPDiagnosticsEventProcessor.ScopeKey scopeKey = new SPDiagnosticsEventProcessor.ScopeKey(spdiagnosticsData.CorrelationId, spdiagnosticsData.ScopeId);
			if (this.scopeDict.ContainsKey(scopeKey))
			{
				IList<SPDiagnosticsData> list;
				if (this.diagnosticsDataDict.TryGetValue(scopeKey, out list))
				{
					list.Add(spdiagnosticsData);
					return;
				}
				List<SPDiagnosticsData> list2 = new List<SPDiagnosticsData> { spdiagnosticsData };
				this.diagnosticsDataDict.Add(scopeKey, list2);
			}
		}

		// Token: 0x060109E3 RID: 68067 RVA: 0x0065F884 File Offset: 0x0065DA84
		private void PushDataToStore(Guid correlationId)
		{
			IList<SPDiagnosticsEventProcessor.ScopeKey> list = this.scopeKeyDict[correlationId];
			List<SPMonitoredScopeData> list2 = new List<SPMonitoredScopeData>();
			List<SPDiagnosticsEventProcessor.ScopeKey> list3 = new List<SPDiagnosticsEventProcessor.ScopeKey>();
			foreach (SPDiagnosticsEventProcessor.ScopeKey scopeKey in list)
			{
				SPMonitoredScopeData spmonitoredScopeData = this.scopeDict[scopeKey];
				if (spmonitoredScopeData.EndTimeUtc != SPDiagnosticsEventProcessor.UTCMINTIME)
				{
					if (this.diagnosticsDataDict.ContainsKey(scopeKey))
					{
						spmonitoredScopeData.DiagnosticsData = this.diagnosticsDataDict[scopeKey] as List<SPDiagnosticsData>;
					}
					list2.Add(spmonitoredScopeData);
					this.scopeDict.Remove(scopeKey);
					this.diagnosticsDataDict.Remove(scopeKey);
				}
				else
				{
					list3.Add(scopeKey);
				}
			}
			this.scopeKeyDict[correlationId] = list3;
			if (this.DataStore != null && list2.Count > 0)
			{
				if (this.dataStoreQueue.Count < 50)
				{
					this.dataStoreQueue.Enqueue(list2);
					return;
				}
				ULS.SendTraceTag(1066061U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Too many diagnostics data are pending to push the data store. Have to drop this one correlation id:{0}", new object[] { correlationId });
			}
		}

		// Token: 0x060109E4 RID: 68068 RVA: 0x0065F9BC File Offset: 0x0065DBBC
		private void DataPushRoutine()
		{
			if (this.DataStore == null)
			{
				return;
			}
			for (;;)
			{
				List<SPMonitoredScopeData> list;
				if (this.dataStoreQueue.Count <= 0)
				{
					Thread.Sleep(100);
				}
				else if (this.dataStoreQueue.TryDequeue(out list))
				{
					try
					{
						ULS.SendTraceTag(640593U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Push Diagnostics data for correlation id {0} to store. Scope count is {1}", new object[]
						{
							(list.Count > 0) ? list[0].CorrelationId : Guid.Empty,
							list.Count
						});
						this.DataStore.Add(list);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1802057584U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Fail to write to the data store {0} {1}", new object[] { ex.Message, ex.StackTrace });
					}
				}
			}
		}

		// Token: 0x060109E5 RID: 68069 RVA: 0x0065FAA8 File Offset: 0x0065DCA8
		private void EnsureScopeCacheSize()
		{
			DateTime utcNow = DateTime.UtcNow;
			if (this.lastCacheCheckTimeUtc.AddMinutes(5.0) > utcNow)
			{
				return;
			}
			this.lastCacheCheckTimeUtc = utcNow;
			ULS.SendTraceTag(1108064U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Diagnostics data held in memory. We have {0} scopes {1} data", new object[]
			{
				this.scopeDict.Count,
				this.diagnosticsDataDict.Count
			});
			List<SPDiagnosticsEventProcessor.ScopeKey> list = new List<SPDiagnosticsEventProcessor.ScopeKey>();
			foreach (KeyValuePair<SPDiagnosticsEventProcessor.ScopeKey, SPMonitoredScopeData> keyValuePair in this.scopeDict)
			{
				if (keyValuePair.Value.StartTimeUtc.AddMinutes(10.0) < utcNow)
				{
					list.Add(keyValuePair.Key);
				}
			}
			ULS.SendTraceTag(1108065U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Remove {0} scopes and its data", new object[] { list.Count });
			foreach (SPDiagnosticsEventProcessor.ScopeKey scopeKey in list)
			{
				this.scopeDict.Remove(scopeKey);
				this.scopeKeyDict.Remove(scopeKey.CorrelationId);
				this.diagnosticsDataDict.Remove(scopeKey);
			}
		}

		// Token: 0x0400AA42 RID: 43586
		private const int MAXQUEUESIZE = 50;

		// Token: 0x0400AA43 RID: 43587
		private Dictionary<SPDiagnosticsEventProcessor.ScopeKey, SPMonitoredScopeData> scopeDict = new Dictionary<SPDiagnosticsEventProcessor.ScopeKey, SPMonitoredScopeData>();

		// Token: 0x0400AA44 RID: 43588
		private Dictionary<SPDiagnosticsEventProcessor.ScopeKey, IList<SPDiagnosticsData>> diagnosticsDataDict = new Dictionary<SPDiagnosticsEventProcessor.ScopeKey, IList<SPDiagnosticsData>>();

		// Token: 0x0400AA45 RID: 43589
		private Dictionary<Guid, IList<SPDiagnosticsEventProcessor.ScopeKey>> scopeKeyDict = new Dictionary<Guid, IList<SPDiagnosticsEventProcessor.ScopeKey>>();

		// Token: 0x0400AA46 RID: 43590
		private RealTimeETWTraceSource traceSource;

		// Token: 0x0400AA47 RID: 43591
		private SharePointDiagnosticsProviderTraceEventParser traceParser;

		// Token: 0x0400AA48 RID: 43592
		private static DateTime UTCMINTIME = new DateTime(0L, DateTimeKind.Utc);

		// Token: 0x0400AA49 RID: 43593
		private ConcurrentQueue<List<SPMonitoredScopeData>> dataStoreQueue = new ConcurrentQueue<List<SPMonitoredScopeData>>();

		// Token: 0x0400AA4A RID: 43594
		private DateTime lastCacheCheckTimeUtc = SPDiagnosticsEventProcessor.UTCMINTIME;

		// Token: 0x020019C0 RID: 6592
		public struct ScopeKey : IEquatable<SPDiagnosticsEventProcessor.ScopeKey>
		{
			// Token: 0x060109E8 RID: 68072 RVA: 0x0065FC43 File Offset: 0x0065DE43
			public ScopeKey(Guid correlationId, long scopeId)
			{
				this.CorrelationId = correlationId;
				this.ScopeId = scopeId;
			}

			// Token: 0x060109E9 RID: 68073 RVA: 0x0065FC53 File Offset: 0x0065DE53
			public ScopeKey(SPMonitoredScopeData data)
			{
				this.CorrelationId = data.CorrelationId;
				this.ScopeId = data.Id;
			}

			// Token: 0x060109EA RID: 68074 RVA: 0x0065FC6D File Offset: 0x0065DE6D
			public static bool operator ==(SPDiagnosticsEventProcessor.ScopeKey a, SPDiagnosticsEventProcessor.ScopeKey b)
			{
				return a.Equals(b);
			}

			// Token: 0x060109EB RID: 68075 RVA: 0x0065FC77 File Offset: 0x0065DE77
			public static bool operator !=(SPDiagnosticsEventProcessor.ScopeKey a, SPDiagnosticsEventProcessor.ScopeKey b)
			{
				return !a.Equals(b);
			}

			// Token: 0x060109EC RID: 68076 RVA: 0x0065FC84 File Offset: 0x0065DE84
			public override bool Equals(object obj)
			{
				bool flag = false;
				if (obj is SPDiagnosticsEventProcessor.ScopeKey)
				{
					SPDiagnosticsEventProcessor.ScopeKey scopeKey = (SPDiagnosticsEventProcessor.ScopeKey)obj;
					flag = this.CorrelationId == scopeKey.CorrelationId && this.ScopeId == scopeKey.ScopeId;
				}
				return flag;
			}

			// Token: 0x060109ED RID: 68077 RVA: 0x0065FCCA File Offset: 0x0065DECA
			public bool Equals(SPDiagnosticsEventProcessor.ScopeKey key)
			{
				return this.CorrelationId == key.CorrelationId && this.ScopeId == key.ScopeId;
			}

			// Token: 0x060109EE RID: 68078 RVA: 0x0065FCF1 File Offset: 0x0065DEF1
			public override int GetHashCode()
			{
				return this.CorrelationId.GetHashCode() ^ this.ScopeId.GetHashCode();
			}

			// Token: 0x0400AA4C RID: 43596
			public Guid CorrelationId;

			// Token: 0x0400AA4D RID: 43597
			public long ScopeId;
		}
	}
}
