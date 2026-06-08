using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "A6C97DFD-0FC0-49D7-94BE-AED4F31F27CE", CollectionChildItemType = typeof(Event), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/Events")]
public class EventCollection : PJClientCallable, IEnumerable<Event>, IEnumerable
{
	internal const string UrlSegment = "Events";

	internal const string UrlPath = "ProjectServer/Events";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Events";

	private Lazy<EventsDataSet> _eventData;

	private Lazy<Dictionary<int, Event>> _events;

	internal static EventCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new EventCollection()).Value;

	private EventCollection()
	{
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_eventData = new Lazy<EventsDataSet>(() => CallPSITag(1667229u, caller, (PSI psi) => psi.CSOMWebService.ReadEventsList()));
		Func<Dictionary<int, Event>> valueFactory = () => _eventData.Value.Event.OfType<EventsDataSet.EventRow>().ToDictionary((EventsDataSet.EventRow r) => r.EventId, (EventsDataSet.EventRow r) => CreateEvent(r));
		_events = new Lazy<Dictionary<int, Event>>(valueFactory);
	}

	private Event CreateEvent(EventsDataSet.EventRow row)
	{
		Event obj = new Event();
		obj.Id = row.EventId;
		obj.EventData = _eventData.Value;
		obj.EventRow = row;
		return obj;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public Event GetById(string objectId)
	{
		Event result = null;
		if (int.TryParse(objectId, NumberStyles.None, CultureInfo.InvariantCulture, out var result2))
		{
			result = GetByInt(result2);
		}
		return result;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public Event GetByInt(int id)
	{
		Event value = null;
		_events.Value.TryGetValue(id, out value);
		return value;
	}

	public IEnumerator<Event> GetEnumerator()
	{
		return _events.Value.Values.OrderBy((Event e) => e.Id).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
