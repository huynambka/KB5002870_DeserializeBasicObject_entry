using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal class SPDocumentLibraryRollbackEvents
{
	private List<SPDocumentLibraryRollBackEvent> events;

	public long StartChangeNumber { get; set; }

	public DateTime DateTimeUtcToRestore { get; set; }

	public SPChangeToken LastHandledChangeToken { get; set; }

	public int LastHandledIndex { get; set; }

	public bool ExceededMaxCapacity { get; set; }

	public int TotalNumberOfEventsToRestore { get; set; }

	public bool ContainsError { get; set; }

	public string ErrorInfo { get; set; }

	public List<SPDocumentLibraryRollBackEvent> Events => events;

	public SPDocumentLibraryRollbackEvents()
	{
		events = new List<SPDocumentLibraryRollBackEvent>();
		LastHandledIndex = -1;
		ContainsError = false;
		LastHandledChangeToken = new SPChangeToken();
	}

	public void AddEvent(SPDocumentLibraryRollBackEvent restoreEvent)
	{
		if (restoreEvent == null)
		{
			throw new ArgumentException("restoreEvent can't be null.");
		}
		events.Add(restoreEvent);
	}

	public void AddEvents(SPDocumentLibraryRollbackEvents eventsToAdd)
	{
		if (eventsToAdd == null)
		{
			throw new ArgumentException("eventsToAdd can't be null or empty.");
		}
		events.AddRange(eventsToAdd.Events);
	}

	public int GetEventCountByStatus(SPDocumentLibraryRestoreStatus status)
	{
		int num = 0;
		foreach (SPDocumentLibraryRollBackEvent @event in events)
		{
			if (@event.RestoreStatus == status)
			{
				num++;
			}
		}
		return num;
	}
}
