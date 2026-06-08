using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.ServiceDefinitions;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class RemoteMetricsAdapter : ILogAdapter, IDisposable, IAssertAdapter, IEventLogAdapter, IPerfCounterAdapter, ISimplePerfCounterAdapter
{
	private sealed class Provider : ILogAdapter, IDisposable, IAssertAdapter, IEventLogAdapter, IPerfCounterAdapter, ISimplePerfCounterAdapter
	{
		private sealed class RemoteMetricsClient : RemoteServiceAdapterBase<IMetricsService>, IMetricsService
		{
			public RemoteMetricsClient(ILogAdapter logAdapter, IAssertAdapter assertAdapter)
				: base((LogCategory)385, logAdapter, assertAdapter, useRemoteServiceCallExecutorLegacy: true, (string)null)
			{
			}

			public void TraceTags(List<TraceRequest> traceStatements)
			{
				RemoteCall(delegate(IMetricsService metrics)
				{
					metrics.TraceTags(traceStatements);
				});
			}

			public void WriteEvents(List<EventRequest> events)
			{
				RemoteCall(delegate(IMetricsService metrics)
				{
					metrics.WriteEvents(events);
				});
			}

			public void ModifyPerfCounters(List<PerfCounterRequest> perfCounterChanges)
			{
				RemoteCall(delegate(IMetricsService metrics)
				{
					metrics.ModifyPerfCounters(perfCounterChanges);
				});
			}

			public Log.Level GetTraceLevel(LogCategory category)
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return RemoteCall((IMetricsService metrics) => metrics.GetTraceLevel(category));
			}
		}

		private struct LogLevelQuery
		{
			public Log.Level Level;

			public DateTime LastUpdated;
		}

		public static readonly Provider Instance = new Provider();

		private const int MaxMessagesInBatch = 50;

		private const int MaxQueueSize = 1000;

		private const int FlushWaitMilliseconds = 1000;

		private const int MaxTraceRetryCount = 20;

		private const int DisposeFlushWaitTimeoutMilliseconds = 500;

		private static readonly TimeSpan LogLevelExpiration = new TimeSpan(0, 5, 0);

		private readonly Dictionary<LogCategory, LogLevelQuery> _cachedLevels = new Dictionary<LogCategory, LogLevelQuery>();

		private readonly PrependableQueue<TraceRequest> _pendingTraces = new PrependableQueue<TraceRequest>();

		private readonly PrependableQueue<EventRequest> _pendingEvents = new PrependableQueue<EventRequest>();

		private readonly PrependableQueue<PerfCounterRequest> _pendingPerfCounters = new PrependableQueue<PerfCounterRequest>();

		private readonly RemoteMetricsClient _metricsService;

		private bool _isDisposed;

		private EventWaitHandle _flushHandle = new ManualResetEvent(initialState: false);

		private Thread _flushThread;

		private string _processName;

		private int _processId;

		private readonly ThreadLocal<Stack<Guid>> _correlationIds = new ThreadLocal<Stack<Guid>>();

		private bool _inShouldTrace;

		private ThreadLocal<Stack<Guid>> CorrelationIds
		{
			get
			{
				if (_correlationIds.Value == null)
				{
					_correlationIds.Value = new Stack<Guid>();
				}
				return _correlationIds;
			}
		}

		private string ProcessName
		{
			get
			{
				if (_processName == null)
				{
					CacheProcessData();
				}
				return _processName;
			}
		}

		private int ProcessId
		{
			get
			{
				if (_processId == 0)
				{
					CacheProcessData();
				}
				return _processId;
			}
		}

		private Provider()
		{
			_metricsService = new RemoteMetricsClient(this, this);
			AppDomain.CurrentDomain.UnhandledException += UnhandledExceptionForceFlush;
			AppDomain.CurrentDomain.ProcessExit += ProcessExitForceFlush;
			_flushThread = new Thread(TraceFlushThread)
			{
				Name = "Remote Logging Push",
				Priority = ThreadPriority.Lowest,
				IsBackground = true
			};
			_flushThread.Start();
		}

		public void Dispose()
		{
			if (!_isDisposed)
			{
				_isDisposed = true;
				_flushHandle.Set();
				_flushThread.Join(500);
				if (_flushThread.IsAlive)
				{
					_flushThread.Abort();
				}
				_flushHandle.Close();
				_flushHandle = null;
				_flushThread = null;
				_metricsService.Dispose();
				GC.SuppressFinalize(this);
			}
		}

		private void ProcessExitForceFlush(object sender, EventArgs e)
		{
			TraceTag(6091668u, (LogCategory)385, Log.Level.Info, "Process exit detected.  Flushing writes.");
			Flush();
		}

		private void UnhandledExceptionForceFlush(object sender, UnhandledExceptionEventArgs e)
		{
			TraceTag(6091669u, (LogCategory)385, Log.Level.Warning, "Unhandled exception detected.  Flushing writes.  Exception: {0}", e.ExceptionObject.ToString());
			Flush();
		}

		private void CacheProcessData()
		{
			Process currentProcess = Process.GetCurrentProcess();
			_processName = currentProcess.ProcessName;
			_processId = currentProcess.Id;
		}

		private void TraceFlushThread()
		{
			HostEnvironmentSettings.WaitForInitialization(-1);
			while (!_isDisposed)
			{
				Flush();
				_flushHandle.WaitOne(1000, exitContext: true);
			}
		}

		private void EnqueueTraceRequest(uint tag, LogCategory category, Log.Level level, string message)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			TraceRequest item = new TraceRequest
			{
				ProcessName = ProcessName,
				ProcessId = ProcessId,
				Time = DateTime.Now,
				Tag = tag,
				Category = category,
				Level = level,
				Message = message,
				Correlation = new RemoteCorrelationData(CorrelationGet())
			};
			lock (_pendingTraces)
			{
				_pendingTraces.Enqueue(item);
			}
		}

		private void EnqueueEventRequest(uint tag, EventId eventId, IEnumerable<object> parameters)
		{
			EventRequest item = new EventRequest
			{
				ProcessName = ProcessName,
				ProcessId = ProcessId,
				Time = DateTime.Now,
				Tag = tag,
				Event = eventId,
				Arguments = parameters.Select((object param) => param.ToString()).ToArray(),
				Correlation = new RemoteCorrelationData(CorrelationGet())
			};
			lock (_pendingEvents)
			{
				_pendingEvents.Enqueue(item);
			}
		}

		private void EnqueuePerfCounterModification(PerfCounterId id, long value, PerfCounterRequestAction action)
		{
			PerfCounterRequest item = new PerfCounterRequest
			{
				ProcessName = ProcessName,
				ProcessId = ProcessId,
				Time = DateTime.Now,
				Counter = id,
				Action = action,
				Value = value,
				Correlation = new RemoteCorrelationData(CorrelationGet())
			};
			lock (_pendingPerfCounters)
			{
				_pendingPerfCounters.Enqueue(item);
			}
		}

		public void TraceTag(uint tag, LogCategory category, Log.Level level, string message)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (ShouldTrace(category, level))
			{
				EnqueueTraceRequest(tag, category, level, message);
			}
		}

		public void TraceTag(uint tag, LogCategory category, Log.Level level, string formatString, params object[] data)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				TraceTag(tag, category, level, string.Format(CultureInfo.InvariantCulture, formatString, data));
			}
			catch (ArgumentNullException)
			{
				ShipAssertTag(tag, (LogCategory)385, condition: false, "This trace statement occurred with an invalid log string");
				ShipAssertTag(6091670u, (LogCategory)385, condition: false, "An invalid log string was passed to the tracing system.");
			}
			catch (FormatException)
			{
				ShipAssertTag(tag, (LogCategory)385, condition: false, "This trace statement occurred with an invalid log string");
				ShipAssertTag(6091671u, (LogCategory)385, condition: false, "An invalid log string was passed to the tracing system.");
			}
		}

		public void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, LogCategory category, Log.Level level, string format, params object[] data)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			TraceTag(tag, category, level, format, data);
		}

		public bool ShouldTrace(LogCategory category, Log.Level level)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			if (_inShouldTrace)
			{
				return true;
			}
			if (_metricsService == null)
			{
				return true;
			}
			_inShouldTrace = true;
			LogLevelQuery value;
			try
			{
				if (!_cachedLevels.TryGetValue(category, out value) || DateTime.Now.Subtract(value.LastUpdated) > LogLevelExpiration)
				{
					lock (_cachedLevels)
					{
						if (!_cachedLevels.TryGetValue(category, out value) || DateTime.Now.Subtract(value.LastUpdated) > LogLevelExpiration)
						{
							_cachedLevels[category] = new LogLevelQuery
							{
								LastUpdated = DateTime.Now,
								Level = _metricsService.GetTraceLevel(category)
							};
						}
					}
				}
			}
			catch (CommunicationException)
			{
				return true;
			}
			finally
			{
				_inShouldTrace = false;
			}
			return level >= value.Level;
		}

		public void CorrelationStart(Guid guid)
		{
			CorrelationIds.Value.Push(guid);
		}

		public void CorrelationAdd(string key, string value)
		{
			throw new NotSupportedException("CorrelationAdd not supported in remote logging");
		}

		public void CorrelationEnd()
		{
			if (CorrelationIds.Value.Count > 0)
			{
				CorrelationIds.Value.Pop();
			}
		}

		public Guid CorrelationGet()
		{
			if (CorrelationIds.Value.Count == 0)
			{
				return Guid.Empty;
			}
			return CorrelationIds.Value.Peek();
		}

		public MonitoredScope CreateMonitoredScope(string scopeName)
		{
			throw new NotSupportedException("Monitored scopes are not supported in remote logging");
		}

		public string GetTraceLogLocation()
		{
			throw new NotSupportedException("Trace log location is not supported in remote logging");
		}

		public void Flush()
		{
			if (_metricsService == null)
			{
				throw new InvalidOperationException("The adapter is not fully constructed, we cannot flush the logs until the LogAdapter is complete");
			}
			FlushQueue(_pendingTraces, _metricsService.TraceTags);
			FlushQueue(_pendingEvents, _metricsService.WriteEvents);
			FlushQueue(_pendingPerfCounters, _metricsService.ModifyPerfCounters);
		}

		private void FlushQueue<T>(PrependableQueue<T> queue, Action<List<T>> action) where T : IMetricsRequest
		{
			List<T> list;
			lock (queue)
			{
				list = new List<T>(queue);
				queue.Clear();
			}
			List<T> list2 = new List<T>();
			int num = 0;
			string text = null;
			checked
			{
				if (list.Count > 1000)
				{
					int num2 = list.Count - 1000 + 1;
					TraceTag(6091672u, (LogCategory)385, Log.Level.Error, "RL: {0} queue too long ({1}). Discarding {2} messages.", typeof(T).Name, list.Count, num2);
					list.RemoveRange(list.Count - num2, num2);
				}
				int num3 = 0;
				while (num3 < list.Count)
				{
					List<T> range = list.GetRange(num3, Math.Min(50, list.Count - num3));
					num3 += range.Count;
					try
					{
						action(range);
					}
					catch (Exception ex)
					{
						if (ExceptionUtils.IsProcessCritical(ex))
						{
							throw;
						}
						text = ex.ToString();
						for (int i = 0; i < range.Count; i++)
						{
							if (range[i].Attempts < 20)
							{
								list2.Add(range[i]);
							}
							else
							{
								num++;
							}
						}
					}
				}
				if (num > 0)
				{
					TraceTag(6091673u, (LogCategory)385, Log.Level.Error, "RL: {0} {1} failed, and were discarded.  Last exception was {2}", num, typeof(T).Name, text);
				}
				lock (queue)
				{
					for (int j = 0; j < list2.Count; j++)
					{
						T item = list2[j];
						int attempts = item.Attempts;
						int attempts2 = attempts + 1;
						item.Attempts = attempts2;
						queue.Prequeue(item);
					}
				}
			}
		}

		private void Assert(string type, uint tag, LogCategory category, bool condition, string message)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (!condition)
			{
				StackTrace stackTrace = new StackTrace(2, fNeedFileInfo: true);
				TraceTag(tag, category, Log.Level.Error, string.Format(CultureInfo.InvariantCulture, "{2}Assert failed: {0} \n Callstack: {1}", new object[3] { message, stackTrace, type }));
			}
		}

		private void Assert(string type, uint tag, LogCategory category, bool condition, string formatString, params object[] data)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			if (!condition)
			{
				StackTrace stackTrace = new StackTrace(2, fNeedFileInfo: true);
				try
				{
					string text = string.Format(CultureInfo.InvariantCulture, formatString, data);
					TraceTag(tag, category, Log.Level.Error, string.Format(CultureInfo.InvariantCulture, "{2}Assert failed: {0} \n Callstack: {1}", new object[3] { text, stackTrace, type }));
				}
				catch (ArgumentNullException)
				{
					ShipAssertTag(tag, (LogCategory)385, false, "This {0} assert occurred with an invalid log string", type);
					ShipAssertTag(6091674u, (LogCategory)385, false, "An invalid log string was passed to the {0} assert system.", type);
				}
				catch (FormatException)
				{
					ShipAssertTag(tag, (LogCategory)385, false, "This {0} assert occurred with an invalid log string", type);
					ShipAssertTag(6091675u, (LogCategory)385, false, "An invalid log string was passed to the {0} assert system.", type);
				}
			}
		}

		public void DebugAssertTag(uint tag, LogCategory category, bool condition, string message)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			Assert("Debug", tag, category, condition, message);
		}

		public void DebugAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			Assert("Debug", tag, category, condition, formatString, data);
		}

		public void ShipAssertTag(uint tag, LogCategory category, bool condition, string message)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			Assert("Ship", tag, category, condition, message);
		}

		public void ShipAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			Assert("Ship", tag, category, condition, formatString, data);
		}

		public void ShipAssertTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, string formatString, params object[] data)
		{
			throw new NotSupportedException("Remote metrics provider is not supported with the remote provider");
		}

		public void WriteEventTag(uint tag, EventId id, params object[] insertionData)
		{
			EnqueueEventRequest(tag, id, insertionData);
		}

		public void Set(PerfCounterId id, long value)
		{
			EnqueuePerfCounterModification(id, value, PerfCounterRequestAction.Set);
		}

		public void Add(PerfCounterId id, long value)
		{
			EnqueuePerfCounterModification(id, value, PerfCounterRequestAction.Add);
		}

		public bool SetCorrelationId(IPerfCorrelatable perfCorrelation)
		{
			return false;
		}

		public void Initialize()
		{
		}
	}

	public void TraceTag(uint tag, LogCategory category, Log.Level level, string message)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Provider.Instance.TraceTag(tag, category, level, message);
	}

	public void TraceTag(uint tag, LogCategory category, Log.Level level, string format, params object[] data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Provider.Instance.TraceTag(tag, category, level, format, data);
	}

	public void ProxyTraceTag(uint tag, string exeName, DateTime timestamp, LogCategory category, Log.Level level, string format, params object[] data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Provider.Instance.ProxyTraceTag(tag, exeName, timestamp, category, level, format, data);
	}

	public bool ShouldTrace(LogCategory category, Log.Level level)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return Provider.Instance.ShouldTrace(category, level);
	}

	public void CorrelationStart(Guid guid)
	{
		Provider.Instance.CorrelationStart(guid);
	}

	public void CorrelationAdd(string key, string value)
	{
		Provider.Instance.CorrelationAdd(key, value);
	}

	public void CorrelationEnd()
	{
		Provider.Instance.CorrelationEnd();
	}

	public Guid CorrelationGet()
	{
		return Provider.Instance.CorrelationGet();
	}

	public MonitoredScope CreateMonitoredScope(string scopeName)
	{
		return Provider.Instance.CreateMonitoredScope(scopeName);
	}

	public string GetTraceLogLocation()
	{
		return Provider.Instance.GetTraceLogLocation();
	}

	public void Flush()
	{
		Provider.Instance.Flush();
	}

	public void Dispose()
	{
	}

	public void DebugAssertTag(uint tag, LogCategory category, bool condition, string message)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Provider.Instance.DebugAssertTag(tag, category, condition, message);
	}

	public void DebugAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Provider.Instance.DebugAssertTag(tag, category, condition, formatString, data);
	}

	public void ShipAssertTag(uint tag, LogCategory category, bool condition, string message)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Provider.Instance.ShipAssertTag(tag, category, condition, message);
	}

	public void ShipAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Provider.Instance.ShipAssertTag(tag, category, condition, formatString, data);
	}

	public void ShipAssertTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, string formatString, params object[] data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Provider.Instance.ShipAssertTagRemoteProcess(process, nativeThreadId, tag, category, formatString, data);
	}

	public void WriteEventTag(uint tag, EventId id, params object[] insertionData)
	{
		Provider.Instance.WriteEventTag(tag, id, insertionData);
	}

	public void Set(PerfCounterId id, long value)
	{
		Provider.Instance.Set(id, value);
	}

	public void Add(PerfCounterId id, long value)
	{
		Provider.Instance.Add(id, value);
	}

	public bool SetCorrelationId(IPerfCorrelatable perfCorrelation)
	{
		return false;
	}

	public void Initialize()
	{
	}
}
