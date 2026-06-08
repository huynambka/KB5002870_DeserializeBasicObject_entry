using System;

namespace Microsoft.Office.Web.Common.Helpers;

public interface IDelayedWorkHelper<T>
{
	void EnqueueDelayedWork(Action workItem);

	void RunAllDelayedWork();

	bool TryEnqueueDelayedWork(Action workItem, T workId);

	bool ContainsDelayedWorkId(T workId);
}
