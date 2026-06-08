using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200209D RID: 8349
	internal class SPPerformanceCounterAgent : IDisposable
	{
		// Token: 0x17006269 RID: 25193
		// (get) Token: 0x06014861 RID: 84065 RVA: 0x007F1E28 File Offset: 0x007F0028
		public static SPPerformanceCounterAgent Current
		{
			get
			{
				SPMemoryInspector.Initialize();
				SPLongRunningRequestMonitor.Initialize();
				return SPProcessContext.Current.Get<SPPerformanceCounterAgent>();
			}
		}

		// Token: 0x06014862 RID: 84066 RVA: 0x007F1E40 File Offset: 0x007F0040
		public SPPerformanceCounterAgent()
		{
			try
			{
				this.SpawnMonitorThread();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680897138U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Fail to create performance counter collection with error {0}.", new object[] { ex.Message });
			}
		}

		// Token: 0x06014863 RID: 84067 RVA: 0x007F1EA0 File Offset: 0x007F00A0
		public void Dispose()
		{
			if (this.m_PerfmonInstance != null)
			{
				this.m_PerfmonInstance.Dispose();
			}
		}

		// Token: 0x1700626A RID: 25194
		// (get) Token: 0x06014864 RID: 84068 RVA: 0x007F1EB5 File Offset: 0x007F00B5
		public string PerfmonCounterInstanceName
		{
			get
			{
				return this.m_InstanceName;
			}
		}

		// Token: 0x06014865 RID: 84069 RVA: 0x007F1EBD File Offset: 0x007F00BD
		private bool IsIgnoredProcess(string processName)
		{
			return processName.StartsWith("noderunner", StringComparison.OrdinalIgnoreCase) || processName.StartsWith("hostcontrollerservice", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06014866 RID: 84070 RVA: 0x007F1EDC File Offset: 0x007F00DC
		private void SpawnMonitorThread()
		{
			bool flag = AppDomain.CurrentDomain.IsDefaultAppDomain();
			string processName = SPSecurity.ProcessName;
			bool flag2 = SPSecurity.CurrentProcessIsWebServer();
			bool flag3 = SPSecurity.CurrentProcessIsTimerService();
			if (this.IsIgnoredProcess(processName))
			{
				ULS.SendTraceTag(6693151U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not starting SPPerfCounterMonitor in process {0}. Callstack: {1}", new object[]
				{
					processName,
					SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium)
				});
				return;
			}
			if (flag3)
			{
				SPRegularCpuMonitor.FUpdateConfig();
				SPAuditSequenceNumberAgent.LocalAgent.AutoRetryStart();
			}
			if (flag2 && flag)
			{
				ULS.SendTraceTag(1680897139U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Try to start performance counter collection in default domain of w3wp. Skip it. Callstack: {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium) });
				return;
			}
			if (!flag2 && !flag && flag3)
			{
				ULS.SendTraceTag(1680897140U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Try to start performance counter collection in another app domain of {0}. Skip it", new object[] { processName });
				return;
			}
			SPNonAuditSequenceNumberAgent.LocalAgent.AutoRetryStart();
			this.m_PerfmonThread = new Thread(new ThreadStart(this.UpdateSharePointPerfmonCounters));
			this.m_PerfmonThread.Name = "SPPerformanceCounterAgent";
			this.m_PerfmonThread.IsBackground = true;
			this.m_PerfmonThread.Start();
		}

		// Token: 0x06014867 RID: 84071 RVA: 0x007F2008 File Offset: 0x007F0208
		private void RecordProcessBoot()
		{
			string processName = SPSecurity.ProcessName;
			string text = (processName.StartsWith("w3wp", StringComparison.OrdinalIgnoreCase) ? SPUtility.GetApplicationPoolName() : "N/A");
			int id = Process.GetCurrentProcess().Id;
			string friendlyName = AppDomain.CurrentDomain.FriendlyName;
			int id2 = AppDomain.CurrentDomain.Id;
			string commandLine = Environment.CommandLine;
			ULS.WaitForInitialization(30000);
			ULS.SendTraceTag(5904011U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Process [{0}] app pool name [{1}] starting, Process ID [{2}], App Domain Name and ID [{3}], [{4}]; Cmdline [{5}]", new object[] { processName, text, id, friendlyName, id2, commandLine });
			ULSEvent.eventProcessBoot.Send(processName, text, id, friendlyName, id2, commandLine);
		}

		// Token: 0x06014868 RID: 84072 RVA: 0x007F20C8 File Offset: 0x007F02C8
		private void UpdateSharePointPerfmonCounters()
		{
			this.RecordProcessBoot();
			using (SPTaskUsageAggregatedMonitoredScope sptaskUsageAggregatedMonitoredScope = new SPTaskUsageAggregatedMonitoredScope(null, "SharePoint PerfMon Counters Refresh Scope", TraceSeverity.VerboseEx))
			{
				for (;;)
				{
					sptaskUsageAggregatedMonitoredScope.Start();
					try
					{
						try
						{
							using (SPRequestAny requestAny = SPFarm.RequestAny)
							{
								int num = SPPerformanceCounterAgent.MonitoredCounts.Length;
								ulong[] array = new ulong[num];
								int num2 = 0;
								if (!requestAny.Request.CollectNativePerformanceCounters(out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++], out array[num2++]))
								{
									break;
								}
								array[num2++] = (ulong)SPCurrentOperationCounter.s_CurrentOperations;
								if (this.m_PerfmonInstance == null)
								{
									this.SetupPerfmonCounterInstances();
								}
								for (int i = 0; i < num; i++)
								{
									try
									{
										this.m_PerfmonInstance.PerfmonSet(SPPerformanceCounterAgent.MonitoredCounts[i], (long)array[i]);
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(1768514416U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to update the value of a system performance counter.  The following exception was thrown: {0}", new object[] { ex.ToString() });
									}
								}
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(1622746U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to update the value of a system performance counter.  The following exception was thrown: {0}", new object[] { ex2.ToString() });
						}
						if (SPPerformanceCounterAgent.m_IsIISWorkerProcess)
						{
							this.UpdateIISWorkerProcessCounters();
						}
						this.UpdateEventReceiversCounters();
						this.UpdateDatabaseCounters();
						this.UpdateSPXmlDocCacheCounters();
						this.UpdateServerHealthScoreCounters();
						this.UpdateConfigPerfCounters();
						this.UpdateSPSiteCacheCounters();
						if (!this.m_HasWrittenPid)
						{
							try
							{
								this.m_PerfmonInstance.PerfmonSet(PCID.Process_ID, (long)SPSecurity.ProcessId);
								this.m_HasWrittenPid = true;
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(892744546U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to update the value of a system performance counter.  The following exception was thrown: {0}", new object[] { ex3.ToString() });
							}
						}
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(1717974385U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to update the value of a system performance counter.  The following exception was thrown: {0}", new object[] { ex4.ToString() });
					}
					sptaskUsageAggregatedMonitoredScope.Stop();
					Thread.Sleep(1000);
				}
			}
		}

		// Token: 0x06014869 RID: 84073 RVA: 0x007F2418 File Offset: 0x007F0618
		private void UpdateIISWorkerProcessCounters()
		{
			this.UpdateIISWorkerProcessMonitoredCounters();
			this.UpdateIISWorkerProcessAuditCounters();
		}

		// Token: 0x0601486A RID: 84074 RVA: 0x007F2428 File Offset: 0x007F0628
		private void UpdateIISWorkerProcessMonitoredCounters()
		{
			int num = SPPerformanceCounterAgent.IISWorkerProcessMonitoredCounts.Length;
			ulong[] array = new ulong[num];
			SPRequestsProfiler local = SPRequestsProfiler.Local;
			int num2 = 0;
			array[num2++] = (ulong)local.IncomingRate;
			array[num2++] = (ulong)local.RejectRate;
			array[num2++] = (ulong)local.ResponseTime;
			array[num2++] = (ulong)local.ResponsedRate;
			array[num2++] = (ulong)local.NumOfConcurrentRequest;
			array[num2++] = (ulong)local.NumOfThrottledRequest;
			array[num2++] = (ulong)local.RequestUsageCount;
			array[num2++] = (ulong)local.UserEngagementUsageCount;
			array[num2++] = (ulong)local.AuditingEventRecordCount;
			for (int i = 0; i < num; i++)
			{
				try
				{
					this.m_PerfmonInstance.PerfmonSet(SPPerformanceCounterAgent.IISWorkerProcessMonitoredCounts[i], (long)array[i]);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1701984054U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to update the value of a system performance counter.  The following exception was thrown: {0}", new object[] { ex.ToString() });
				}
			}
			local.Reset();
		}

		// Token: 0x0601486B RID: 84075 RVA: 0x007F2538 File Offset: 0x007F0738
		private void UpdateIISWorkerProcessAuditCounters()
		{
			this.UpdateIISWorkerProcessAuditEventTypeCounters();
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose))
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				this.UpdateIISWorkerProcessPersistedAuditEventCounters();
				ULS.SendTraceTag(19670668U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Updating persisted audit counter, and associated perf counter, took {0} milliseconds", new object[] { stopwatch.ElapsedMilliseconds });
				return;
			}
			this.UpdateIISWorkerProcessPersistedAuditEventCounters();
		}

		// Token: 0x0601486C RID: 84076 RVA: 0x007F25A4 File Offset: 0x007F07A4
		private void UpdateIISWorkerProcessAuditEventTypeCounters()
		{
			SPRequestsProfiler local = SPRequestsProfiler.Local;
			foreach (KeyValuePair<string, int> keyValuePair in local.GetAuditingEventRecordCounts())
			{
				int num;
				if (!this.IISWorkerProcessAuditEventPerformanceCounterHandles.TryGetValue(keyValuePair.Key, out num))
				{
					try
					{
						num = ULS.PerfmonInstanceCreate(SPPerformanceCounterAgent.IISWorkerProcessAuditingEvents, keyValuePair.Key);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(18953807U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Unexpected, "Unable to retrieve a handle for a performance counter.  The following exception was thrown: {0}", new object[] { ex.ToString() });
						continue;
					}
					if (num <= 0)
					{
						ULS.SendTraceTag(18953808U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Unexpected, "PerfmonInstanceCreate returned invalid handle of {0}", new object[] { num });
						continue;
					}
					this.IISWorkerProcessAuditEventPerformanceCounterHandles.AddOrUpdate(keyValuePair.Key, num, (string k, int v) => v);
				}
				try
				{
					ULS.PerfmonInstanceSet(num, SPPerformanceCounterAgent.IISWorkerProcessAuditEventCountsByOperation, (long)keyValuePair.Value);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(18953809U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Unexpected, "Unable to update the value of the audit event performance counter for event type: {0}.  The following exception was thrown: {1}", new object[]
					{
						keyValuePair.Key,
						ex2.ToString()
					});
				}
			}
		}

		// Token: 0x0601486D RID: 84077 RVA: 0x007F2748 File Offset: 0x007F0948
		private void UpdateIISWorkerProcessPersistedAuditEventCounters()
		{
			if (!SPAuditSequenceNumberAgent.LocalAgent.IsRunning)
			{
				SPAuditSequenceNumberAgent.LocalAgent.Start();
			}
			int sequenceCount = SPAuditSequenceNumberAgent.LocalAgent.GetSequenceCount(DateTime.UtcNow);
			if (sequenceCount > 0)
			{
				try
				{
					this.m_PerfmonInstance.PerfmonSet(SPPerformanceCounterAgent.IISWorkerProcessAuditEventCount, (long)sequenceCount);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21608091U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to update the value of the persisted audit counter.  The following exception was thrown: {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x0601486E RID: 84078 RVA: 0x007F27D0 File Offset: 0x007F09D0
		private void UpdateEventReceiversCounters()
		{
			try
			{
				this.m_PerfmonInstance.PerfmonSet(PCID.RunningLocalEventReceivers_Count, (long)SPEventManager.RunningLocalEventReceiversCount);
				this.m_PerfmonInstance.PerfmonSet(PCID.RunningRemoteEventReceivers_Count, (long)SPEventManager.RunningRemoteEventReceiversCount);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1917018U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Unable to update the event receivers counters.  The following exception was thrown: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0601486F RID: 84079 RVA: 0x007F2848 File Offset: 0x007F0A48
		private void UpdateDatabaseCounters()
		{
			int queryCounts = SPSqlQueryCounter.QueryCounts;
			int queryTotalExecutingTime = SPSqlQueryCounter.QueryTotalExecutingTime;
			int finishedQueries = SPSqlQueryCounter.FinishedQueries;
			int num = ((finishedQueries == 0) ? 0 : (queryTotalExecutingTime / finishedQueries));
			try
			{
				this.m_PerfmonInstance.PerfmonSet(PCID.Execute_Sql_Count, (long)queryCounts);
				this.m_PerfmonInstance.PerfmonSet(PCID.Sql_Query_Time, (long)num);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892744548U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to update the value of a system performance counter.  The following exception was thrown: {0}", new object[] { ex.ToString() });
			}
			SPSqlQueryCounter.Reset();
		}

		// Token: 0x06014870 RID: 84080 RVA: 0x007F28DC File Offset: 0x007F0ADC
		private void UpdateSPXmlDocCacheCounters()
		{
			long num;
			long num2;
			long num3;
			long num4;
			long num5;
			long num6;
			long num7;
			long num8;
			long num9;
			long num10;
			long num11;
			SPXmlDocCache.GetCounters(out num, out num2, out num3, out num4, out num5, out num6, out num7, out num8, out num9, out num10, out num11);
			try
			{
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheLive_Count, num);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheLive_Size, num2);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheAlwaysLive_Count, num3);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheAlwaysLive_Size, num4);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheExpire_Count, num5);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheExpired_Size, num6);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheHit_Count, num7);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheMiss_Count, num8);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheGC_Count, num9);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheGC_Size, num10);
				this.m_PerfmonInstance.PerfmonSet(PCID.ObjectCacheResurrected_Count, num11);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647600228U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to update the Xml doc cache performance counters.  The following exception was thrown: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06014871 RID: 84081 RVA: 0x007F2A08 File Offset: 0x007F0C08
		private void UpdateServerHealthScoreCounters()
		{
			try
			{
				if (SPRequestModule.PerformanceInspector != null)
				{
					this.m_PerfmonInstance.PerfmonSet(PCID.HealthScore, (long)SPRequestModule.PerformanceInspector.HealthScore);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1896673U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to update the Server Health Score performance counter.  The following exception was thrown: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06014872 RID: 84082 RVA: 0x007F2A74 File Offset: 0x007F0C74
		private void UpdateConfigPerfCounters()
		{
			try
			{
				long num;
				long num2;
				long num3;
				long num4;
				long num5;
				long num6;
				long num7;
				long num8;
				long num9;
				long num10;
				long num11;
				long num12;
				long num13;
				long num14;
				long num15;
				long num16;
				long num17;
				long num18;
				long num19;
				long num20;
				long num21;
				SPConfigurationDatabase.GetPerfCounters(out num, out num2, out num3, out num4, out num5, out num6, out num7, out num8, out num9, out num10, out num11, out num12, out num13, out num14, out num15, out num16, out num17, out num18, out num19, out num20, out num21);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigObjectFileCacheRead_Count, num2);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigObjectMemoryCacheRead_Count, num);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigObjectDBRead_Count, num3);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigCollectionFileCacheRead_Count, num5);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigCollectionMemoryCacheRead_Count, num4);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigCollectionDBRead_Count, num6);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigNameFileCacheRead_Count, num8);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigNameMemoryCacheRead_Count, num7);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigNameDBRead_Count, num9);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigObjectCacheClear_Count, num10);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigCollectionCacheClear_Count, num11);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigObjectFileUpdate_Count, num13);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigObjectMemoryUpdate_Count, num12);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigObjectDBUpdate_Count, num14);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigCollectionFileUpdate_Count, num16);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigCollectionMemoryUpdate_Count, num15);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigNameMemoryUpdate_Count, num17);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigTotalReadOperation_Count, num18);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigTotalSLAReadOperation_Count, num19);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigTotalWriteOperation_Count, num20);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigTotalSLAWriteOperation_Count, num21);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigObjectTotalDBRead_Count, num3);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigCollectionTotalDBRead_Count, num6);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigNameTotalDBRead_Count, num9);
				this.m_PerfmonInstance.PerfmonSet(PCID.ConfigObjectTotalDBUpdate_Count, num14);
				ULS.SendTraceTag(7673028U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.VerboseEx, "Updated Performance counters for config cache.{0},{1},{2},{3},{4},{5},{6},{7}", new object[] { num2, num, num3, num5, num4, num6, num7, num9 });
				ULS.SendTraceTag(7973003U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.VerboseEx, "Updated Write Performance counters for config cache.{0},{1},{2},{3},{4},{5},{6},{7}", new object[] { num10, num11, num13, num12, num14, num16, num15, num17 });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7673029U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose, "Unable to update the Config performance counter.  The following exception was thrown: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06014873 RID: 84083 RVA: 0x007F2DAC File Offset: 0x007F0FAC
		private void UpdateSPSiteCacheCounters()
		{
			try
			{
				long num;
				long num2;
				long num3;
				long num4;
				long num5;
				long num6;
				long num7;
				long num8;
				long num9;
				long num10;
				long num11;
				long num12;
				long num13;
				long num14;
				long num15;
				long num16;
				long num17;
				long num18;
				SPSiteCache.GetPerformanceCounters(out num, out num2, out num3, out num4, out num5, out num6, out num7, out num8, out num9, out num10, out num11, out num12, out num13, out num14, out num15, out num16, out num17, out num18);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupInMemCacheHit_Count, num);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupInMemCacheMiss_Count, num2);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupFileSysCacheHit_Count, num3);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupFileSysCacheMiss_Count, num4);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupDatabaseHit_Count, num5);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupDatabaseMiss_Count, num6);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupInMemCacheHit_Count, num7);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupInMemCacheMiss_Count, num8);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupFileSysCacheHit_Count, num9);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupFileSysCacheMiss_Count, num10);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupDatabaseHit_Count, num11);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupDatabaseMiss_Count, num12);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupInMemCacheHit_Count, num13);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupInMemCacheMiss_Count, num14);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupFileSysCacheHit_Count, num15);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupFileSysCacheMiss_Count, num16);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupDatabaseHit_Count, num17);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupDatabaseMiss_Count, num18);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupInMemCacheHit_PerSec, num);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupInMemCacheMiss_PerSec, num2);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupFileSysCacheHit_PerSec, num3);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupFileSysCacheMiss_PerSec, num4);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupDatabaseHit_PerSec, num5);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupDatabaseMiss_PerSec, num6);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupInMemCacheHit_PerSec, num7);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupInMemCacheMiss_PerSec, num8);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupFileSysCacheHit_PerSec, num9);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupFileSysCacheMiss_PerSec, num10);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupDatabaseHit_PerSec, num11);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupDatabaseMiss_PerSec, num12);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupInMemCacheHit_PerSec, num13);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupInMemCacheMiss_PerSec, num14);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupFileSysCacheHit_PerSec, num15);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupFileSysCacheMiss_PerSec, num16);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupDatabaseHit_PerSec, num17);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupDatabaseMiss_PerSec, num18);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupInMemCacheHit_Ratio, num);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupInMemCacheHit_RatioBase, num + num2);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupFileSysCacheHit_Ratio, num3);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupFileSysCacheHit_RatioBase, num3 + num4);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupDatabaseHit_Ratio, num5);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheSiteIdLookupDatabaseHit_RatioBase, num5 + num6);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupInMemCacheHit_Ratio, num7);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupInMemCacheHit_RatioBase, num7 + num8);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupFileSysCacheHit_Ratio, num9);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupFileSysCacheHit_RatioBase, num9 + num10);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupDatabaseHit_Ratio, num11);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheWebAppIdLookupDatabaseHit_RatioBase, num11 + num12);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupInMemCacheHit_Ratio, num13);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupInMemCacheHit_RatioBase, num13 + num14);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupFileSysCacheHit_Ratio, num15);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupFileSysCacheHit_RatioBase, num15 + num16);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupDatabaseHit_Ratio, num17);
				this.m_PerfmonInstance.PerfmonSet(PCID.SPSiteCacheHNSCLookupDatabaseHit_RatioBase, num17 + num18);
				ULS.SendTraceTag(18711907U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Updated Performance counters for SPSiteCache. totalSiteIdLookupInMemoryCacheHit: {0}, totalSiteIdLookupInMemoryCacheMiss: {1},\r\n                    totalSiteIdLookupFileSystemCacheHit: {2}, totalSiteIdLookupFileSystemCacheMiss: {3}, totalSiteIdLookupDatabaseHit: {4}, totalSiteIdLookupDatabaseMiss: {5}", new object[] { num, num2, num3, num4, num5, num6 });
				ULS.SendTraceTag(18711936U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Updated Performance counters for SPSiteCache. totalWebAppIdLookupInMemoryCacheHit: {0}, totalWebAppIdLookupInMemoryCacheMiss: {1},\r\n                    totalWebAppIdLookupFileSystemCacheHit: {2}, totalWebAppIdLookupFileSystemCacheMiss: {3}, totalWebAppIdLookupDatabaseHit: {4}, totalWebAppIdLookupDatabaseMiss: {5}", new object[] { num7, num8, num9, num10, num11, num12 });
				ULS.SendTraceTag(18711937U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Updated Performance counters for SPSiteCache. totalHNSCLookupInMemoryCacheHit: {0}, totalHNSCLookupInMemoryCacheMiss: {1},\r\n                    totalHNSCLookupFileSystemCacheHit: {2}, totalHNSCLookupFileSystemCacheMiss: {3}, totalHNSCLookupDatabaseHit: {4}, totalHNSCLookupDatabaseMiss: {5}", new object[] { num13, num14, num15, num16, num17, num18 });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18711938U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "UpdateSPSiteCacheCounters() failed with exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06014874 RID: 84084 RVA: 0x007F3334 File Offset: 0x007F1534
		private void SetupPerfmonCounterInstances()
		{
			if (this.m_PerfmonInstance == null)
			{
				if (this.m_InstanceName == null)
				{
					this.m_InstanceName = SPPerformanceCounterAgent.GetInstanceName();
				}
				this.m_PerfmonInstance = ULSPerfmonInstanceManager.GetInstance(POID.WSSInstance_Obj, this.m_InstanceName);
			}
		}

		// Token: 0x06014875 RID: 84085 RVA: 0x007F344C File Offset: 0x007F164C
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Assert, Impersonate = true)]
		internal static string GetInstanceName()
		{
			string instanceName = SPSecurity.ProcessName;
			if (SPSecurity.CurrentProcessIsWebServer())
			{
				SecurityContext.RunAsProcess(delegate
				{
					try
					{
						string text = SPUtility.GetApplicationPoolName();
						if (string.IsNullOrEmpty(text))
						{
							text = instanceName;
						}
						instanceName = string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[]
						{
							text,
							SPPerformanceCounterAgent.ProcessAppDomainName(AppDomain.CurrentDomain.FriendlyName)
						});
						if (instanceName.Length > 1024)
						{
							instanceName = instanceName.Substring(0, 1024);
						}
						instanceName = instanceName.Replace("/", "_");
						SPPerformanceCounterAgent.m_IsIISWorkerProcess = true;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1768514417U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to acquire the iis web site name for a w3wp process.  The following exception was thrown: {0}", new object[] { ex.ToString() });
					}
				});
			}
			else if (!SPSecurity.CurrentProcessIsTimerService())
			{
				instanceName = string.Format(CultureInfo.InvariantCulture, "{0}({1:X}-{2:X})", new object[]
				{
					instanceName,
					SPSecurity.ProcessId,
					AppDomain.CurrentDomain.Id
				});
			}
			ULS.SendTraceTag(8180316U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "instanceName: {0}", new object[] { instanceName });
			return instanceName;
		}

		// Token: 0x06014876 RID: 84086 RVA: 0x007F3504 File Offset: 0x007F1704
		private static string ProcessAppDomainName(string appDomainName)
		{
			string text = appDomainName;
			if (text.StartsWith("/LM/W3SVC", StringComparison.OrdinalIgnoreCase))
			{
				int num = text.LastIndexOf("-", StringComparison.OrdinalIgnoreCase);
				if (num > 0)
				{
					text = text.Substring(0, num);
					num = text.LastIndexOf("-", StringComparison.OrdinalIgnoreCase);
					if (num > 0)
					{
						text = text.Substring(0, num);
					}
				}
			}
			return text;
		}

		// Token: 0x0400D682 RID: 54914
		private static PCID[] MonitoredCounts = new PCID[]
		{
			PCID.GlobalHeapSize_Count,
			PCID.NativeHeap_Count,
			PCID.ActiveHeap_Count,
			PCID.NativeHeapSize_Count,
			PCID.TemplateCache_Size,
			PCID.TemplateCache_MaxSize,
			PCID.TemplateCacheXMLHit_Count,
			PCID.TemplateCacheXMLMiss_Count,
			PCID.TemplateCacheTotalHit_Count,
			PCID.TemplateCacheTotalMiss_Count,
			PCID.TemplateCacheRecordsAdded_Count,
			PCID.TemplateCacheRecordsCurrent_Count,
			PCID.TemplateCacheRecordsEvicted_Count,
			PCID.TemplateCacheRecord_Age,
			PCID.TemplateCacheScheduledTrim_Count,
			PCID.TemplateCacheLowMemoryTrim_Count,
			PCID.TemplateCacheRapidGrowthTrim_Count,
			PCID.SPThread_Count
		};

		// Token: 0x0400D683 RID: 54915
		private static PCID[] IISWorkerProcessMonitoredCounts = new PCID[]
		{
			PCID.IncomingRate_Count,
			PCID.RejectRate_Count,
			PCID.Response_Time,
			PCID.RespondedRate_Count,
			PCID.CurrentRequest_Count,
			PCID.ThrottledRequest_Count,
			PCID.RequestUsage_Count,
			PCID.UserEngagementUsage_Count,
			PCID.AuditingEventRecord_Count
		};

		// Token: 0x0400D684 RID: 54916
		private static POID IISWorkerProcessAuditingEvents = POID.AuditingEvents;

		// Token: 0x0400D685 RID: 54917
		private static PCID IISWorkerProcessAuditEventCountsByOperation = PCID.AuditEventCountsByOperation;

		// Token: 0x0400D686 RID: 54918
		private ConcurrentDictionary<string, int> IISWorkerProcessAuditEventPerformanceCounterHandles = new ConcurrentDictionary<string, int>();

		// Token: 0x0400D687 RID: 54919
		private static PCID IISWorkerProcessAuditEventCount = PCID.PersistedAuditEventCounts;

		// Token: 0x0400D688 RID: 54920
		private Thread m_PerfmonThread;

		// Token: 0x0400D689 RID: 54921
		private ULSPerfmonInstance m_PerfmonInstance;

		// Token: 0x0400D68A RID: 54922
		private bool m_HasWrittenPid;

		// Token: 0x0400D68B RID: 54923
		private static bool m_IsIISWorkerProcess;

		// Token: 0x0400D68C RID: 54924
		private string m_InstanceName;
	}
}
