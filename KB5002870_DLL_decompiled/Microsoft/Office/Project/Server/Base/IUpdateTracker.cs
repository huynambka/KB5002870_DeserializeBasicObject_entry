using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Base;

public interface IUpdateTracker
{
	IEnumerable<TrackedUpdate> Updates { get; }

	bool HasUpdates { get; }

	void AddUpdate(TrackedUpdate update);

	void ResetUpdateTracking();
}
