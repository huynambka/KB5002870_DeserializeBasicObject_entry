using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Base;

public class UpdateTracker : IUpdateTracker
{
	private List<TrackedUpdate> _updates = new List<TrackedUpdate>();

	public bool HasUpdates => _updates.Count > 0;

	public IEnumerable<TrackedUpdate> Updates => _updates.AsReadOnly();

	public virtual void AddUpdate(TrackedUpdate update)
	{
		_updates.Add(update);
	}

	public virtual void ResetUpdateTracking()
	{
		_updates.Clear();
	}
}
