using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal static class TaskUtils
{
	private static Task completedTask;

	internal static Task CompletedTask
	{
		get
		{
			if (completedTask == null)
			{
				TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
				taskCompletionSource.SetResult(null);
				completedTask = taskCompletionSource.Task;
			}
			return completedTask;
		}
	}

	internal static Task<T> GetCompletedTask<T>(T value)
	{
		TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
		taskCompletionSource.SetResult(value);
		return taskCompletionSource.Task;
	}

	internal static Task GetFaultedTask(Exception exception)
	{
		return GetFaultedTask<object>(exception);
	}

	internal static Task<T> GetFaultedTask<T>(Exception exception)
	{
		TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
		taskCompletionSource.SetException(exception);
		return taskCompletionSource.Task;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	internal static Task GetTaskForSynchronousOperation(Action synchronousOperation)
	{
		try
		{
			synchronousOperation();
			return CompletedTask;
		}
		catch (Exception ex)
		{
			if (!ExceptionUtils.IsCatchableExceptionType(ex))
			{
				throw;
			}
			return GetFaultedTask(ex);
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	internal static Task<T> GetTaskForSynchronousOperation<T>(Func<T> synchronousOperation)
	{
		try
		{
			T value = synchronousOperation();
			return GetCompletedTask(value);
		}
		catch (Exception ex)
		{
			if (!ExceptionUtils.IsCatchableExceptionType(ex))
			{
				throw;
			}
			return GetFaultedTask<T>(ex);
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	internal static Task GetTaskForSynchronousOperationReturningTask(Func<Task> synchronousOperation)
	{
		try
		{
			return synchronousOperation();
		}
		catch (Exception ex)
		{
			if (!ExceptionUtils.IsCatchableExceptionType(ex))
			{
				throw;
			}
			return GetFaultedTask(ex);
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	internal static Task<TResult> GetTaskForSynchronousOperationReturningTask<TResult>(Func<Task<TResult>> synchronousOperation)
	{
		try
		{
			return synchronousOperation();
		}
		catch (Exception ex)
		{
			if (!ExceptionUtils.IsCatchableExceptionType(ex))
			{
				throw;
			}
			return GetFaultedTask<TResult>(ex);
		}
	}

	internal static Task FollowOnSuccessWith(this Task antecedentTask, Action<Task> operation)
	{
		return FollowOnSuccessWithImplementation(antecedentTask, delegate(Task t)
		{
			operation(t);
			return (object)null;
		});
	}

	internal static Task<TFollowupTaskResult> FollowOnSuccessWith<TFollowupTaskResult>(this Task antecedentTask, Func<Task, TFollowupTaskResult> operation)
	{
		return FollowOnSuccessWithImplementation(antecedentTask, operation);
	}

	internal static Task FollowOnSuccessWith<TAntecedentTaskResult>(this Task<TAntecedentTaskResult> antecedentTask, Action<Task<TAntecedentTaskResult>> operation)
	{
		return FollowOnSuccessWithImplementation(antecedentTask, delegate(Task t)
		{
			operation((Task<TAntecedentTaskResult>)t);
			return (object)null;
		});
	}

	internal static Task<TFollowupTaskResult> FollowOnSuccessWith<TAntecedentTaskResult, TFollowupTaskResult>(this Task<TAntecedentTaskResult> antecedentTask, Func<Task<TAntecedentTaskResult>, TFollowupTaskResult> operation)
	{
		return FollowOnSuccessWithImplementation(antecedentTask, (Task t) => operation((Task<TAntecedentTaskResult>)t));
	}

	internal static Task FollowOnSuccessWithTask(this Task antecedentTask, Func<Task, Task> operation)
	{
		TaskCompletionSource<Task> taskCompletionSource = new TaskCompletionSource<Task>();
		antecedentTask.ContinueWith(delegate(Task taskToContinueOn)
		{
			FollowOnSuccessWithContinuation(taskToContinueOn, taskCompletionSource, operation);
		}, TaskContinuationOptions.ExecuteSynchronously);
		return taskCompletionSource.Task.Unwrap();
	}

	internal static Task<TFollowupTaskResult> FollowOnSuccessWithTask<TFollowupTaskResult>(this Task antecedentTask, Func<Task, Task<TFollowupTaskResult>> operation)
	{
		TaskCompletionSource<Task<TFollowupTaskResult>> taskCompletionSource = new TaskCompletionSource<Task<TFollowupTaskResult>>();
		antecedentTask.ContinueWith(delegate(Task taskToContinueOn)
		{
			FollowOnSuccessWithContinuation(taskToContinueOn, taskCompletionSource, operation);
		}, TaskContinuationOptions.ExecuteSynchronously);
		return taskCompletionSource.Task.Unwrap();
	}

	internal static Task FollowOnSuccessWithTask<TAntecedentTaskResult>(this Task<TAntecedentTaskResult> antecedentTask, Func<Task<TAntecedentTaskResult>, Task> operation)
	{
		TaskCompletionSource<Task> taskCompletionSource = new TaskCompletionSource<Task>();
		antecedentTask.ContinueWith(delegate(Task<TAntecedentTaskResult> taskToContinueOn)
		{
			FollowOnSuccessWithContinuation(taskToContinueOn, taskCompletionSource, (Task taskForOperation) => operation((Task<TAntecedentTaskResult>)taskForOperation));
		}, TaskContinuationOptions.ExecuteSynchronously);
		return taskCompletionSource.Task.Unwrap();
	}

	internal static Task<TFollowupTaskResult> FollowOnSuccessWithTask<TAntecedentTaskResult, TFollowupTaskResult>(this Task<TAntecedentTaskResult> antecedentTask, Func<Task<TAntecedentTaskResult>, Task<TFollowupTaskResult>> operation)
	{
		TaskCompletionSource<Task<TFollowupTaskResult>> taskCompletionSource = new TaskCompletionSource<Task<TFollowupTaskResult>>();
		antecedentTask.ContinueWith(delegate(Task<TAntecedentTaskResult> taskToContinueOn)
		{
			FollowOnSuccessWithContinuation(taskToContinueOn, taskCompletionSource, (Task taskForOperation) => operation((Task<TAntecedentTaskResult>)taskForOperation));
		}, TaskContinuationOptions.ExecuteSynchronously);
		return taskCompletionSource.Task.Unwrap();
	}

	internal static Task FollowOnFaultWith(this Task antecedentTask, Action<Task> operation)
	{
		return FollowOnFaultWithImplementation(antecedentTask, (Task t) => (object)null, operation);
	}

	internal static Task<TResult> FollowOnFaultWith<TResult>(this Task<TResult> antecedentTask, Action<Task<TResult>> operation)
	{
		return FollowOnFaultWithImplementation(antecedentTask, (Task t) => ((Task<TResult>)t).Result, delegate(Task t)
		{
			operation((Task<TResult>)t);
		});
	}

	internal static Task<TResult> FollowOnFaultAndCatchExceptionWith<TResult, TExceptionType>(this Task<TResult> antecedentTask, Func<TExceptionType, TResult> catchBlock) where TExceptionType : Exception
	{
		return FollowOnFaultAndCatchExceptionWithImplementation(antecedentTask, (Task t) => ((Task<TResult>)t).Result, catchBlock);
	}

	internal static Task FollowAlwaysWith(this Task antecedentTask, Action<Task> operation)
	{
		return antecedentTask.FollowAlwaysWithImplementation((Task t) => (object)null, operation);
	}

	internal static Task<TResult> FollowAlwaysWith<TResult>(this Task<TResult> antecedentTask, Action<Task<TResult>> operation)
	{
		return antecedentTask.FollowAlwaysWithImplementation((Task t) => ((Task<TResult>)t).Result, delegate(Task t)
		{
			operation((Task<TResult>)t);
		});
	}

	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", Justification = "Need to access t.Exception to invoke the getter which will mark the Task to not throw the exception.")]
	internal static Task IgnoreExceptions(this Task task)
	{
		task.ContinueWith(delegate(Task t)
		{
			_ = t.Exception;
		}, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		return task;
	}

	internal static TaskScheduler GetTargetScheduler(this TaskFactory factory)
	{
		return factory.Scheduler ?? TaskScheduler.Current;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Stores the exception so that it doesn't bring down the process but isntead rethrows on the task calling thread.")]
	internal static Task Iterate(this TaskFactory factory, IEnumerable<Task> source)
	{
		IEnumerator<Task> enumerator = source.GetEnumerator();
		TaskCompletionSource<object> trc = new TaskCompletionSource<object>(null, factory.CreationOptions);
		trc.Task.ContinueWith(delegate
		{
			enumerator.Dispose();
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		Action<Task> recursiveBody = null;
		recursiveBody = delegate(Task antecedent)
		{
			try
			{
				if (antecedent != null && antecedent.IsFaulted)
				{
					trc.TrySetException(antecedent.Exception);
				}
				else if (enumerator.MoveNext())
				{
					Task current = enumerator.Current;
					current.ContinueWith(recursiveBody).IgnoreExceptions();
				}
				else
				{
					trc.TrySetResult(null);
				}
			}
			catch (Exception ex)
			{
				if (!ExceptionUtils.IsCatchableExceptionType(ex))
				{
					throw;
				}
				if (ex is OperationCanceledException ex2 && ex2.CancellationToken == factory.CancellationToken)
				{
					trc.TrySetCanceled();
				}
				else
				{
					trc.TrySetException(ex);
				}
			}
		};
		factory.StartNew(delegate
		{
			recursiveBody(null);
		}, CancellationToken.None, TaskCreationOptions.None, factory.GetTargetScheduler()).IgnoreExceptions();
		return trc.Task;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	private static void FollowOnSuccessWithContinuation<TResult>(Task antecedentTask, TaskCompletionSource<TResult> taskCompletionSource, Func<Task, TResult> operation)
	{
		switch (antecedentTask.Status)
		{
		case TaskStatus.RanToCompletion:
			try
			{
				taskCompletionSource.TrySetResult(operation(antecedentTask));
				break;
			}
			catch (Exception ex)
			{
				if (!ExceptionUtils.IsCatchableExceptionType(ex))
				{
					throw;
				}
				taskCompletionSource.TrySetException(ex);
				break;
			}
		case TaskStatus.Faulted:
			taskCompletionSource.TrySetException(antecedentTask.Exception);
			break;
		case TaskStatus.Canceled:
			taskCompletionSource.TrySetCanceled();
			break;
		}
	}

	private static Task<TResult> FollowOnSuccessWithImplementation<TResult>(Task antecedentTask, Func<Task, TResult> operation)
	{
		TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
		antecedentTask.ContinueWith(delegate(Task taskToContinueOn)
		{
			FollowOnSuccessWithContinuation(taskToContinueOn, taskCompletionSource, operation);
		}, TaskContinuationOptions.ExecuteSynchronously).IgnoreExceptions();
		return taskCompletionSource.Task;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	private static Task<TResult> FollowOnFaultWithImplementation<TResult>(Task antecedentTask, Func<Task, TResult> getTaskResult, Action<Task> operation)
	{
		TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
		antecedentTask.ContinueWith(delegate(Task t)
		{
			switch (t.Status)
			{
			case TaskStatus.RanToCompletion:
				taskCompletionSource.TrySetResult(getTaskResult(t));
				break;
			case TaskStatus.Faulted:
				try
				{
					operation(t);
					taskCompletionSource.TrySetException(t.Exception);
					break;
				}
				catch (Exception ex)
				{
					if (ExceptionUtils.IsCatchableExceptionType(ex))
					{
						AggregateException exception = new AggregateException(t.Exception, ex);
						taskCompletionSource.TrySetException(exception);
						break;
					}
					throw;
				}
			case TaskStatus.Canceled:
				taskCompletionSource.TrySetCanceled();
				break;
			}
		}, TaskContinuationOptions.ExecuteSynchronously).IgnoreExceptions();
		return taskCompletionSource.Task;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	private static Task<TResult> FollowOnFaultAndCatchExceptionWithImplementation<TResult, TExceptionType>(Task antecedentTask, Func<Task, TResult> getTaskResult, Func<TExceptionType, TResult> catchBlock) where TExceptionType : Exception
	{
		TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
		antecedentTask.ContinueWith(delegate(Task t)
		{
			switch (t.Status)
			{
			case TaskStatus.RanToCompletion:
				taskCompletionSource.TrySetResult(getTaskResult(t));
				break;
			case TaskStatus.Faulted:
			{
				Exception ex = t.Exception;
				if (ex is AggregateException ex2)
				{
					AggregateException ex3 = ex2.Flatten();
					if (ex3.InnerExceptions.Count == 1)
					{
						ex = ex3.InnerExceptions[0];
					}
				}
				if (ex is TExceptionType)
				{
					try
					{
						taskCompletionSource.TrySetResult(catchBlock((TExceptionType)ex));
						break;
					}
					catch (Exception ex4)
					{
						if (ExceptionUtils.IsCatchableExceptionType(ex4))
						{
							AggregateException exception = new AggregateException(ex, ex4);
							taskCompletionSource.TrySetException(exception);
							break;
						}
						throw;
					}
				}
				taskCompletionSource.TrySetException(ex);
				break;
			}
			case TaskStatus.Canceled:
				taskCompletionSource.TrySetCanceled();
				break;
			}
		}, TaskContinuationOptions.ExecuteSynchronously).IgnoreExceptions();
		return taskCompletionSource.Task;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	private static Task<TResult> FollowAlwaysWithImplementation<TResult>(this Task antecedentTask, Func<Task, TResult> getTaskResult, Action<Task> operation)
	{
		TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>();
		antecedentTask.ContinueWith(delegate(Task t)
		{
			Exception ex = null;
			try
			{
				operation(t);
			}
			catch (Exception ex2)
			{
				if (!ExceptionUtils.IsCatchableExceptionType(ex2))
				{
					throw;
				}
				ex = ex2;
			}
			switch (t.Status)
			{
			case TaskStatus.RanToCompletion:
				if (ex != null)
				{
					taskCompletionSource.TrySetException(ex);
				}
				else
				{
					taskCompletionSource.TrySetResult(getTaskResult(t));
				}
				break;
			case TaskStatus.Faulted:
			{
				Exception ex3 = t.Exception;
				if (ex != null)
				{
					ex3 = new AggregateException(ex3, ex);
				}
				taskCompletionSource.TrySetException(ex3);
				break;
			}
			case TaskStatus.Canceled:
				if (ex != null)
				{
					taskCompletionSource.TrySetException(ex);
				}
				else
				{
					taskCompletionSource.TrySetCanceled();
				}
				break;
			}
		}, TaskContinuationOptions.ExecuteSynchronously).IgnoreExceptions();
		return taskCompletionSource.Task;
	}
}
