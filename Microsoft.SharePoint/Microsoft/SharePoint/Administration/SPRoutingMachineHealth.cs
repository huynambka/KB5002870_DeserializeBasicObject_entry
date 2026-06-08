using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B0B RID: 2827
	internal class SPRoutingMachineHealth
	{
		// Token: 0x0600799D RID: 31133 RVA: 0x003826EC File Offset: 0x003808EC
		internal SPRoutingMachineHealth(SPRequestManagementSettings settings)
		{
			this.m_Settings = settings;
		}

		// Token: 0x0600799E RID: 31134 RVA: 0x00382744 File Offset: 0x00380944
		internal SPRoutingMachinePingData GetPingFailure(SPRoutingMachineInfo machine)
		{
			this.EnsureInitialized();
			SPRoutingMachinePingData sproutingMachinePingData = null;
			if (machine != null)
			{
				this.m_MachinePingData.TryGetValue(machine.Name, out sproutingMachinePingData);
			}
			return sproutingMachinePingData;
		}

		// Token: 0x0600799F RID: 31135 RVA: 0x00382778 File Offset: 0x00380978
		internal void EnsurePingFailure(SPRoutingMachineInfo machine)
		{
			this.EnsureInitialized();
			if (machine != null)
			{
				SPRoutingMachinePingData sproutingMachinePingData = null;
				if (this.m_MachinePingData.TryGetValue(machine.Name, out sproutingMachinePingData) && sproutingMachinePingData != null)
				{
					this.LogPingValidationFailed(machine.Name, sproutingMachinePingData);
					return;
				}
				SPRoutingMachinePingData sproutingMachinePingData2 = new SPRoutingMachinePingData
				{
					RemovedTime = DateTime.Now,
					MachineName = machine.Name
				};
				this.m_MachinePingData[machine.Name] = sproutingMachinePingData2;
				this.LogPingValidationFailed(machine.Name, sproutingMachinePingData2);
			}
		}

		// Token: 0x060079A0 RID: 31136 RVA: 0x003827FA File Offset: 0x003809FA
		internal void ClearPingData(SPRoutingMachineInfo machine)
		{
			if (machine != null)
			{
				this.ClearPingData(machine.Name);
			}
		}

		// Token: 0x060079A1 RID: 31137 RVA: 0x00382814 File Offset: 0x00380A14
		internal void ClearPingData(string machineName)
		{
			SPRoutingMachinePingData sproutingMachinePingData;
			this.m_MachinePingData.TryRemove(machineName, out sproutingMachinePingData);
			if (sproutingMachinePingData != null)
			{
				this.LogPingValidationPassed(machineName, sproutingMachinePingData);
			}
		}

		// Token: 0x060079A2 RID: 31138 RVA: 0x0038283C File Offset: 0x00380A3C
		internal void EnsureInitialized()
		{
			if (!this.m_Initialized)
			{
				lock (this.m_InitializeLock)
				{
					if (!this.m_Initialized)
					{
						this.m_UpdateTimer = new Timer(new TimerCallback(this.UpdateTimersCallback), null, (long)this.m_Settings.MinimumCacheRefreshTime.TotalMilliseconds, -1L);
						this.m_Initialized = true;
					}
				}
			}
		}

		// Token: 0x060079A3 RID: 31139 RVA: 0x003828BC File Offset: 0x00380ABC
		internal void UpdateTimersCallback(object state)
		{
			try
			{
				SPRoutingTargetCollection routingTargetsInternal = this.m_Settings.RoutingTargetsInternal;
				foreach (string text in this.m_PingTimers.Keys)
				{
					if (!this.m_Settings.IsRequestManagementServiceOnline() || !this.m_Settings.RoutingEnabled || !routingTargetsInternal.Contains(text) || !routingTargetsInternal[text].PingEnabled || routingTargetsInternal[text].Availability != SPRoutingMachineAvailability.Available)
					{
						this.ClearPingData(text);
						Timer timer;
						this.m_PingTimers.TryRemove(text, out timer);
						if (timer != null)
						{
							timer.Dispose();
							timer = null;
						}
					}
				}
				foreach (SPRoutingMachineInfo sproutingMachineInfo in routingTargetsInternal)
				{
					this.EnsureTimer(sproutingMachineInfo);
				}
				this.m_UpdateTimer.Change((long)this.m_Settings.MinimumCacheRefreshTime.TotalMilliseconds, -1L);
			}
			catch
			{
			}
		}

		// Token: 0x060079A4 RID: 31140 RVA: 0x003829E8 File Offset: 0x00380BE8
		internal void EnsureTimer(SPRoutingMachineInfo machine)
		{
			if (this.m_Settings.RoutingEnabled && this.m_Settings.IsRequestManagementServiceOnline() && machine != null && machine.PingEnabled && machine.Availability == SPRoutingMachineAvailability.Available && !this.m_PingTimers.ContainsKey(machine.Name))
			{
				this.ClearPingData(machine);
				this.m_PingTimers[machine.Name] = new Timer(new TimerCallback(this.PingMachineCallback), machine, (long)this.m_Settings.PingInterval.TotalMilliseconds, -1L);
			}
		}

		// Token: 0x060079A5 RID: 31141 RVA: 0x00382A7C File Offset: 0x00380C7C
		internal void PingMachineCallback(object machine)
		{
			try
			{
				using (new SPMonitoredScope(true, "SPRequestManagementPing Callback", TraceSeverity.VerboseEx, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(3000U)
				}))
				{
					SPRoutingMachineInfo sproutingMachineInfo = machine as SPRoutingMachineInfo;
					SPFarm local = SPFarm.Local;
					if (sproutingMachineInfo != null && local != null)
					{
						SPRoutingMachineInfo sproutingMachineInfo2 = local.GetObject(sproutingMachineInfo.Id) as SPRoutingMachineInfo;
						if (sproutingMachineInfo2 == null)
						{
							sproutingMachineInfo2 = sproutingMachineInfo;
						}
						bool flag = true;
						bool flag2 = true;
						if (sproutingMachineInfo2.PingEnabled && sproutingMachineInfo2.Availability == SPRoutingMachineAvailability.Available)
						{
							flag2 = false;
							for (int i = 0; i < this.m_Settings.PingFailureLimit; i++)
							{
								if (this.PingMachine(sproutingMachineInfo2))
								{
									for (int j = 1; j < this.m_Settings.PingPassLimit; j++)
									{
										if (!this.PingMachine(sproutingMachineInfo2))
										{
											flag = false;
											break;
										}
									}
									flag2 = true;
									break;
								}
							}
						}
						if (flag)
						{
							if (flag2)
							{
								this.ClearPingData(sproutingMachineInfo2);
							}
							else
							{
								this.EnsurePingFailure(sproutingMachineInfo2);
							}
						}
						Timer timer;
						if (this.m_PingTimers.TryGetValue(sproutingMachineInfo2.Name, out timer) && timer != null)
						{
							timer.Change((long)this.m_Settings.PingInterval.TotalMilliseconds, -1L);
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060079A6 RID: 31142 RVA: 0x00382BF4 File Offset: 0x00380DF4
		internal bool PingMachine(SPRoutingMachineInfo machine)
		{
			bool flag = true;
			string mappedUriString = SPRoutingReverseProxy.GetMappedUriString(this.m_PingUri, machine, false, false);
			HttpWebRequest httpWebRequest = WebRequest.Create(mappedUriString) as HttpWebRequest;
			httpWebRequest.Method = "SPPING";
			if (!string.IsNullOrEmpty(machine.OutgoingHost))
			{
				httpWebRequest.Host = machine.OutgoingHost;
			}
			httpWebRequest.Proxy = null;
			httpWebRequest.Timeout = (int)machine.PingTimeout.TotalMilliseconds;
			HttpWebResponse httpWebResponse = null;
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			try
			{
				httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
			}
			catch (WebException ex)
			{
				httpWebResponse = ex.Response as HttpWebResponse;
				flag = false;
			}
			catch (Exception)
			{
				flag = false;
			}
			stopwatch.Stop();
			SPRequestManagementPerformanceCounters.GetInstance(machine.Name).PerfmonSet(PCID.LastPingLatency, stopwatch.ElapsedMilliseconds);
			if (httpWebResponse == null || httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060079A7 RID: 31143 RVA: 0x00382CE8 File Offset: 0x00380EE8
		internal SPRoutingMachineHealthData GetHealthDataForMachine(SPRoutingMachineInfo machine)
		{
			SPRoutingMachineHealthData sproutingMachineHealthData = null;
			if (this.m_MachineHealth.ContainsKey(machine.Name))
			{
				sproutingMachineHealthData = this.m_MachineHealth[machine.Name];
			}
			return sproutingMachineHealthData;
		}

		// Token: 0x060079A8 RID: 31144 RVA: 0x00382D20 File Offset: 0x00380F20
		internal double GetRoutingWeightForMachine(SPRoutingMachineInfo machine)
		{
			double num = 1.0;
			SPRoutingMachineHealthData healthDataForMachine = this.GetHealthDataForMachine(machine);
			if (healthDataForMachine != null)
			{
				int machineHealth = healthDataForMachine.MachineHealth;
				TimeSpan routingHealthScoreDepreciationTime = this.m_Settings.RoutingHealthScoreDepreciationTime;
				TimeSpan timeSpan = DateTime.Now - healthDataForMachine.UpdatedTime;
				if (timeSpan > routingHealthScoreDepreciationTime)
				{
					timeSpan = routingHealthScoreDepreciationTime;
				}
				double num2 = timeSpan.TotalSeconds / routingHealthScoreDepreciationTime.TotalSeconds;
				double num3 = (double)machineHealth * (1.0 - num2) / 10.0;
				num -= num3;
			}
			if (num > 1.0)
			{
				num = 1.0;
			}
			else if (num < 0.0)
			{
				num = 0.0;
			}
			return num;
		}

		// Token: 0x060079A9 RID: 31145 RVA: 0x00382DD4 File Offset: 0x00380FD4
		internal void SetHealthForMachine(SPRoutingMachineInfo machine, int healthScore)
		{
			this.SetHealthForMachine(machine.Name, healthScore);
		}

		// Token: 0x060079AA RID: 31146 RVA: 0x00382DE4 File Offset: 0x00380FE4
		internal void SetHealthForMachine(string machineAddress, int healthScore)
		{
			SPRoutingMachineHealthData sproutingMachineHealthData = new SPRoutingMachineHealthData();
			sproutingMachineHealthData.MachineHealth = healthScore;
			sproutingMachineHealthData.UpdatedTime = DateTime.Now;
			this.m_MachineHealth[machineAddress] = sproutingMachineHealthData;
		}

		// Token: 0x060079AB RID: 31147 RVA: 0x00382E18 File Offset: 0x00381018
		private void LogPingValidationFailed(string machine, SPRoutingMachinePingData data)
		{
			TimeSpan timeSpan = DateTime.Now - data.RemovedTime;
			if (data.LastLogLevel == 0)
			{
				data.LastLogLevel = 1;
				ULSEvent.eventRequestManagement_PingValidationFailedLow.Send(this.GetMachineInstanceName(machine), data.RemovedTime.ToString());
				return;
			}
			if (data.LastLogLevel == 1 && timeSpan > TimeSpan.FromMinutes(1.0))
			{
				data.LastLogLevel = 2;
				ULSEvent.eventRequestManagement_PingValidationFailedMedium.Send(this.GetMachineInstanceName(machine), data.RemovedTime.ToString());
				return;
			}
			if (data.LastLogLevel == 2 && timeSpan > TimeSpan.FromMinutes(5.0))
			{
				data.LastLogLevel = 3;
				ULSEvent.eventRequestManagement_PingValidationFailedHigh.Send(this.GetMachineInstanceName(machine), data.RemovedTime.ToString());
				return;
			}
			if (data.LastLogLevel >= 3 && TimeSpan.FromMinutes(10.0) + TimeSpan.FromMinutes((double)((data.LastLogLevel - 3) * 5)) == TimeSpan.FromMinutes((double)timeSpan.Minutes))
			{
				data.LastLogLevel++;
				ULSEvent.eventRequestManagement_PingValidationFailedHigh.Send(this.GetMachineInstanceName(machine), data.RemovedTime.ToString());
			}
		}

		// Token: 0x060079AC RID: 31148 RVA: 0x00382F78 File Offset: 0x00381178
		private void LogPingValidationPassed(string machine, SPRoutingMachinePingData data)
		{
			ULSEvent.eventRequestManagement_PingValidationPassed.Send(this.GetMachineInstanceName(machine), DateTime.Now.ToString(), data.RemovedTime.ToString());
		}

		// Token: 0x060079AD RID: 31149 RVA: 0x00382FC0 File Offset: 0x003811C0
		private string GetMachineInstanceName(string name)
		{
			if (SPRoutingMachineHealth.s_LogInstanceName == null)
			{
				SPRoutingMachineHealth.s_LogInstanceName = SPPerformanceCounterAgent.GetInstanceName();
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[]
			{
				name,
				SPRoutingMachineHealth.s_LogInstanceName
			});
		}

		// Token: 0x04004509 RID: 17673
		private const int c_HealthScoreMaximum = 10;

		// Token: 0x0400450A RID: 17674
		private static string s_LogInstanceName;

		// Token: 0x0400450B RID: 17675
		private Uri m_PingUri = new Uri("http://pingtarget");

		// Token: 0x0400450C RID: 17676
		private SPRequestManagementSettings m_Settings;

		// Token: 0x0400450D RID: 17677
		private ConcurrentDictionary<string, SPRoutingMachineHealthData> m_MachineHealth = new ConcurrentDictionary<string, SPRoutingMachineHealthData>();

		// Token: 0x0400450E RID: 17678
		private ConcurrentDictionary<string, SPRoutingMachinePingData> m_MachinePingData = new ConcurrentDictionary<string, SPRoutingMachinePingData>();

		// Token: 0x0400450F RID: 17679
		private Timer m_UpdateTimer;

		// Token: 0x04004510 RID: 17680
		private ConcurrentDictionary<string, Timer> m_PingTimers = new ConcurrentDictionary<string, Timer>();

		// Token: 0x04004511 RID: 17681
		private bool m_Initialized;

		// Token: 0x04004512 RID: 17682
		private object m_InitializeLock = new object();
	}
}
