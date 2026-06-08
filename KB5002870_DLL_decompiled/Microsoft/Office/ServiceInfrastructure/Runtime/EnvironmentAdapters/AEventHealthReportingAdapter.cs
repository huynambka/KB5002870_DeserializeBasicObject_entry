using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class AEventHealthReportingAdapter : IHealthReportingAdapter
{
	[Serializable]
	public class HealthReport
	{
		public string HealthMessage { get; set; }

		public string ComponentOwner { get; set; }

		public int? Severity { get; set; }
	}

	private class HealthStateInfo
	{
		public HealthStatus Health { get; set; }

		public HealthStatus PersistentHealth { get; set; }

		public DateTime LastTransition { get; set; }

		public HealthStateInfo(HealthStatus health, HealthStatus persistentHealth, DateTime lastTransition)
		{
			Health = health;
			PersistentHealth = persistentHealth;
			LastTransition = lastTransition;
		}
	}

	private Dictionary<Tuple<OfficeServiceType, short>, HealthStateInfo> _cachedHealthState;

	private readonly object _cacheLockObject = new object();

	private static readonly XmlSerializer HealthReportSerializer = new XmlSerializer(typeof(HealthReport));

	public const short WatchdogSelfHealthReportCategory = 10001;

	protected EventLog _eventLog;

	protected EventLog _healthEventLog;

	protected EventLog EventLog
	{
		get
		{
			return _eventLog;
		}
		set
		{
			if (_eventLog != null && _eventLog != value)
			{
				_eventLog.Dispose();
			}
			_eventLog = value;
		}
	}

	protected EventLog HealthEventLog
	{
		get
		{
			return _healthEventLog;
		}
		set
		{
			if (_healthEventLog != null && _healthEventLog != value)
			{
				_healthEventLog.Dispose();
			}
			_healthEventLog = value;
		}
	}

	public abstract bool HealthyStateAttained { get; }

	protected AEventHealthReportingAdapter(string eventLogName)
	{
		EventLog = new EventLog();
		EventLog.Log = eventLogName;
		EventLog.Source = ANtEventLogAdapter.EventSourceWatchdogs;
		if (ANtEventLogAdapter.SeparateHealthEventLogEnabled)
		{
			HealthEventLog = new EventLog();
			HealthEventLog.Log = ANtEventLogAdapter.HealthEventLogName;
			HealthEventLog.Source = ANtEventLogAdapter.HealthEventSource;
		}
		else
		{
			HealthEventLog = EventLog;
		}
	}

	protected AEventHealthReportingAdapter()
		: this("Microsoft Office Web Companions")
	{
	}

	~AEventHealthReportingAdapter()
	{
		_eventLog.Dispose();
		_healthEventLog.Dispose();
	}

	public virtual void ReportHealthProperties(OfficeServiceType watchdogAgent, IEnumerable<HealthResult> resultsToReport)
	{
		if (resultsToReport == null)
		{
			Log.TraceTag(5644367u, (LogCategory)392, Log.Level.Error, "Watchdog agent {0} has provided a null set of reports", watchdogAgent);
			return;
		}
		int num = 0;
		List<HealthResult> list = null;
		int num2 = 0;
		checked
		{
			while (list == null)
			{
				try
				{
					list = new List<HealthResult>(resultsToReport);
				}
				catch (InvalidOperationException)
				{
					num2++;
					Log.TraceTag(5644368u, (LogCategory)392, Log.Level.Warning, "Concurrent modification of results from watchdog agent {0}", watchdogAgent);
					if (num2 >= 10)
					{
						throw;
					}
				}
			}
			foreach (HealthResult item in list)
			{
				if (item != null)
				{
					ReportHealthProperty(watchdogAgent, item);
					num++;
				}
				else
				{
					Log.TraceTag(5644369u, (LogCategory)392, Log.Level.Warning, "Watchdog agent {0} has provided a null HealthResult", watchdogAgent);
				}
			}
			if (num == 0)
			{
				Log.TraceTag(5644370u, (LogCategory)392, Log.Level.Error, "Watchdog agent {0} provided no non-null health reports", watchdogAgent);
				return;
			}
			int eventID = AgentEventIdMap.GetEventID(watchdogAgent, persistentError: false);
			string eventMessageinXmlFormat = GetEventMessageinXmlFormat(string.Format(CultureInfo.InvariantCulture, "HealthReportingAdapter received {0} report(s) from {1} successfully.", new object[2] { num, watchdogAgent }), null, null);
			ANtEventLogAdapter.WriteEventEntry(EventLog, eventID, EventLogEntryType.Information, eventMessageinXmlFormat, 10001);
			if (ANtEventLogAdapter.SeparateHealthEventLogEnabled)
			{
				ANtEventLogAdapter.WriteEventEntry(HealthEventLog, eventID, EventLogEntryType.Information, eventMessageinXmlFormat, 10001);
			}
		}
	}

	public virtual void ReportWatchdogDisabledState(OfficeServiceType watchdogService)
	{
	}

	public abstract DateTime GetSystemStartupTime();

	public virtual IEnumerable<AgentHealthStatus> GetFullHealthStatus()
	{
		return GetFullHealthStatus(RuntimeSettings.Instance.WatchdogHealthTimeSpan.CurrentValue);
	}

	public IEnumerable<AgentHealthStatus> GetFullHealthStatus(TimeSpan healthInterval)
	{
		if (healthInterval < TimeSpan.Zero)
		{
			throw new ArgumentOutOfRangeException("healthInterval", "Timespan must be positive");
		}
		DateTime dateTime = DateTime.UtcNow - healthInterval;
		DateTime systemStartupTime = GetSystemStartupTime();
		DateTime oldestDesiredEventTime;
		if (systemStartupTime < dateTime)
		{
			Log.TraceTag(5644371u, (LogCategory)392, Log.Level.Info, "Rollout start time ({0}) is earlier than oldest time we want to consider ({1}), only looking for events that occurred after {1}", systemStartupTime, dateTime);
			oldestDesiredEventTime = dateTime;
		}
		else
		{
			Log.TraceTag(5644372u, (LogCategory)392, Log.Level.Info, "Only considering events that occurred on or after rollout start time: {0}", systemStartupTime);
			oldestDesiredEventTime = systemStartupTime;
		}
		return GetFullHealthStatus(".", oldestDesiredEventTime);
	}

	private Dictionary<Tuple<OfficeServiceType, short>, HealthStateInfo> CreateInitialCacheState()
	{
		Dictionary<Tuple<OfficeServiceType, short>, HealthStateInfo> dictionary = new Dictionary<Tuple<OfficeServiceType, short>, HealthStateInfo>();
		IEnumerable<AgentHealthStatus> fullHealthStatus = GetFullHealthStatus();
		if (fullHealthStatus != null)
		{
			foreach (AgentHealthStatus item in fullHealthStatus)
			{
				if (item.AllReports == null)
				{
					continue;
				}
				foreach (AgentWatchdogReport allReport in item.AllReports)
				{
					Tuple<OfficeServiceType, short> key = Tuple.Create<OfficeServiceType, short>(item.AgentType, allReport.CategoryId);
					dictionary[key] = new HealthStateInfo(allReport.Health, allReport.PersistentHealth, allReport.LastTransition);
				}
			}
		}
		return dictionary;
	}

	private void CacheHealthStateInfo(OfficeServiceType agentType, short categoryId, HealthStatus health)
	{
		HealthStateInfo value = null;
		_ = DateTime.UtcNow;
		lock (_cacheLockObject)
		{
			if (_cachedHealthState == null)
			{
				_cachedHealthState = CreateInitialCacheState();
			}
			Tuple<OfficeServiceType, short> key = Tuple.Create<OfficeServiceType, short>(agentType, categoryId);
			if (!_cachedHealthState.TryGetValue(key, out value))
			{
				value = new HealthStateInfo(health, HealthStatus.Okay, DateTime.UtcNow);
				_cachedHealthState.Add(key, value);
			}
			if (health != value.Health)
			{
				value.Health = health;
				value.LastTransition = DateTime.UtcNow;
			}
		}
	}

	private HealthStateInfo GetHealthStateInfo(OfficeServiceType agentType, short categoryId)
	{
		Tuple<OfficeServiceType, short> key = Tuple.Create<OfficeServiceType, short>(agentType, categoryId);
		HealthStateInfo value = null;
		lock (_cacheLockObject)
		{
			if (_cachedHealthState == null || !_cachedHealthState.TryGetValue(key, out value))
			{
				Log.TraceTag(5644373u, (LogCategory)392, Log.Level.Error, "Local health cache should not be empty here. (AgentType : '{0}' Category: '{1}')", agentType, categoryId);
				value = new HealthStateInfo(HealthStatus.Error, HealthStatus.Error, DateTime.UtcNow);
			}
		}
		return value;
	}

	private void ReportHealthProperty(OfficeServiceType watchdogAgent, HealthResult resultToReport)
	{
		if (resultToReport != null)
		{
			ReportHealthProperty(watchdogAgent, resultToReport.ServiceType, resultToReport.Category, resultToReport.CategoryName, resultToReport.Status, resultToReport.Message, resultToReport.ComponentOwner, resultToReport.Severity);
		}
	}

	private void ReportHealthProperty(OfficeServiceType watchdogAgentType, OfficeServiceType officeAgentType, short category, string categoryName, HealthStatus healthStatus, string message, string componentOwner, int? severity)
	{
		string eventString = GetEventString(watchdogAgentType, officeAgentType, categoryName, message, componentOwner, severity);
		GetEventLevels(healthStatus, out var eventLevel, out var logLevel);
		int eventID = AgentEventIdMap.GetEventID(officeAgentType, persistentError: false);
		ANtEventLogAdapter.WriteEventEntry(EventLog, eventID, eventLevel, eventString, category);
		if (ANtEventLogAdapter.SeparateHealthEventLogEnabled)
		{
			ANtEventLogAdapter.WriteEventEntry(HealthEventLog, eventID, eventLevel, eventString, category);
		}
		CacheHealthStateInfo(officeAgentType, category, healthStatus);
		Log.TraceTag(816006u, (LogCategory)392, logLevel, "Health report by {0}: Agent: {1}, eventId: {2}, eventType: {3}, categoryId: {4}, eventMessage: {5}", watchdogAgentType, officeAgentType, eventID, eventLevel, category, eventString);
		HealthStateInfo healthStateInfo = GetHealthStateInfo(officeAgentType, category);
		if (healthStateInfo == null)
		{
			return;
		}
		if (healthStateInfo.Health == HealthStatus.Error)
		{
			if (healthStateInfo.LastTransition.Add(RuntimeSettings.Instance.WatchdogPersistentErrorTime.CurrentValue).CompareTo(DateTime.UtcNow) < 0)
			{
				WritePersistentHealthEvent(watchdogAgentType, officeAgentType, category, EventLogEntryType.Error, eventString);
				healthStateInfo.PersistentHealth = HealthStatus.Error;
			}
		}
		else if (healthStateInfo.PersistentHealth == HealthStatus.Error)
		{
			WritePersistentHealthEvent(watchdogAgentType, officeAgentType, category, EventLogEntryType.Information, "All is well.");
			healthStateInfo.PersistentHealth = healthStateInfo.Health;
		}
	}

	private void WritePersistentHealthEvent(OfficeServiceType watchdogAgentType, OfficeServiceType officeAgentType, short category, EventLogEntryType entryType, string eventMessage)
	{
		int eventID = AgentEventIdMap.GetEventID(officeAgentType, persistentError: true);
		ANtEventLogAdapter.WriteEventEntry(EventLog, eventID, entryType, eventMessage, category);
		if (ANtEventLogAdapter.SeparateHealthEventLogEnabled)
		{
			ANtEventLogAdapter.WriteEventEntry(HealthEventLog, eventID, entryType, eventMessage, category);
		}
		Log.TraceTag(816007u, (LogCategory)392, (entryType == EventLogEntryType.Error) ? Log.Level.Error : Log.Level.Info, "Health report by {0} (persistent): Agent: {1}, eventId: {2}, eventType: {3}, categoryId: {4}", watchdogAgentType, officeAgentType, eventID, entryType, category);
	}

	private static void GetEventLevels(HealthStatus healthStatus, out EventLogEntryType eventLevel, out Log.Level logLevel)
	{
		switch (healthStatus)
		{
		case HealthStatus.Okay:
			eventLevel = EventLogEntryType.Information;
			logLevel = Log.Level.Info;
			break;
		case HealthStatus.Warning:
			eventLevel = EventLogEntryType.Warning;
			logLevel = Log.Level.Warning;
			break;
		default:
			eventLevel = EventLogEntryType.Error;
			logLevel = Log.Level.Error;
			break;
		}
	}

	private static HealthStatus GetHealthStatus(int eventLevel)
	{
		return eventLevel switch
		{
			4 => HealthStatus.Okay, 
			3 => HealthStatus.Warning, 
			_ => HealthStatus.Error, 
		};
	}

	private static string GetEventString(OfficeServiceType watchdogAgentType, OfficeServiceType officeAgentType, string categoryName, string message, string componentOwner, int? severity)
	{
		string message2 = (string.IsNullOrEmpty(categoryName) ? string.Format(CultureInfo.InvariantCulture, "{0} reported status for {1}. Reported status: {2}", new object[3] { watchdogAgentType, officeAgentType, message }) : string.Format(CultureInfo.InvariantCulture, "{0} reported status for {1} in category '{2}'. Reported status: {3}", watchdogAgentType, officeAgentType, categoryName, message));
		return GetEventMessageinXmlFormat(message2, componentOwner, severity);
	}

	private static string GetEventMessageinXmlFormat(string message, string componentOwner, int? severity)
	{
		HealthReport o = new HealthReport
		{
			HealthMessage = message,
			ComponentOwner = componentOwner,
			Severity = severity
		};
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			HealthReportSerializer.Serialize(textWriter, o);
		}
		return stringBuilder.ToString();
	}

	protected IEnumerable<AgentHealthStatus> GetFullHealthStatus(string machineName, DateTime oldestDesiredEventTime)
	{
		Log.TraceTag(5644376u, (LogCategory)392, Log.Level.Info, "Looking through event log for health events on machine \"{0}\" occurring on or after {1}", machineName, oldestDesiredEventTime);
		Dictionary<OfficeServiceType, Dictionary<short, AgentWatchdogReport>> dictionary = new Dictionary<OfficeServiceType, Dictionary<short, AgentWatchdogReport>>();
		string query = string.Format(CultureInfo.InvariantCulture, "*[System[Provider[@Name='{0}']]] and *[System[TimeCreated[@SystemTime >= '{1:yyyy-MM-ddTHH:mm:ss.ssssZ}']]]", new object[2] { HealthEventLog.Source, oldestDesiredEventTime });
		EventLogQuery eventQuery = new EventLogQuery(HealthEventLog.Log, PathType.LogName, query)
		{
			ReverseDirection = true
		};
		uint num = 0u;
		Stopwatch stopwatch = Stopwatch.StartNew();
		TimeSpan timeSpan = TimeSpan.Zero;
		if (!RuntimeSettings.Instance.DefaultSeverityForWatchdogFailures.TryGetCurrentValue(out var value))
		{
			value = 1;
		}
		using (EventLogReader eventLogReader = new EventLogReader(eventQuery))
		{
			while (true)
			{
				using EventRecord eventRecord = eventLogReader.ReadEvent();
				if (eventRecord == null)
				{
					break;
				}
				uint num2 = num % 64;
				if (num2 == 63)
				{
					timeSpan = stopwatch.Elapsed;
				}
				if (num2 == 0)
				{
					Log.TraceTag(8455263u, (LogCategory)392, Log.Level.Info, "Time taken to retrieve the batch of events of count 64 is {0:c}", stopwatch.Elapsed - timeSpan);
				}
				checked
				{
					num++;
					if (!eventRecord.Task.HasValue || eventRecord.Task.Value > 32767)
					{
						Log.TraceTag(8455264u, (LogCategory)392, Log.Level.Info, "Event with Id '{0}' is not created by OSI components.", eventRecord.Id);
						continue;
					}
					if (!eventRecord.TimeCreated.HasValue)
					{
						Log.TraceTag(8455265u, (LogCategory)392, Log.Level.Info, "Event with Id '{0}' is not created by OSI components as there is no create time tied to the event.", eventRecord.Id);
						continue;
					}
					short num3 = (short)eventRecord.Task.Value;
					int eventLevel = (eventRecord.Level.HasValue ? eventRecord.Level.Value : 0);
					DateTime dateTime = eventRecord.TimeCreated.Value.ToUniversalTime();
					IList<EventProperty> list = eventRecord.Properties ?? new List<EventProperty>();
					string text = ((list.Count > 0) ? (list[0].Value as string) : null);
					string componentOwner = null;
					OfficeServiceType serviceTypeFromEventId = AgentEventIdMap.GetServiceTypeFromEventId(eventRecord.Id);
					if (serviceTypeFromEventId == null)
					{
						Log.TraceTag(5644377u, (LogCategory)392, Log.Level.Error, "Event id {0} from source '{1}' does not map to an OfficeServiceType value, invalid health report detected, body follows: {2}", eventRecord.Id, eventRecord.ProviderName, text);
						continue;
					}
					HealthReport healthReport = GenerateHealthReportFromEvent(text, eventRecord.Id);
					if (healthReport != null && !string.IsNullOrWhiteSpace(healthReport.HealthMessage))
					{
						text = healthReport.HealthMessage;
						componentOwner = healthReport.ComponentOwner;
						value = (healthReport.Severity.HasValue ? healthReport.Severity.Value : value);
					}
					if (!dictionary.TryGetValue(serviceTypeFromEventId, out var value2))
					{
						value2 = (dictionary[serviceTypeFromEventId] = new Dictionary<short, AgentWatchdogReport>());
					}
					HealthStatus healthStatus = GetHealthStatus(eventLevel);
					if (!value2.TryGetValue(num3, out var value3))
					{
						if (eventRecord.Id > 40000)
						{
							dictionary[serviceTypeFromEventId][num3] = new AgentWatchdogReport(serviceTypeFromEventId, num3)
							{
								PersistentHealth = healthStatus,
								PersistentHealthUpdate = dateTime,
								ComponentOwner = componentOwner,
								Severity = value
							};
						}
						else
						{
							dictionary[serviceTypeFromEventId][num3] = new AgentWatchdogReport(serviceTypeFromEventId, num3)
							{
								Health = healthStatus,
								LastUpdate = dateTime,
								LastMessage = text,
								LastTransition = dateTime,
								ComponentOwner = componentOwner,
								Severity = value
							};
						}
					}
					else if (eventRecord.Id > 40000)
					{
						if (value3.PersistentHealthUpdate < dateTime)
						{
							value3.PersistentHealth = healthStatus;
							value3.PersistentHealthUpdate = dateTime;
							value3.ComponentOwner = componentOwner;
							value3.Severity = value;
						}
					}
					else if (value3.LastUpdate < dateTime)
					{
						value3.Health = healthStatus;
						value3.LastUpdate = dateTime;
						value3.LastMessage = text;
						value3.LastTransition = dateTime;
						value3.ComponentOwner = componentOwner;
						value3.Severity = value;
					}
					else if (!value3.HealthPrevious.HasValue)
					{
						if (value3.Health == healthStatus)
						{
							value3.LastTransition = dateTime;
							value3.ComponentOwner = componentOwner;
							value3.Severity = value;
						}
						else
						{
							value3.HealthPrevious = healthStatus;
							value3.ComponentOwner = componentOwner;
							value3.Severity = value;
						}
					}
					continue;
				}
			}
		}
		TimeSpan elapsed = stopwatch.Elapsed;
		Log.TraceTag(8455266u, (LogCategory)392, Log.Level.Info, "{0} events processed at the latest check in time {1:c}.", num, elapsed);
		List<AgentHealthStatus> list2 = new List<AgentHealthStatus>(dictionary.Count);
		foreach (KeyValuePair<OfficeServiceType, Dictionary<short, AgentWatchdogReport>> item in dictionary)
		{
			OfficeServiceType key = item.Key;
			list2.Add(new AgentHealthStatus(key, item.Value.Values.ToList()));
		}
		stopwatch.Stop();
		Log.TraceTag(8455267u, (LogCategory)392, Log.Level.Info, "Time elapsed {0:c} on reprocessing the reports in to list of agent statuses.", stopwatch.Elapsed - elapsed);
		return list2;
	}

	private static HealthReport GenerateHealthReportFromEvent(string entryMessage, int entryId)
	{
		HealthReport result = null;
		if (!string.IsNullOrWhiteSpace(entryMessage))
		{
			try
			{
				XmlReaderSettings settings = new XmlReaderSettings
				{
					ConformanceLevel = ConformanceLevel.Document,
					IgnoreWhitespace = true,
					IgnoreComments = true
				};
				using StringReader input = new StringReader(entryMessage);
				using XmlReader xmlReader = XmlReader.Create(input, settings);
				result = (HealthReport)HealthReportSerializer.Deserialize(xmlReader);
			}
			catch (InvalidOperationException ex)
			{
				Log.TraceTag(8455296u, (LogCategory)392, Log.Level.Warning, "Exception on deserialising the event log entry with Id '{0}' to HealthReport. {1}", entryId, ex);
			}
		}
		return result;
	}
}
