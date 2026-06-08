using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.Dar;

public abstract class DarTaskQueue
{
	public IEnumerable<DarTask> Dequeue(int count, DarTaskCategory category)
	{
		return Dequeue(count, category, null);
	}

	public abstract IEnumerable<DarTask> Dequeue(int count, DarTaskCategory category, object availableResource);

	public abstract void Enqueue(DarTask darTask);

	public abstract void UpdateTask(DarTask task);

	public abstract void DeleteTasks(DarFilter filter);

	public abstract IEnumerable<DarTask> GetTasks(DarFilter filter);

	public abstract IEnumerable<DarTask> GetLastScheduledTasks(string tenantId);
}
