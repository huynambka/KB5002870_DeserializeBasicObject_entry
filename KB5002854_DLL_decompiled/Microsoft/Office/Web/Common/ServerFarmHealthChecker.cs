using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class ServerFarmHealthChecker
{
	private const string ArrPerformanceCategoryName = "Application Request Routing Server";

	private const string ArrPerformanceCounterName = "Health";

	private readonly LogThrottler _logThrottler;

	private readonly List<ServerFarmInfo> _listOfServerFarmInfo = ServerFarmInfo.CreateServerFarmCollection().ToList();

	private readonly List<string> _perfCounterInstancesNames;

	internal static readonly string[] HealthCheckResultsFileFields = new string[4] { "Service", "HealthyMachineCount", "TotalMachineCount", "HasMachineMissing" };

	internal const string HealthCheckResultsFileDelimeter = ",";

	public List<string> PerfCountersLeftToBeAnalyzed => _perfCounterInstancesNames;

	public IServiceInstanceFinder ServiceInstanceFinder { get; set; }

	public ServerFarmHealthChecker(IServiceInstanceFinder serviceInstanceFinder, LogThrottler logThrottler = null)
	{
		ServiceInstanceFinder = serviceInstanceFinder;
		_logThrottler = logThrottler ?? new LogThrottler(() => new TimeSpan(0, 0, 600));
		_perfCounterInstancesNames = GetPerfCounterInstanceNames();
	}

	public ServerFarmCollectionHealthResult RunForAllServiceFarms()
	{
		ServerFarmCollectionHealthResult serverFarmCollectionHealthResult = new ServerFarmCollectionHealthResult();
		Stopwatch stopwatch = Stopwatch.StartNew();
		foreach (ServerFarmInfo item in _listOfServerFarmInfo)
		{
			serverFarmCollectionHealthResult.AddFarmResult(RunForServiceType(item.ServiceType));
		}
		stopwatch.Stop();
		if (Config.GetClusterSpecificValueWithFallback("ServerFarmHealthResultsLoggedToFile", defaultValue: false))
		{
			WriteServerFarmHealthResultsToFile(serverFarmCollectionHealthResult);
		}
		int countOfHealtyMachines = serverFarmCollectionHealthResult.CountOfHealtyMachines;
		Log.TraceTag(17642312u, (LogCategory)662, Log.Level.Info, "GetServerFarmHasAtLeastOneHealthyMachineTable method execution time is [{0}] seconds. Machine count is [{1}] and Performance Instance count is [{2}]", stopwatch.Elapsed.TotalSeconds.ToString("#.##", CultureInfo.InvariantCulture), countOfHealtyMachines, _perfCounterInstancesNames.Count);
		return serverFarmCollectionHealthResult;
	}

	public IServerFarmHealthResult RunForServiceType(OfficeServiceType serviceType)
	{
		ServerFarmInfo serverFarmInfo = _listOfServerFarmInfo.First((ServerFarmInfo s) => s.ServiceType == serviceType);
		ServerFarmHealthResult serverFarmHealthResult = new ServerFarmHealthResult
		{
			ServiceType = serverFarmInfo.ServiceType
		};
		DateTime utcNow = DateTime.UtcNow;
		checked
		{
			foreach (ServiceInstance serviceInstance in GetServiceInstances(serverFarmInfo.ServiceType))
			{
				serverFarmHealthResult.CountOfMachines++;
				string text = HostFromServiceInstance(serviceInstance).ToUpperInvariant();
				string expectedPerfCounterName = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2] { serverFarmInfo.Name, text });
				if (_perfCounterInstancesNames.Contains(expectedPerfCounterName))
				{
					using PerformanceCounter healthCounter = new PerformanceCounter("Application Request Routing Server", "Health", expectedPerfCounterName);
					if (GetMachineHealth(healthCounter))
					{
						_logThrottler.LogItem(expectedPerfCounterName, "healthy", utcNow, delegate
						{
						});
						serverFarmHealthResult.CountOfHealtyMachines++;
					}
					else
					{
						_logThrottler.LogItem(expectedPerfCounterName, "unhealthy", utcNow, delegate
						{
							Log.TraceTag(17642313u, (LogCategory)662, Log.Level.Warning, "found unhealthy agent instance: [{0}]", expectedPerfCounterName);
						});
					}
					_perfCounterInstancesNames.Remove(expectedPerfCounterName);
				}
				else
				{
					_logThrottler.LogItem(expectedPerfCounterName, "missing", utcNow, delegate
					{
						Log.TraceTag(17642314u, (LogCategory)662, Log.Level.Warning, "did not find instance: " + expectedPerfCounterName);
					});
					serverFarmHealthResult.HasMachineMissing = true;
				}
			}
			return serverFarmHealthResult;
		}
	}

	private void WriteServerFarmHealthResultsToFile(ServerFarmCollectionHealthResult serverFarmCollectionResult)
	{
		string value = Config.GetValue("ServerFarmHealthResultsFilePath", string.Empty);
		if (string.IsNullOrWhiteSpace(value))
		{
			Log.TraceTag(23078288u, (LogCategory)662, Log.Level.Error, "Setting ServerFarmHealthResultsFilePath returned a null or empty string");
			return;
		}
		Log.TraceTag(23078289u, (LogCategory)662, Log.Level.Info, "File to write server farm health results [{0}]", value);
		string arg = string.Join(",", HealthCheckResultsFileFields);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("#Fields:{0}", arg).AppendLine();
		IEnumerator<IServerFarmHealthResult> enumerator = serverFarmCollectionResult.GetEnumerator();
		while (enumerator.MoveNext())
		{
			IServerFarmHealthResult current = enumerator.Current;
			stringBuilder.AppendFormat("{0},{1},{2},{3}", current.ServiceType.Name, current.CountOfHealtyMachines, current.CountOfMachines, current.HasMachineMissing).AppendLine();
		}
		Log.TraceTag(23078290u, (LogCategory)662, Log.Level.Info, "Writing server farm health check results to file [{0}]", value);
		WriteToFileWithRetries(value, stringBuilder.ToString());
	}

	private void WriteToFileWithRetries(string filePath, string content)
	{
		int num = 0;
		checked
		{
			do
			{
				try
				{
					using StreamWriter streamWriter = new StreamWriter(filePath);
					streamWriter.Write(content);
					return;
				}
				catch (Exception ex)
				{
					num++;
					Log.TraceTag(23078291u, (LogCategory)661, Log.Level.Warning, "Attempt [{0}] to write to file [{1}] failed. Exception: [{2}]", num, filePath, ex);
				}
				Thread.Sleep(num * 1000);
			}
			while (num < 3);
			Log.TraceTag(23078292u, (LogCategory)661, Log.Level.Error, "Failed to write to file [{0}] after [{1}] attempts. Giving up.", filePath, num);
		}
	}

	protected static bool GetMachineHealth(PerformanceCounter healthCounter)
	{
		try
		{
			Log.TraceTag(17642315u, (LogCategory)662, Log.Level.Verbose, "Front Door Watchdog checking for machine perf counter category [{0}] counter [{1}] instance [{2}]", healthCounter.CategoryName, healthCounter.CounterName, healthCounter.InstanceName);
			healthCounter.NextValue();
			return healthCounter.NextValue() > 0f;
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(17642316u, (LogCategory)662, Log.Level.Warning, "Front Door Watchdog threw exception while checking for machine perf counter category [{0}] counter [{1}] instance [{2}] exception [{3}]", healthCounter.CategoryName, healthCounter.CounterName, healthCounter.InstanceName, ex);
			return false;
		}
	}

	protected IList<ServiceInstance> GetServiceInstances(OfficeServiceType serviceType)
	{
		IList<ServiceInstance> serviceInstances = ServiceInstanceFinder.GetServiceInstances(serviceType);
		if (serviceType == OfficeServiceType.ExcelServicesWfe)
		{
			return ExcludeMachineRunningGivenServiceType(ServiceInstanceFinder, serviceInstances, OfficeServiceType.ExcelServicesEcs);
		}
		return serviceInstances;
	}

	private static IList<ServiceInstance> ExcludeMachineRunningGivenServiceType(IServiceInstanceFinder serviceInstanceFinder, IList<ServiceInstance> serviceInstances, OfficeServiceType serviceTypeToExclude)
	{
		List<ServiceInstance> list = new List<ServiceInstance>();
		checked
		{
			for (int num = serviceInstances.Count - 1; num >= 0; num--)
			{
				ServiceInstance serviceInstance = serviceInstances[num];
				if (serviceInstanceFinder.GetAgentInstance(serviceTypeToExclude, serviceInstance.MachineId) == null)
				{
					list.Add(serviceInstance);
				}
			}
			if (list.Count <= 0)
			{
				return serviceInstances;
			}
			return list;
		}
	}

	private static List<string> GetPerfCounterInstanceNames()
	{
		List<string> list = new List<string>(new PerformanceCounterCategory("Application Request Routing Server").GetInstanceNames());
		list.Remove("_Total");
		return list;
	}

	private static string HostFromServiceInstance(ServiceInstance instance)
	{
		if (!(instance.ServiceUri == null))
		{
			return instance.ServiceUri.Host;
		}
		return instance.MachineName;
	}
}
