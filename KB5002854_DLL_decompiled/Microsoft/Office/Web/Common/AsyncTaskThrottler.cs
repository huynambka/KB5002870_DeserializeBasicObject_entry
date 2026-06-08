using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public class AsyncTaskThrottler<TInput, TOutput>
{
	private class Task
	{
		public TInput Input;

		public AsyncResult<TOutput> Result;

		public bool StartedSynchronously;
	}

	public delegate IAsyncResult BeginTaskCallback(TInput input, AsyncCallback callback, object state);

	public delegate TOutput EndTaskCallback(IAsyncResult result);

	private BeginTaskCallback _beginTask;

	private EndTaskCallback _endTask;

	private int _maxTasks;

	private int _runningTasks;

	private Queue<Task> _tasks;

	public AsyncTaskThrottler(BeginTaskCallback beginTask, EndTaskCallback endTask, int maxTasks)
	{
		_beginTask = beginTask;
		_endTask = endTask;
		_maxTasks = maxTasks;
		_runningTasks = 0;
		_tasks = new Queue<Task>(maxTasks);
	}

	public IAsyncResult BeginTask(TInput input, AsyncCallback callback, object state)
	{
		Task task = new Task();
		task.Input = input;
		task.Result = new AsyncResult<TOutput>(callback, state);
		lock (_tasks)
		{
			_tasks.Enqueue(task);
		}
		DispatchTask(task);
		return task.Result;
	}

	public TOutput EndTask(IAsyncResult result)
	{
		return ((AsyncResult<TOutput>)result).WaitForCompletion();
	}

	private void DispatchTask(Task syncTask)
	{
		bool flag = false;
		while (!flag)
		{
			Task task;
			lock (_tasks)
			{
				if (_tasks.Count == 0 || _runningTasks >= _maxTasks)
				{
					break;
				}
				task = _tasks.Dequeue();
				Interlocked.Increment(ref _runningTasks);
			}
			flag = true;
			task.StartedSynchronously = task == syncTask;
			try
			{
				_beginTask(task.Input, OnTaskComplete, task);
			}
			catch (Exception e)
			{
				flag = false;
				Interlocked.Decrement(ref _runningTasks);
				task.Result.SetCompleted(default(TOutput), e, task.StartedSynchronously);
			}
		}
	}

	private void OnTaskComplete(IAsyncResult result)
	{
		Task task = (Task)result.AsyncState;
		TOutput result2 = default(TOutput);
		Exception e = null;
		try
		{
			result2 = _endTask(result);
		}
		catch (Exception ex)
		{
			e = ex;
		}
		Interlocked.Decrement(ref _runningTasks);
		DispatchTask(null);
		task.Result.SetCompleted(result2, e, task.StartedSynchronously && result.CompletedSynchronously);
	}
}
