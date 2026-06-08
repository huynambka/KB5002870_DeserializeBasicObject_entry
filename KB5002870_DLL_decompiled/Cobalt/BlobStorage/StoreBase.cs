using System;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.BlobStorage;

public abstract class StoreBase
{
	public class UpdateEventArgs : EventArgs
	{
		public object UpdatingAgent { get; set; }
	}

	private readonly WeakRefInstanceList<EventHandler<UpdateEventArgs>> _updateEventHandlers = new WeakRefInstanceList<EventHandler<UpdateEventArgs>>();

	public abstract ArrayGuid UniqueId { get; }

	public int RuntimeChangeCount { get; private set; }

	public virtual HostBlobStore UnderlyingHostBlobStore => null;

	public virtual bool MultiSessionUpdatesSupported
	{
		get
		{
			if (UnderlyingHostBlobStore != null)
			{
				return UnderlyingHostBlobStore.MultiSessionUpdatesSupported;
			}
			return false;
		}
	}

	public virtual void RefreshCoherentView()
	{
	}

	public void IncreaseRuntimeChangeCount()
	{
		checked
		{
			RuntimeChangeCount++;
		}
	}

	public void AddUpdateEventHandler(EventHandler<UpdateEventArgs> eventHandler)
	{
		_updateEventHandlers.Add(eventHandler);
	}

	public void RaiseUpdateEvent(object updatingAgent)
	{
		foreach (EventHandler<UpdateEventArgs> instance in _updateEventHandlers.GetInstances())
		{
			instance(this, new UpdateEventArgs
			{
				UpdatingAgent = updatingAgent
			});
		}
	}
}
public abstract class StoreBase<TStore, TReader> : StoreBase where TStore : StoreBase<TStore, TReader> where TReader : StoreReader
{
	public abstract class UpdateBase
	{
		public TStore Store { get; private set; }

		public object UpdatingAgent { get; set; }

		public virtual Metrics UpdateMetrics => null;

		protected UpdateBase(TStore store)
		{
			Store = store;
		}

		public abstract void UpdateSupplementalStoreObject(SupplementalStoreObject supplementalStoreObject);

		public abstract void Commit();

		public abstract void Abort();
	}

	public abstract TReader Reader { get; }

	public abstract TReader GetSnapshot();
}
