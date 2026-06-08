using System;

namespace Microsoft.Office.Project.Server.Base;

public abstract class UpdateTrackerDispatcher<TIdType>
{
	private IUpdateTracker _tracker;

	private TrackedUpdatesInfo<TIdType> _cachedSummary;

	protected abstract TIdType UpdateTrackingId { get; }

	public bool HasUpdates => _tracker.HasUpdates;

	public TrackedUpdatesInfo<TIdType> UpdateSummary
	{
		get
		{
			if (_cachedSummary == null)
			{
				_cachedSummary = new TrackedUpdatesInfo<TIdType>(UpdateTrackingId, _tracker.Updates);
			}
			return _cachedSummary;
		}
	}

	protected UpdateTrackerDispatcher(IUpdateTracker tracker)
	{
		if (tracker == null)
		{
			throw new ArgumentNullException("tracker");
		}
		_tracker = tracker;
	}

	public void AddUpdate(TrackedUpdate update)
	{
		_cachedSummary = null;
		_tracker.AddUpdate(update);
	}

	public void ResetUpdateTracking()
	{
		_cachedSummary = null;
		_tracker.ResetUpdateTracking();
	}
}
public abstract class UpdateTrackerDispatcher<TIdType, TTrackerType> : UpdateTrackerDispatcher<TIdType> where TTrackerType : IUpdateTracker, new()
{
	protected UpdateTrackerDispatcher()
		: base((IUpdateTracker)new TTrackerType())
	{
	}
}
