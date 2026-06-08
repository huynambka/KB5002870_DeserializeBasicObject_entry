using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPRoutingMachineHealth
{
	private const int c_HealthScoreMaximum = 10;

	private static string s_LogInstanceName;

	private Uri m_PingUri = new Uri("http://pingtarget");

	private SPRequestManagementSettings m_Settings;

	private ConcurrentDictionary<string, SPRoutingMachineHealthData> m_MachineHealth = new ConcurrentDictionary<string, SPRoutingMachineHealthData>();

	private ConcurrentDictionary<string, SPRoutingMachinePingData> m_MachinePingData = new ConcurrentDictionary<string, SPRoutingMachinePingData>();

	private Timer m_UpdateTimer;

	private ConcurrentDictionary<string, Timer> m_PingTimers = new ConcurrentDictionary<string, Timer>();

	private bool m_Initialized;

	private object m_InitializeLock = new object();

	internal SPRoutingMachineHealth(SPRequestManagementSettings settings)
	{
		m_Settings = settings;
	}

	internal SPRoutingMachinePingData GetPingFailure(SPRoutingMachineInfo machine)
	{
		EnsureInitialized();
		SPRoutingMachinePingData value = null;
		if (machine != null)
		{
			m_MachinePingData.TryGetValue(machine.Name, out value);
		}
		return value;
	}

	internal void EnsurePingFailure(SPRoutingMachineInfo machine)
	{
		EnsureInitialized();
		if (machine != null)
		{
			SPRoutingMachinePingData value = null;
			if (m_MachinePingData.TryGetValue(machine.Name, out value) && value != null)
			{
				LogPingValidationFailed(machine.Name, value);
				return;
			}
			SPRoutingMachinePingData sPRoutingMachinePingData = new SPRoutingMachinePingData();
			sPRoutingMachinePingData.RemovedTime = DateTime.Now;
			sPRoutingMachinePingData.MachineName = machine.Name;
			SPRoutingMachinePingData sPRoutingMachinePingData2 = sPRoutingMachinePingData;
			m_MachinePingData[machine.Name] = sPRoutingMachinePingData2;
			LogPingValidationFailed(machine.Name, sPRoutingMachinePingData2);
		}
	}

	internal void ClearPingData(SPRoutingMachineInfo machine)
	{
		if (machine != null)
		{
			ClearPingData(machine.Name);
		}
	}

	internal void ClearPingData(string machineName)
	{
		m_MachinePingData.TryRemove(machineName, out var value);
		if (value != null)
		{
			LogPingValidationPassed(machineName, value);
		}
	}

	internal void EnsureInitialized()
	{
		if (m_Initialized)
		{
			return;
		}
		lock (m_InitializeLock)
		{
			if (!m_Initialized)
			{
				m_UpdateTimer = new Timer(UpdateTimersCallback, null, (long)m_Settings.MinimumCacheRefreshTime.TotalMilliseconds, -1L);
				m_Initialized = true;
			}
		}
	}

	internal void UpdateTimersCallback(object state)
	{
		try
		{
			SPRoutingTargetCollection routingTargetsInternal = m_Settings.RoutingTargetsInternal;
			foreach (string key in m_PingTimers.Keys)
			{
				if (!m_Settings.IsRequestManagementServiceOnline() || !m_Settings.RoutingEnabled || !routingTargetsInternal.Contains(key) || !routingTargetsInternal[key].PingEnabled || routingTargetsInternal[key].Availability != SPRoutingMachineAvailability.Available)
				{
					ClearPingData(key);
					m_PingTimers.TryRemove(key, out var value);
					if (value != null)
					{
						value.Dispose();
						value = null;
					}
				}
			}
			foreach (SPRoutingMachineInfo item in routingTargetsInternal)
			{
				EnsureTimer(item);
			}
			m_UpdateTimer.Change((long)m_Settings.MinimumCacheRefreshTime.TotalMilliseconds, -1L);
		}
		catch
		{
		}
	}

	internal void EnsureTimer(SPRoutingMachineInfo machine)
	{
		if (m_Settings.RoutingEnabled && m_Settings.IsRequestManagementServiceOnline() && machine != null && machine.PingEnabled && machine.Availability == SPRoutingMachineAvailability.Available && !m_PingTimers.ContainsKey(machine.Name))
		{
			ClearPingData(machine);
			m_PingTimers[machine.Name] = new Timer(PingMachineCallback, machine, (long)m_Settings.PingInterval.TotalMilliseconds, -1L);
		}
	}

	internal void PingMachineCallback(object machine)
	{
		try
		{
			using (new SPMonitoredScope(true, "SPRequestManagementPing Callback", TraceSeverity.VerboseEx, new SPExecutionTimeCounter(3000u)))
			{
				SPRoutingMachineInfo sPRoutingMachineInfo = machine as SPRoutingMachineInfo;
				SPFarm local = SPFarm.Local;
				if (!(sPRoutingMachineInfo != null) || !(local != null))
				{
					return;
				}
				SPRoutingMachineInfo sPRoutingMachineInfo2 = local.GetObject(sPRoutingMachineInfo.Id) as SPRoutingMachineInfo;
				if (sPRoutingMachineInfo2 == null)
				{
					sPRoutingMachineInfo2 = sPRoutingMachineInfo;
				}
				bool flag = true;
				bool flag2 = true;
				if (sPRoutingMachineInfo2.PingEnabled && sPRoutingMachineInfo2.Availability == SPRoutingMachineAvailability.Available)
				{
					flag2 = false;
					for (int i = 0; i < m_Settings.PingFailureLimit; i++)
					{
						if (!PingMachine(sPRoutingMachineInfo2))
						{
							continue;
						}
						for (int j = 1; j < m_Settings.PingPassLimit; j++)
						{
							if (!PingMachine(sPRoutingMachineInfo2))
							{
								flag = false;
								break;
							}
						}
						flag2 = true;
						break;
					}
				}
				if (flag)
				{
					if (flag2)
					{
						ClearPingData(sPRoutingMachineInfo2);
					}
					else
					{
						EnsurePingFailure(sPRoutingMachineInfo2);
					}
				}
				if (m_PingTimers.TryGetValue(sPRoutingMachineInfo2.Name, out var value))
				{
					value?.Change((long)m_Settings.PingInterval.TotalMilliseconds, -1L);
				}
			}
		}
		catch
		{
		}
	}

	internal bool PingMachine(SPRoutingMachineInfo machine)
	{
		bool result = true;
		string mappedUriString = SPRoutingReverseProxy.GetMappedUriString(m_PingUri, machine, shouldLog: false, mapQueryParameters: false);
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
			result = false;
		}
		catch (Exception)
		{
			result = false;
		}
		stopwatch.Stop();
		SPRequestManagementPerformanceCounters.GetInstance(machine.Name).PerfmonSet(PCID.LastPingLatency, stopwatch.ElapsedMilliseconds);
		if (httpWebResponse == null || httpWebResponse.StatusCode != HttpStatusCode.OK)
		{
			result = false;
		}
		return result;
	}

	internal SPRoutingMachineHealthData GetHealthDataForMachine(SPRoutingMachineInfo machine)
	{
		SPRoutingMachineHealthData result = null;
		if (m_MachineHealth.ContainsKey(machine.Name))
		{
			result = m_MachineHealth[machine.Name];
		}
		return result;
	}

	internal double GetRoutingWeightForMachine(SPRoutingMachineInfo machine)
	{
		double num = 1.0;
		SPRoutingMachineHealthData healthDataForMachine = GetHealthDataForMachine(machine);
		if (healthDataForMachine != null)
		{
			int machineHealth = healthDataForMachine.MachineHealth;
			TimeSpan routingHealthScoreDepreciationTime = m_Settings.RoutingHealthScoreDepreciationTime;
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

	internal void SetHealthForMachine(SPRoutingMachineInfo machine, int healthScore)
	{
		SetHealthForMachine(machine.Name, healthScore);
	}

	internal void SetHealthForMachine(string machineAddress, int healthScore)
	{
		SPRoutingMachineHealthData sPRoutingMachineHealthData = new SPRoutingMachineHealthData();
		sPRoutingMachineHealthData.MachineHealth = healthScore;
		sPRoutingMachineHealthData.UpdatedTime = DateTime.Now;
		m_MachineHealth[machineAddress] = sPRoutingMachineHealthData;
	}

	private void LogPingValidationFailed(string machine, SPRoutingMachinePingData data)
	{
		TimeSpan timeSpan = DateTime.Now - data.RemovedTime;
		if (data.LastLogLevel == 0)
		{
			data.LastLogLevel = 1;
			ULSEvent.eventRequestManagement_PingValidationFailedLow.Send(GetMachineInstanceName(machine), data.RemovedTime.ToString());
		}
		else if (data.LastLogLevel == 1 && timeSpan > TimeSpan.FromMinutes(1.0))
		{
			data.LastLogLevel = 2;
			ULSEvent.eventRequestManagement_PingValidationFailedMedium.Send(GetMachineInstanceName(machine), data.RemovedTime.ToString());
		}
		else if (data.LastLogLevel == 2 && timeSpan > TimeSpan.FromMinutes(5.0))
		{
			data.LastLogLevel = 3;
			ULSEvent.eventRequestManagement_PingValidationFailedHigh.Send(GetMachineInstanceName(machine), data.RemovedTime.ToString());
		}
		else if (data.LastLogLevel >= 3 && TimeSpan.FromMinutes(10.0) + TimeSpan.FromMinutes((data.LastLogLevel - 3) * 5) == TimeSpan.FromMinutes(timeSpan.Minutes))
		{
			data.LastLogLevel++;
			ULSEvent.eventRequestManagement_PingValidationFailedHigh.Send(GetMachineInstanceName(machine), data.RemovedTime.ToString());
		}
	}

	private void LogPingValidationPassed(string machine, SPRoutingMachinePingData data)
	{
		ULSEvent.eventRequestManagement_PingValidationPassed.Send(GetMachineInstanceName(machine), DateTime.Now.ToString(), data.RemovedTime.ToString());
	}

	private string GetMachineInstanceName(string name)
	{
		if (s_LogInstanceName == null)
		{
			s_LogInstanceName = SPPerformanceCounterAgent.GetInstanceName();
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { name, s_LogInstanceName });
	}
}
