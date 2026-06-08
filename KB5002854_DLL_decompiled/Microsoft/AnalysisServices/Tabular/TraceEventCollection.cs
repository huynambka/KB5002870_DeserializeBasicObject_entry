using System;
using System.Collections;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

[Guid("8294A436-B408-4594-A0D1-31B2C7F2904A")]
public sealed class TraceEventCollection : ICollection, IEnumerable
{
	private ArrayList items = new ArrayList();

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	public int Count => items.Count;

	public TraceEvent this[int index] => (TraceEvent)items[index];

	public TraceEvent this[TraceEventClass eventId]
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			TraceEvent traceEvent = Find(eventId);
			if (traceEvent == null)
			{
				throw Utils.CreateItemNotFoundException((object)eventId, "EventID", typeof(TraceEvent).Name);
			}
			return traceEvent;
		}
	}

	void ICollection.CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return items.GetEnumerator();
	}

	internal TraceEventCollection()
	{
	}

	public TraceEvent Find(TraceEventClass eventId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			if (((TraceEvent)items[i]).EventID == eventId)
			{
				return (TraceEvent)items[i];
			}
		}
		return null;
	}

	public int Add(TraceEvent item)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			throw new ArgumentNullException("item", SR.Collections_CannotAddANullItem);
		}
		if (item.owningCollection == this)
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInCollectionException(((object)item.EventID).ToString(), typeof(TraceEvent).Name, typeof(TraceEventCollection).Name));
		}
		if (item.owningCollection != null)
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInAnotherCollection(typeof(TraceEvent).Name, typeof(TraceEventCollection).Name));
		}
		if (Contains(item.EventID))
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInCollectionException(((object)item.EventID).ToString(), typeof(TraceEvent).Name, typeof(TraceEventCollection).Name));
		}
		item.owningCollection = this;
		return items.Add(item);
	}

	public TraceEvent Add(TraceEventClass eventId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (Contains(eventId))
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInCollectionException(((object)eventId).ToString(), typeof(TraceEvent).Name, typeof(TraceEventCollection).Name));
		}
		TraceEvent traceEvent = new TraceEvent(eventId);
		items.Add(traceEvent);
		traceEvent.owningCollection = this;
		return traceEvent;
	}

	public bool Contains(TraceEvent item)
	{
		return item.owningCollection == this;
	}

	public bool Contains(TraceEventClass eventId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			if (((TraceEvent)items[i]).EventID == eventId)
			{
				return true;
			}
		}
		return false;
	}

	public void Remove(TraceEvent item)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.owningCollection != this)
		{
			throw new InvalidOperationException(SR.Collections_ItemNotInCollectionException(((object)item.EventID).ToString()));
		}
		items.Remove(item);
		item.owningCollection = null;
	}

	public void Remove(TraceEventClass eventId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TraceEvent traceEvent = this[eventId];
		if (traceEvent == null)
		{
			throw new InvalidOperationException(SR.Collections_ItemNotInCollectionException(((object)eventId).ToString()));
		}
		items.Remove(traceEvent);
		traceEvent.owningCollection = null;
	}

	public void Clear()
	{
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			this[i].owningCollection = null;
		}
		items.Clear();
	}

	internal void CopyTo(TraceEventCollection col)
	{
		if (col == null)
		{
			throw new ArgumentNullException("col");
		}
		if (col != this)
		{
			col.Clear();
			int i = 0;
			for (int count = items.Count; i < count; i++)
			{
				col.Add(this[i].Clone());
			}
		}
	}
}
