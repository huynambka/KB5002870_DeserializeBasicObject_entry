using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventLog
{
	internal delegate void AfterStartEventLogHandler();

	internal delegate void AfterViewSwitchEventLogHandler();

	internal const int Version = 1;

	private List<Event> _events;

	private bool _containsCustomControlEvents;

	internal AfterStartEventLogHandler AfterStartEventLogCallback;

	internal AfterViewSwitchEventLogHandler AfterViewSwitchEventCallback;

	private static List<EventType> _nonPTCEventsTypes = new List<EventType>
	{
		EventType.CancelClose,
		EventType.Close,
		EventType.DeleteListItem,
		EventType.Print,
		EventType.Save,
		EventType.EndSessionAndRefresh,
		EventType.CustomControlValue
	};

	public List<Event> Events => _events;

	public EventLogStart StartEntry => (EventLogStart)Events[0];

	internal bool ContainsCustomControlEvents => _containsCustomControlEvents;

	internal bool ChangesDocument
	{
		get
		{
			foreach (Event @event in Events)
			{
				if (@event.ChangesDocument)
				{
					return true;
				}
			}
			return false;
		}
	}

	private static bool ParseEventLogVersion(string strEventLog, out int version, out int startIndex)
	{
		version = 0;
		startIndex = 0;
		int num = strEventLog.IndexOf(' ', startIndex);
		if (num == -1)
		{
			version = 1;
			startIndex = strEventLog.Length;
			return true;
		}
		if (int.TryParse(strEventLog.Substring(startIndex, num - startIndex), NumberStyles.Any, CultureInfo.InvariantCulture, out version))
		{
			startIndex = num + 1;
			return true;
		}
		version = -1;
		return false;
	}

	public void LoadFromString(string strEventLog)
	{
		_events = new List<Event>();
		_containsCustomControlEvents = false;
		strEventLog = strEventLog.Replace("\0", "");
		int result = -1;
		int startIndex = 0;
		int version = 0;
		if (!ParseEventLogVersion(strEventLog, out version, out startIndex) || version != 1)
		{
			ULS.SendTraceTag(1831891043u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Unsupported event log version: [{0}]", version);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.BadEventLog);
		}
		while (startIndex < strEventLog.Length)
		{
			int num = strEventLog.IndexOf(';', startIndex);
			if (num == -1)
			{
				break;
			}
			if (int.TryParse(strEventLog.Substring(startIndex, num - startIndex), NumberStyles.Any, CultureInfo.InvariantCulture, out result) && result >= 0 && result <= 36)
			{
				Event obj = CreateEvent((EventType)result);
				if (obj == null)
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.BadEventLog);
				}
				startIndex = num + 1;
				if (!obj.TryParse(strEventLog, startIndex, out startIndex))
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.BadEventLog);
				}
				_events.Add(obj);
				if (obj.Type == EventType.CustomControlValue)
				{
					_containsCustomControlEvents = true;
				}
				continue;
			}
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.BadEventLog);
		}
	}

	internal static Event CreateEvent(EventType eventType)
	{
		Event result = null;
		switch (eventType)
		{
		case EventType.Change:
			result = new EventChange();
			break;
		case EventType.Click:
			result = new EventClick();
			break;
		case EventType.XCollectionInsertBefore:
			result = new EventXCollectionInsertBefore();
			break;
		case EventType.XCollectionInsertAfter:
			result = new EventXCollectionInsertAfter();
			break;
		case EventType.XCollectionRemove:
			result = new EventXCollectionRemove();
			break;
		case EventType.XCollectionRemoveAll:
			result = new EventXCollectionRemoveAll();
			break;
		case EventType.XOptionalInsert:
			result = new EventXOptionalInsert();
			break;
		case EventType.XOptionalRemove:
			result = new EventXOptionalRemove();
			break;
		case EventType.StartEventLog:
			result = new EventLogStart();
			break;
		case EventType.Submit:
			result = new EventSubmit();
			break;
		case EventType.EndSessionAndRefresh:
			result = new EventEndSessionAndRefresh();
			break;
		case EventType.SwitchView:
			result = new EventSwitchView();
			break;
		case EventType.RichTextChange:
			result = new EventRichTextChange();
			break;
		case EventType.ShowDialog:
			result = new EventShowDialog();
			break;
		case EventType.Save:
			result = new EventSave();
			break;
		case EventType.Close:
			result = new EventClose();
			break;
		case EventType.CancelClose:
			result = new EventCancelClose();
			break;
		case EventType.DeleteSignature:
			result = new EventDeleteSignature();
			break;
		case EventType.FileAttachment:
			result = new EventFileAttachment(EventType.FileAttachment);
			break;
		case EventType.Print:
			result = new EventPrint();
			break;
		case EventType.TextListInsert:
			result = new EventTextListInsert();
			break;
		case EventType.TextListMergeDelete:
			result = new EventTextListMergeDelete();
			break;
		case EventType.CustomControlValue:
			result = new EventCustomControlValue();
			break;
		case EventType.XReplaceReplace:
			result = new EventXReplaceReplace();
			break;
		case EventType.XCollectionRefreshFilter:
			result = new EventXCollectionRefreshFilter();
			break;
		case EventType.BaseListFilter:
			result = new EventBaseListFilter();
			break;
		case EventType.SharePointFileAttachmentAdd:
			result = new EventSharePointFileAttachmentAdd();
			break;
		case EventType.SharePointFileAttachmentDelete:
			result = new EventSharePointFileAttachmentDelete();
			break;
		case EventType.InlinePicture:
			result = new EventFileAttachment(EventType.InlinePicture);
			break;
		case EventType.DeleteListItem:
			result = new EventDeleteListItem();
			break;
		case EventType.DualBoundChange:
			result = new EventDualBoundChange();
			break;
		}
		return result;
	}

	internal void Add(Event entry)
	{
		if (_events == null)
		{
			_events = new List<Event>();
		}
		_events.Add(entry);
	}

	internal static bool IsMainProcessOnlyEvent(Event srcEvent)
	{
		if (srcEvent != null)
		{
			return _nonPTCEventsTypes.Contains(srcEvent.Type);
		}
		return true;
	}

	internal static EventLog GetNonPTCEventLog(EventLog eventLogSrc)
	{
		EventLog eventLog = null;
		if (eventLogSrc != null)
		{
			foreach (Event @event in eventLogSrc.Events)
			{
				if (IsMainProcessOnlyEvent(@event))
				{
					if (eventLog == null)
					{
						eventLog = new EventLog();
						eventLog.Add(eventLogSrc.Events[0]);
					}
					eventLog.Add(@event);
				}
			}
			if (eventLog != null)
			{
				EventLogStart eventLogStart = eventLogSrc.Events[0] as EventLogStart;
				EventLogStart eventLogStart2 = eventLog.Events[0] as EventLogStart;
				if (eventLogSrc.Events.Count > eventLog.Events.Count)
				{
					eventLogStart2.EventLogId = eventLogStart.EventLogId + 1;
				}
			}
		}
		return eventLog;
	}
}
