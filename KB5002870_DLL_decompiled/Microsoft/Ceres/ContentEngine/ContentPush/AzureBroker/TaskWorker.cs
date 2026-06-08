using System;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class TaskWorker : AbstractWorker
{
	private readonly Action<object> actionWithObjectParam;

	private readonly Action actionWithoutParam;

	private readonly CancellationToken token;

	private readonly string instance;

	private readonly bool catchAll;

	private long iterations;

	private long isDone;

	private readonly TimeSpan sleepTimeOnException = TimeSpan.FromMilliseconds(5000.0);

	private readonly object parameterObject;

	public TaskWorker(Action<object> action, CancellationToken token, string name, string instance, bool catchAll, object parameterObject)
		: this(null, action, token, name, instance, catchAll, parameterObject)
	{
	}

	public TaskWorker(Action action, CancellationToken token, string name, string instance, bool catchAll)
		: this(action, null, token, name, instance, catchAll, null)
	{
	}

	private TaskWorker(Action actionWithoutParam, Action<object> actionWithObjectParam, CancellationToken token, string name, string instance, bool catchAll, object parameterObject)
		: base(name, true)
	{
		if (actionWithObjectParam != null && actionWithoutParam != null)
		{
			throw new ArgumentException("TaskWorker can't have two actions");
		}
		this.token = token;
		this.instance = instance;
		this.catchAll = catchAll;
		this.actionWithoutParam = actionWithoutParam;
		this.actionWithObjectParam = actionWithObjectParam;
		this.parameterObject = parameterObject;
		((AbstractWorker)this).EnableDangerousInterrupts();
	}

	protected override void DoInitially()
	{
		ULS.SendTraceTag(7174287u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker {0}: Thread {1} DoInitially", new object[2]
		{
			instance,
			((AbstractWorker)this).Name
		});
	}

	protected override void DoWorkIteration()
	{
		try
		{
			if (token.IsCancellationRequested)
			{
				((AbstractWorker)this).InitiateGentleStop();
				return;
			}
			iterations++;
			if (actionWithObjectParam != null)
			{
				actionWithObjectParam(parameterObject);
			}
			else
			{
				actionWithoutParam();
			}
		}
		catch (OperationCanceledException ex)
		{
			ULS.SendTraceTag(7886423u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Broker {0}: Thread {1} got exception after {2} iterations: {3}", new object[4]
			{
				instance,
				((AbstractWorker)this).Name,
				iterations,
				ex
			});
			((AbstractWorker)this).InitiateGentleStop();
		}
		catch (ThreadInterruptedException ex2)
		{
			ULS.SendTraceTag(7886424u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Broker {0}: Thread {1} got exception after {2} iterations: {3}", new object[4]
			{
				instance,
				((AbstractWorker)this).Name,
				iterations,
				ex2
			});
			throw Extensions.PreserveStackTrace((Exception)ex2);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (ThreadAbortException)
		{
			throw;
		}
		catch (FailComponentException ex5)
		{
			ULS.SendTraceTag(8262464u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Broker {0}: Thread {1} got fail component exception after {2} iterations: {3}", new object[4]
			{
				instance,
				((AbstractWorker)this).Name,
				iterations,
				ex5
			});
			throw Extensions.PreserveStackTrace((Exception)ex5);
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(7174288u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Broker {0}: Thread {1} got exception after {2} iterations: {3} {4}", new object[5]
			{
				instance,
				((AbstractWorker)this).Name,
				iterations,
				ex6.GetType(),
				ex6.StackTrace
			});
			if (!catchAll)
			{
				throw new InvalidOperationException("Unexpected exception: " + ex6.GetType(), ex6);
			}
			((AbstractWorker)this).Sleep((int)sleepTimeOnException.TotalMilliseconds);
		}
	}

	protected override void DoFinally()
	{
		ULS.SendTraceTag(7174289u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker {0}: Thread {1} entered DoFinally after {2} iterations. Cancellation? {3}", new object[4]
		{
			instance,
			((AbstractWorker)this).Name,
			iterations,
			token.IsCancellationRequested
		});
		Interlocked.Increment(ref isDone);
	}

	public bool IsDone()
	{
		return Interlocked.Read(ref isDone) != 0;
	}
}
