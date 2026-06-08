using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

namespace Microsoft.Office.Web.Common;

internal class WatchdogHelperThreadManager : IDisposable
{
	private class WatchdogExecutionContext
	{
		internal WatchdogCallbackRegistration Registration { get; private set; }

		internal ServiceInstance ServiceInstance { get; private set; }

		internal WatchdogExecutionContext(WatchdogCallbackRegistration registration, ServiceInstance instance)
		{
			Registration = registration;
			ServiceInstance = instance;
		}
	}

	private readonly OfficeServiceType _watchdogService;

	private readonly IDictionary<OfficeServiceType, List<WatchdogCallbackRegistration>> _watchMachineCallbacks;

	private int _countOfWorkItemsRemaining;

	private bool _stopWorking;

	private bool _disposed = true;

	private readonly List<HealthResult> _allResults;

	internal readonly EventWaitHandle FinishedWatchingMachinesEvent;

	private const int MaxDiagnosticsLength = 1024;

	internal OfficeServiceType WatchdogService => _watchdogService;

	internal bool IsFinishedWatchingMachines
	{
		get
		{
			EnsureNotDisposed();
			return FinishedWatchingMachinesEvent.WaitOne(0, exitContext: false);
		}
	}

	internal bool HasErrorResult
	{
		get
		{
			Log.ShipAssertTag(37623439u, (LogCategory)392, IsFinishedWatchingMachines, "You cannot read results until all threads are idle.");
			lock (_allResults)
			{
				return _allResults.Any((HealthResult r) => r.Status == HealthStatus.Error);
			}
		}
	}

	internal WatchdogHelperThreadManager(OfficeServiceType watchdogService, IEnumerable<WatchdogCallbackRegistration> callbackRegistrations)
	{
		_watchdogService = watchdogService;
		_watchMachineCallbacks = new Dictionary<OfficeServiceType, List<WatchdogCallbackRegistration>>();
		foreach (WatchdogCallbackRegistration callbackRegistration in callbackRegistrations)
		{
			if (!_watchMachineCallbacks.TryGetValue(callbackRegistration.AgentType, out var value))
			{
				value = new List<WatchdogCallbackRegistration>();
				_watchMachineCallbacks[callbackRegistration.AgentType] = value;
			}
			value.Add(callbackRegistration);
		}
		_allResults = new List<HealthResult>();
		FinishedWatchingMachinesEvent = new EventWaitHandle(initialState: true, EventResetMode.ManualReset);
		ThreadPool.GetMaxThreads(out var workerThreads, out var completionPortThreads);
		ThreadPool.GetMinThreads(out var workerThreads2, out var completionPortThreads2);
		Log.TraceTag(4466905u, (LogCategory)392, Log.Level.Info, "Thread pool currently has maximum of {0} worker threads and {1} completion port threads", workerThreads, completionPortThreads);
		Log.TraceTag(4466906u, (LogCategory)392, Log.Level.Info, "Thread pool currently has minimum of {0} worker threads and {1} completion port threads", workerThreads2, completionPortThreads2);
		_disposed = false;
	}

	internal void StartWatchingMachines(List<ServiceInstance> instancesToWatch)
	{
		EnsureNotDisposed();
		if (!IsFinishedWatchingMachines)
		{
			Log.ShipAssertTag(4466907u, (LogCategory)392, condition: false, "You cannot restart the threads until they are idle.");
			return;
		}
		Log.ShipAssertTag(4466908u, (LogCategory)392, _countOfWorkItemsRemaining == 0, "How can we be finished watching machines but still have work remaining?");
		FinishedWatchingMachinesEvent.Reset();
		lock (_allResults)
		{
			_allResults.Clear();
		}
		_stopWorking = false;
		Log.TraceTag(4466909u, (LogCategory)392, Log.Level.Info, "Starting to watch {0} service instances.", instancesToWatch.Count);
		if (instancesToWatch.Count > 0)
		{
			List<WatchdogExecutionContext> list = new List<WatchdogExecutionContext>();
			foreach (ServiceInstance item in instancesToWatch)
			{
				if (!_watchMachineCallbacks.TryGetValue(item.ServiceType, out var value))
				{
					Log.TraceTag(4466910u, (LogCategory)392, Log.Level.Warning, "Was asked to watch an instance of agent {0}, but no registrations exist for that agent", item.ServiceType.Name);
					continue;
				}
				foreach (WatchdogCallbackRegistration item2 in value)
				{
					list.Add(new WatchdogExecutionContext(item2, item));
				}
			}
			_countOfWorkItemsRemaining = list.Count;
			Log.TraceTag(4482375u, (LogCategory)392, Log.Level.Info, "Executing {0} callback(s) in total across {1} instance(s)", _countOfWorkItemsRemaining, instancesToWatch.Count);
			list.ForEach(delegate(WatchdogExecutionContext c)
			{
				ThreadPool.QueueUserWorkItem(WatchingThreadMethod, c);
			});
		}
		else
		{
			Log.TraceTag(4466911u, (LogCategory)392, Log.Level.Info, "The Watchdog was not provided any machines to watch!");
			FinishedWatchingMachinesEvent.Set();
		}
	}

	internal void StopWatchingMachines()
	{
		EnsureNotDisposed();
		Log.TraceTag(4466912u, (LogCategory)392, Log.Level.Verbose, "We were told to stop watching machines.");
		_stopWorking = true;
	}

	private void EnsureNotDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("This object has already been disposed.");
		}
	}

	public void Dispose()
	{
		EnsureNotDisposed();
		StopWatchingMachines();
		Log.TraceTag(4466913u, (LogCategory)392, Log.Level.Info, "Waiting for all threads to stop watching machines...");
		FinishedWatchingMachinesEvent.WaitOne();
		_disposed = true;
		Log.ShipAssertTag(4466914u, (LogCategory)392, _countOfWorkItemsRemaining == 0, "How can we be finished watching machines but still have work remaining?");
		((IDisposable)FinishedWatchingMachinesEvent).Dispose();
		GC.SuppressFinalize(this);
	}

	private void WatchingThreadMethod(object o)
	{
		EnsureNotDisposed();
		using (new CorrelationStarter())
		{
			WatchdogExecutionContext watchdogExecutionContext = (WatchdogExecutionContext)o;
			ServiceInstance serviceInstance = watchdogExecutionContext.ServiceInstance;
			if (!_stopWorking)
			{
				DateTime utcNow = DateTime.UtcNow;
				List<HealthResult> healthResults = GetHealthResults(watchdogExecutionContext, serviceInstance);
				bool flag = true;
				Log.TraceTag(4466915u, (LogCategory)392, Log.Level.Verbose, "{0} health properties were returned from health callback for {1}.", healthResults.Count, _watchdogService);
				HashSet<Tuple<OfficeServiceType, short>> hashSet = new HashSet<Tuple<OfficeServiceType, short>>();
				foreach (HealthResult item in healthResults)
				{
					if (item == null)
					{
						Log.TraceTag(4468736u, (LogCategory)392, Log.Level.Warning, "Watchdog agent {0} has provided a null HealthResult", _watchdogService);
						continue;
					}
					if (!hashSet.Add(Tuple.Create<OfficeServiceType, short>(item.ServiceType, item.Category)))
					{
						Log.TraceTag(19527366u, (LogCategory)392, Log.Level.Error, "{0} on machine {1} is overwriting reported health for agent {2} category = {3} ({4}). Each health result must have a unique 'OfficeServiceType + Category' or it will hide error reports.", _watchdogService, serviceInstance.MachineName, item.ServiceType, item.CategoryName ?? string.Empty, item.Category);
					}
					WriteWatchdogSystemHealthDataPoint(item, utcNow);
					Log.TraceTag(4468737u, (LogCategory)392, Log.Level.Verbose, "{0} says that health status for the {1} agent on machine {2} (category = {3}) is {4}", _watchdogService, watchdogExecutionContext.Registration.AgentType, serviceInstance.MachineName, item.CategoryName ?? string.Empty, item.Status);
					HealthStatus worstHealthStatusToReport = watchdogExecutionContext.Registration.GetWorstHealthStatusToReport();
					if (item.Status > worstHealthStatusToReport)
					{
						Log.TraceTag(4468738u, (LogCategory)392, Log.Level.Info, "Adjusting health result to {0}", worstHealthStatusToReport);
						item.Status = worstHealthStatusToReport;
					}
					if (item.Status != HealthStatus.Okay)
					{
						flag = false;
					}
				}
				if (flag)
				{
					WatchdogHelper.ReportIfFirstHealthyWatchdog(_watchdogService);
				}
				lock (_allResults)
				{
					_allResults.AddRange(healthResults.Where((HealthResult result) => result != null));
				}
			}
			long num = Interlocked.Decrement(ref _countOfWorkItemsRemaining);
			if (num == 0L)
			{
				Log.TraceTag(4468739u, (LogCategory)392, Log.Level.Info, "We just finished checking the last service instance, setting 'finished watching' event.");
				FinishedWatchingMachinesEvent.Set();
				WatchdogHelper.ReportHealthProperties(_watchdogService, _allResults, serviceInstance);
			}
			else
			{
				Log.TraceTag(4468740u, (LogCategory)392, Log.Level.Verbose, "There are {0} service instances remaining to monitor.", num);
			}
		}
	}

	private List<HealthResult> GetHealthResults(WatchdogExecutionContext context, ServiceInstance si)
	{
		if (!WatchdogHelper.IsWatchdogEnabled(context.Registration.ShouldRunSettingName))
		{
			Log.TraceTag(4468741u, (LogCategory)392, Log.Level.Info, "A check against agent {0} is disabled, reporting empty health results", context.Registration.AgentType);
			return new List<HealthResult>();
		}
		Log.TraceTag(4468742u, (LogCategory)392, Log.Level.Verbose, "{0} is about to check health status of the {1} agent on machine {2}", _watchdogService, context.Registration.AgentType, si.MachineName);
		List<HealthResult> list;
		try
		{
			list = context.Registration.Callback(si);
		}
		catch (Exception exception)
		{
			ExceptionReporting.ReportExceptionTag(4468743u, (LogCategory)392, exception, "An exception occurred during a watchdog callback for {0}.", ((object)_watchdogService).ToString());
			throw;
		}
		if (list == null)
		{
			list = new List<HealthResult>();
		}
		return list;
	}

	private static void WriteWatchdogSystemHealthDataPoint(HealthResult result, DateTime startTime)
	{
		WriteWatchdogSystemHealthDataPointToSpecifiedInterface(result, startTime, SystemHealthUtils.CreateActivityDataPoint);
	}

	internal static void WriteWatchdogSystemHealthDataPointToSpecifiedInterface(HealthResult result, DateTime startTime, Func<string, LogCategory, IActivityDataPoint> dataPointFactory)
	{
		try
		{
			string arg = string.Concat(result.ServiceType, "#", result.CategoryName ?? string.Empty);
			bool success = result.Status == HealthStatus.Okay;
			string diagnostics = (string.IsNullOrWhiteSpace(result.Message) ? string.Empty : ((result.Message.Length <= 1024) ? result.Message : (result.Message.Substring(0, 1024) + "...")));
			using IActivityDataPoint activityDataPoint = dataPointFactory(arg, (LogCategory)392);
			activityDataPoint.Success = success;
			activityDataPoint.Diagnostics = diagnostics;
			activityDataPoint.StartTime = startTime;
		}
		catch (Exception ex)
		{
			Log.TraceTag(4989388u, (LogCategory)392, Log.Level.Error, "Caught expection when attempting to set IActivityDataPoint Properties. Ex: {0}", ex);
		}
	}
}
