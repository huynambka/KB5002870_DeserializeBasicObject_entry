using System;
using Microsoft.Ceres.Common.Utils.Concurrent;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public class WordBreakerRunner
{
	private readonly object mutex = new object();

	private BreakTextWorker currentWorker;

	private volatile bool done;

	internal WordBreakerRunner()
	{
	}

	internal void SetWorker(BreakTextWorker worker)
	{
		lock (mutex)
		{
			while (currentWorker != null)
			{
				WorkerMonitor.Wait(mutex, 1000);
			}
			currentWorker = worker;
			WorkerMonitor.Pulse(mutex);
		}
	}

	public void SetDone()
	{
		done = true;
	}

	public void Run()
	{
		while (true)
		{
			lock (mutex)
			{
				while (currentWorker == null)
				{
					WorkerMonitor.Wait(mutex, 1000);
					if (currentWorker == null && done)
					{
						return;
					}
				}
				if (currentWorker != null)
				{
					try
					{
						currentWorker.Run();
					}
					catch (Exception)
					{
					}
					currentWorker = null;
					WorkerMonitor.Pulse(mutex);
				}
			}
		}
	}
}
