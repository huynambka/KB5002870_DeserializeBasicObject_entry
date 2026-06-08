using System;
using System.Threading.Tasks;
using Cobalt.ProgressReporting;

namespace Cobalt;

public static class AsyncUtils
{
	public class AsyncLazy<T> : Lazy<Task<T>>
	{
		public AsyncLazy(Func<T> valueFactory)
			: base((Func<Task<T>>)(() => Task.Run(valueFactory)))
		{
		}

		public AsyncLazy(Func<Task<T>> taskFactory)
			: base((Func<Task<T>>)(() => Task.Factory.StartNew(taskFactory).Unwrap()))
		{
		}
	}

	public static T Wait<T>(Task<T> task)
	{
		task.Wait();
		if (task.IsCanceled)
		{
			throw new OperationCanceledException();
		}
		if (task.IsFaulted)
		{
			throw task.Exception ?? new Exception();
		}
		if (!task.IsCompleted)
		{
			throw new InvalidOperationException();
		}
		return task.Result;
	}

	public static T WaitTask<T>(Task<T> task, Progress progress, IWorkValue amount, string taskName)
	{
		progress = progress ?? Progress.Nil;
		using Progress progress2 = progress.CreateChildProgress(amount, taskName);
		while (!task.Wait(200))
		{
			progress2.Tickle();
		}
		if (task.IsCanceled)
		{
			throw new OperationCanceledException();
		}
		if (task.IsFaulted)
		{
			throw task.Exception ?? new Exception();
		}
		if (!task.IsCompleted)
		{
			throw new InvalidOperationException();
		}
		return task.Result;
	}

	public static T WaitTask<T>(Task<T> task, Progress progress, string taskName)
	{
		return WaitTask(task, progress, default(NoWorkValue), taskName);
	}

	public static void Wait(Task task)
	{
		task.Wait();
		if (task.IsCanceled)
		{
			throw new OperationCanceledException();
		}
		if (task.IsFaulted)
		{
			throw task.Exception ?? new Exception();
		}
		if (!task.IsCompleted)
		{
			throw new InvalidOperationException();
		}
	}

	public static void WaitTask(Task task, Progress progress, IWorkValue amount, string taskName)
	{
		progress = progress ?? Progress.Nil;
		using Progress progress2 = progress.CreateChildProgress(amount, taskName);
		while (!task.Wait(200))
		{
			progress2.Tickle();
		}
		if (task.IsCanceled)
		{
			throw new OperationCanceledException();
		}
		if (task.IsFaulted)
		{
			throw task.Exception ?? new Exception();
		}
		if (!task.IsCompleted)
		{
			throw new InvalidOperationException();
		}
	}

	public static void WaitTask(Task task, Progress progress, string taskName)
	{
		WaitTask(task, progress, default(NoWorkValue), taskName);
	}

	public static void RunTask(Action<Progress> action, Progress progress, IWorkValue amount, string taskName)
	{
		progress = progress ?? Progress.Nil;
		Progress childProgress = progress.CreateChildProgress(amount, taskName);
		try
		{
			Task task = Task.Factory.StartNew(delegate
			{
				action(childProgress);
			});
			while (!task.Wait(200))
			{
				childProgress.Tickle();
			}
		}
		catch (AggregateException ex)
		{
			throw ex.GetBaseException();
		}
		finally
		{
			if (childProgress != null)
			{
				((IDisposable)childProgress).Dispose();
			}
		}
	}

	public static void RunTask(Action<Progress> action, Progress progress, string taskName)
	{
		RunTask(action, progress, default(NoWorkValue), taskName);
	}
}
