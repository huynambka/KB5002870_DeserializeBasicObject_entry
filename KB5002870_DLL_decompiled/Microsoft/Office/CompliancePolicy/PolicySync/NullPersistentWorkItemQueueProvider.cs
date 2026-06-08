using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public sealed class NullPersistentWorkItemQueueProvider : IWorkItemQueueProvider
{
	public void Enqueue(WorkItemBase item)
	{
	}

	public void Update(WorkItemBase item)
	{
	}

	public void Delete(WorkItemBase item)
	{
	}

	public IList<WorkItemBase> Dequeue(int maxCount)
	{
		throw new NotSupportedException("Dequeue is not supported by persistent Q provider");
	}

	public IList<WorkItemBase> GetAll()
	{
		throw new NotSupportedException("Dequeue is not supported by persistent Q provider");
	}

	public bool IsEmpty()
	{
		throw new NotSupportedException("IsEmpty is not supported by persistent Q provider");
	}

	public void OnWorkItemCompleted(WorkItemBase item)
	{
		throw new NotSupportedException("Dequeue is not supported by persistent Q provider");
	}

	public void OnAllWorkItemDispatched()
	{
		throw new NotSupportedException("Dequeue is not supported by persistent Q provider");
	}
}
