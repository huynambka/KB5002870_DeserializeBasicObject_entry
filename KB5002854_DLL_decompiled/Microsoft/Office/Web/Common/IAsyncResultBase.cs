using System;

namespace Microsoft.Office.Web.Common;

public interface IAsyncResultBase<T> : IAsyncResult, IDisposable
{
	IAsyncResult SetCompleted(T result);

	IAsyncResult SetCompleted(T result, bool completedSynchronously);

	IAsyncResult SetCompleted(Exception e);

	IAsyncResult SetCompleted(Exception e, bool completedSynchronously);

	IAsyncResult SetCompleted(T result, Exception e, bool completedSynchronously);

	T WaitForCompletion();
}
