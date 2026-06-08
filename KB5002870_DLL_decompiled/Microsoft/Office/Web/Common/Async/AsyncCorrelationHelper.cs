using System;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.Async;

public static class AsyncCorrelationHelper
{
	public static Task RunInBackground(Action action)
	{
		return RunInBackground(action, CancellationToken.None);
	}

	public static Task<TResult> RunInBackground<TResult>(Func<TResult> function)
	{
		return RunInBackground(function, CancellationToken.None);
	}

	public static Task RunInBackground(Func<Task> function)
	{
		return RunInBackground(function, CancellationToken.None);
	}

	public static Task<TResult> RunInBackground<TResult>(Func<Task<TResult>> function)
	{
		return RunInBackground(function, CancellationToken.None);
	}

	public static Task RunInBackground(Action action, CancellationToken cancellationToken)
	{
		return Task.Factory.StartNew(action, cancellationToken, TaskCreationOptions.DenyChildAttach, CreateCorrelatingTaskScheduler());
	}

	public static Task<TResult> RunInBackground<TResult>(Func<TResult> function, CancellationToken cancellationToken)
	{
		return Task.Factory.StartNew(function, cancellationToken, TaskCreationOptions.DenyChildAttach, CreateCorrelatingTaskScheduler());
	}

	public static Task RunInBackground(Func<Task> function, CancellationToken cancellationToken)
	{
		return Task.Factory.StartNew(function, cancellationToken, TaskCreationOptions.DenyChildAttach, CreateCorrelatingTaskScheduler()).Unwrap();
	}

	public static Task<TResult> RunInBackground<TResult>(Func<Task<TResult>> function, CancellationToken cancellationToken)
	{
		return Task.Factory.StartNew(function, cancellationToken, TaskCreationOptions.DenyChildAttach, CreateCorrelatingTaskScheduler()).Unwrap();
	}

	public static Task<TResult> RunInBackground<TResult>(TaskFactory factory, Func<TResult> function)
	{
		return RunInBackground(factory, function, CancellationToken.None);
	}

	public static Task RunInBackground(TaskFactory factory, Action action)
	{
		return RunInBackground(factory, action, CancellationToken.None);
	}

	public static Task<TResult> RunInBackground<TResult>(TaskFactory factory, Func<Task<TResult>> function)
	{
		return RunInBackground(factory, function, CancellationToken.None);
	}

	public static Task RunInBackground(TaskFactory factory, Func<Task> function)
	{
		return RunInBackground(factory, function, CancellationToken.None);
	}

	public static Task<TResult> RunInBackground<TResult>(TaskFactory factory, Func<TResult> function, CancellationToken cancellationToken)
	{
		Guid correlation = Log.CorrelationGet();
		return factory.StartNew(delegate
		{
			ClearCorrelations();
			using (new CorrelationStarter(correlation))
			{
				return function();
			}
		}, cancellationToken, TaskCreationOptions.DenyChildAttach, factory.Scheduler);
	}

	public static Task RunInBackground(TaskFactory factory, Action action, CancellationToken cancellationToken)
	{
		return RunInBackground(factory, delegate
		{
			action();
			return true;
		}, cancellationToken);
	}

	public static Task<TResult> RunInBackground<TResult>(TaskFactory factory, Func<Task<TResult>> function, CancellationToken cancellationToken)
	{
		Guid correlation = Log.CorrelationGet();
		return factory.StartNew(async delegate
		{
			ClearCorrelations();
			using (new CorrelationStarter(correlation))
			{
				return await function();
			}
		}, cancellationToken, TaskCreationOptions.DenyChildAttach, factory.Scheduler).Unwrap();
	}

	public static Task RunInBackground(TaskFactory factory, Func<Task> function, CancellationToken cancellationToken)
	{
		return RunInBackground(factory, async delegate
		{
			await function();
			return true;
		}, cancellationToken);
	}

	public static Task FromAsync(IAsyncResult asyncResult, Action<IAsyncResult> endMethod)
	{
		return Task.Factory.FromAsync(asyncResult, endMethod, Task.Factory.CreationOptions, CreateCorrelatingTaskScheduler());
	}

	public static Task<TResult> FromAsync<TResult>(IAsyncResult asyncResult, Func<IAsyncResult, TResult> endMethod)
	{
		return Task.Factory.FromAsync(asyncResult, endMethod, Task.Factory.CreationOptions, CreateCorrelatingTaskScheduler());
	}

	public static SynchronizationContext InitCorrelatedSynchronizationContext()
	{
		SynchronizationContext current = SynchronizationContext.Current;
		SynchronizationContext.SetSynchronizationContext(new CorrelateSynchronizationContext(Log.CorrelationGet()));
		return current;
	}

	private static void ClearCorrelations()
	{
		Guid guid = Log.CorrelationGet();
		while (guid != Guid.Empty)
		{
			Log.CorrelationEnd();
			guid = Log.CorrelationGet();
		}
	}

	private static TaskScheduler CreateCorrelatingTaskScheduler()
	{
		return new SynchronizationContextTaskScheduler(new CorrelateSynchronizationContext(Log.CorrelationGet()));
	}
}
