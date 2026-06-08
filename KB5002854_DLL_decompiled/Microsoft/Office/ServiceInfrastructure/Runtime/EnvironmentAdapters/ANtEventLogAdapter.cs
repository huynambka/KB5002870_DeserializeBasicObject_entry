using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security;
using System.Text.RegularExpressions;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class ANtEventLogAdapter : EventLogAdapterBase
{
	private EventLog _eventLog;

	private object _eventLogLock = new object();

	private static bool _shouldTraceEvents = true;

	private const string EventSourceWatchdogsDefault = "Web Companion Monitoring";

	private const string SeparateHealthEventLogEnabledSettingName = "SeparateHealthEventLogEnabled";

	private const string HealthEventSourceWatchdogsSettingName = "HealthEventSourceWatchdogs";

	private const string HealthEventSourceWatchdogsDefault = "Health Result";

	private const string HealthEventLogWatchdogsSettingName = "HealthEventLogWatchdogs";

	private const string HealthEventLogWatchdogsDefault = "OSI Health Management";

	private static string _eventSourceWatchdogs;

	public const string EventLogName = "Microsoft Office Web Companions";

	private static string _healthEventLogName;

	private static string _healthEventSource;

	private static bool? _separateHealthEventLogEnabled;

	private const int _maxLogSize = 262144;

	private readonly Dictionary<EventId, EventMetadata> _validEvents;

	public static bool ShouldTraceEvents
	{
		get
		{
			return _shouldTraceEvents;
		}
		set
		{
			_shouldTraceEvents = value;
		}
	}

	public static string EventSourceWatchdogs
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_eventSourceWatchdogs))
			{
				_eventSourceWatchdogs = Config.GetValue("EventSourceWatchdogs", "Web Companion Monitoring");
			}
			return _eventSourceWatchdogs;
		}
	}

	public static string HealthEventLogName
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_healthEventLogName))
			{
				_healthEventLogName = Config.GetSettingWithClusterFallback("HealthEventLogWatchdogs", "OSI Health Management");
			}
			return _healthEventLogName;
		}
	}

	public static string HealthEventSource
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_healthEventSource))
			{
				_healthEventSource = Config.GetSettingWithClusterFallback("HealthEventSourceWatchdogs", "Health Result");
			}
			return _healthEventSource;
		}
	}

	public static bool SeparateHealthEventLogEnabled
	{
		get
		{
			if (!_separateHealthEventLogEnabled.HasValue)
			{
				_separateHealthEventLogEnabled = Config.GetSettingWithClusterFallback("SeparateHealthEventLogEnabled", defaultValue: false);
			}
			return _separateHealthEventLogEnabled.Value;
		}
	}

	protected ANtEventLogAdapter(Dictionary<EventId, EventMetadata> validEvents)
	{
		if (validEvents == null)
		{
			throw new ArgumentNullException("validEvents");
		}
		_validEvents = validEvents;
	}

	public IEnumerable<EventMetadata> GetValidEventsMetadata()
	{
		return _validEvents.Values.AsEnumerable();
	}

	public static void EnsureEventSources(string eventLogName)
	{
		try
		{
			if (HostEnvironment.EventLogAdapter is ANtEventLogAdapter aNtEventLogAdapter)
			{
				foreach (string item in (from eventMetadata in aNtEventLogAdapter.GetValidEventsMetadata()
					select ((EventMetadata)(ref eventMetadata)).Product).Distinct())
				{
					EnsureEventSource(item, eventLogName);
				}
			}
			EnsureEventSource(EventSourceWatchdogs, eventLogName);
		}
		catch (SecurityException)
		{
			if (ShouldTraceEvents)
			{
				Log.Trace((LogCategory)385, Log.Level.Error, "Event source creation triggered a SecurityException.");
			}
		}
	}

	private static void EnsureEventSource(string source, string eventLogName)
	{
		if (!EventLog.SourceExists(source))
		{
			if (ShouldTraceEvents)
			{
				Log.Trace((LogCategory)385, Log.Level.Verbose, "Creating event source: {0}", source);
			}
			EventLog.CreateEventSource(source, eventLogName);
		}
	}

	public override void WriteEventTag(uint tag, EventId id, params object[] insertionData)
	{
		if (id == null)
		{
			throw new ArgumentNullException("id");
		}
		if (!_validEvents.TryGetValue(id, out var value))
		{
			Log.TraceTag(tag, (LogCategory)385, Log.Level.Error, "The event '{0}' is not valid for the current environment", id);
			return;
		}
		string message = GetEventString(((EventMetadata)(ref value)).Message, insertionData);
		PreProcessTrace(tag, ((EventMetadata)(ref value)).Product, ref message);
		lock (_eventLogLock)
		{
			if (_eventLog.Source != ((EventMetadata)(ref value)).Product)
			{
				_eventLog.Source = ((EventMetadata)(ref value)).Product;
			}
			WriteEventEntry(_eventLog, checked((int)((EventMetadata)(ref value)).Id), ((EventMetadata)(ref value)).Type, message, 0);
		}
		if (ShouldTraceEvents)
		{
			Log.TraceTag(tag, (LogCategory)385, Log.Level.Verbose, "An event was fired: id: {0}, eventId: {1}, eventType: {2}, eventMessage: {3}", id, ((EventMetadata)(ref value)).Id, ((EventMetadata)(ref value)).Type, message);
		}
	}

	private static string GetEventString(string eventMessage, object[] insertionData)
	{
		if (insertionData == null)
		{
			return eventMessage;
		}
		string text = eventMessage.Replace("{", "{{").Replace("}", "}}");
		MatchCollection matchCollection = Regex.Matches(text, "%(\\d+)");
		checked
		{
			for (int num = matchCollection.Count - 1; num >= 0; num--)
			{
				Match match = matchCollection[num];
				text = text.Remove(match.Index, match.Length).Insert(match.Index, "{" + (Convert.ToInt32(match.Groups[1].ToString(), CultureInfo.InvariantCulture) - 1) + "}");
			}
			text = text.Replace("%n", Environment.NewLine);
			return string.Format(CultureInfo.InvariantCulture, text, insertionData);
		}
	}

	public static void WriteEventEntry(EventLog log, int id, EventLogEntryType type, string eventMessage, short category)
	{
		try
		{
			log?.WriteEntry(eventMessage, type, id, category);
		}
		catch (SecurityException)
		{
			if (ShouldTraceEvents)
			{
				Log.Trace((LogCategory)385, Log.Level.Error, "Event write triggered a SecurityException.");
			}
		}
	}

	protected virtual bool PreProcessTrace(uint tagId, string category, ref string message)
	{
		return false;
	}

	protected void CreateEventLog(string eventLogName)
	{
		EventLog eventLog = new EventLog(eventLogName);
		try
		{
			eventLog.MaximumKilobytes = 262144L;
			eventLog.ModifyOverflowPolicy(OverflowAction.OverwriteAsNeeded, 7);
		}
		catch (SecurityException)
		{
			if (ShouldTraceEvents)
			{
				Log.Trace((LogCategory)385, Log.Level.Info, "Updating the event log properties triggered a SecurityException.");
			}
		}
		catch (InvalidOperationException)
		{
			if (ShouldTraceEvents)
			{
				Log.Trace((LogCategory)385, Log.Level.Info, "Updating the event log properties triggered a InvalidOperationException.");
			}
		}
		lock (_eventLogLock)
		{
			_eventLog = eventLog;
		}
	}
}
