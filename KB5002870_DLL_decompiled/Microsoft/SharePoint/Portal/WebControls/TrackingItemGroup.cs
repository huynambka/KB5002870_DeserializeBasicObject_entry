using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class TrackingItemGroup
{
	private Dictionary<EventInterval, TrackingItemCollection> m_trackingItems = new Dictionary<EventInterval, TrackingItemCollection>();

	public int Count => checked(AlertItems.Count + NonAlertItems.Count);

	public TrackingItemCollection AlertItems => GetCollection(EventInterval.Alerts);

	public TrackingItemCollection NonAlertItems
	{
		get
		{
			TrackingItemCollection trackingItemCollection = new TrackingItemCollection();
			foreach (EventInterval value in Enum.GetValues(typeof(EventInterval)))
			{
				if (!value.Equals(EventInterval.Alerts))
				{
					TrackingItemCollection collection = GetCollection(value);
					trackingItemCollection.AddRange(collection);
				}
			}
			return trackingItemCollection;
		}
	}

	public void Add(TrackingItem item)
	{
		TrackingItemCollection collection = GetCollection(item.EventInterval);
		collection.Add(item);
	}

	private TrackingItemCollection GetCollection(EventInterval interval)
	{
		TrackingItemCollection trackingItemCollection = null;
		if (m_trackingItems.ContainsKey(interval))
		{
			trackingItemCollection = m_trackingItems[interval];
		}
		else
		{
			trackingItemCollection = new TrackingItemCollection();
			m_trackingItems.Add(interval, trackingItemCollection);
		}
		return trackingItemCollection;
	}
}
