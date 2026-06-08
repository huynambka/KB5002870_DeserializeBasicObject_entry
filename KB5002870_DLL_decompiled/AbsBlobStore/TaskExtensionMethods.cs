using System;
using System.Threading;
using System.Threading.Tasks;

namespace AbsBlobStore;

public static class TaskExtensionMethods
{
	public static async Task<T> WithCancellation<T>(this Task<T> task, CancellationToken cancellationToken)
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		Action<object> callback = delegate(object s)
		{
			((TaskCompletionSource<bool>)s).TrySetResult(result: true);
		};
		using (cancellationToken.Register(callback, tcs, useSynchronizationContext: false))
		{
			if (task != await Task.WhenAny(task, tcs.Task).ConfigureAwait(continueOnCapturedContext: false))
			{
				throw new OperationCanceledException(cancellationToken);
			}
		}
		return await task.ConfigureAwait(continueOnCapturedContext: false);
	}
}
