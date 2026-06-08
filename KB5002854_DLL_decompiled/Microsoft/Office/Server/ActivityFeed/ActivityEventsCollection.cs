using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel.Syndication;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ActivityEventsCollection : IEnumerable<ActivityEvent>, IEnumerable
{
	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal void Initialize(ActivityManager objManager, long publisherEntityId, string publisherAccountName, bool isPublished, DateTime minEventTime, int maxEvents, int asSeenBy)
	{
	}

	internal void Populate()
	{
	}

	internal void Populate(bool fSkipSecurityTrim)
	{
	}

	internal ActivityEventsCollection(ActivityManager objManager, long publisherEntityId, string publisherAccountName, bool isPublished, DateTime minEventTime, int maxEvents, int asSeenBy, bool fSkipSecurityTrim)
	{
	}

	internal ActivityEventsCollection(ActivityManager objManager, long publisherEntityId, string publisherAccountName, bool isPublished, DateTime minEventTime, int maxEvents, int asSeenBy)
	{
	}

	internal ActivityEventsCollection(ActivityManager objManager, long publisherEntityId, string publisherAccountName, bool isPublished, DateTime minEventTime, int maxEvents)
	{
	}

	internal ActivityEventsCollection(ActivityManager objManager, long publisherEntityId, string publisherAccountName, bool isPublished, DateTime minEventTime)
	{
	}

	public void Clear()
	{
	}

	public void Refresh()
	{
	}

	public ActivityEvent Create(ActivityType activityType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Add(ActivityEvent activityEvent)
	{
	}

	public void Remove(ActivityEvent activityEvent)
	{
	}

	internal void RemoveAt(int i)
	{
	}

	public void Commit()
	{
	}

	public SyndicationFeed CreateFeed(ContentType ct)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void FillFeed(SyndicationFeed feed, ActivityTypesCollection activityTypes, ContentType ct)
	{
	}

	public SyndicationFeed CreateAndFillFeed(ActivityTypesCollection activityTypes, ContentType ct)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<ActivityEvent> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
