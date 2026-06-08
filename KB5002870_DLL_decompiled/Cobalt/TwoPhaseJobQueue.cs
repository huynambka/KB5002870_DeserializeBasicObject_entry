using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cobalt.AllMetrics;

namespace Cobalt;

public class TwoPhaseJobQueue
{
	private class JobInfo
	{
		public int Id { get; set; }

		public ITwoPhaseJob TheJob { get; set; }

		public bool Completed { get; set; }

		public object JobData { get; set; }

		public TwoPhaseJobMetrics Metrics { get; private set; }

		public JobInfo()
		{
			Metrics = new TwoPhaseJobMetrics();
		}
	}

	private class ThreadSafeStopwatch
	{
		private long _ticks = DateTime.Now.Ticks;

		public TimeSpan Elapsed => new TimeSpan(checked(DateTime.Now.Ticks - _ticks));
	}

	private readonly List<JobInfo> _jobInfos;

	private readonly CancellationTokenSource _cancellationTokenSource;

	private readonly List<Task> _tasks;

	private readonly ThreadSafeStopwatch _stopwatch;

	public int Count
	{
		get
		{
			lock (_jobInfos)
			{
				return _jobInfos.Count((JobInfo j) => !j.Completed);
			}
		}
	}

	public TwoPhaseJobQueueMetrics Metrics
	{
		get
		{
			TwoPhaseJobQueueMetrics twoPhaseJobQueueMetrics = new TwoPhaseJobQueueMetrics();
			twoPhaseJobQueueMetrics.JobTimings = _jobInfos.Select((JobInfo j) => j.Metrics);
			return twoPhaseJobQueueMetrics;
		}
	}

	public TwoPhaseJobQueue()
	{
		_cancellationTokenSource = new CancellationTokenSource();
		_jobInfos = new List<JobInfo>();
		_tasks = new List<Task>();
		_stopwatch = new ThreadSafeStopwatch();
	}

	public void EnqueueJob(ITwoPhaseJob job)
	{
		if (_cancellationTokenSource.Token.IsCancellationRequested)
		{
			throw new Exception("One of the earlier apply udpate job was canceled.");
		}
		JobInfo jobInfo = new JobInfo();
		jobInfo.TheJob = job;
		JobInfo jobInfo2 = jobInfo;
		lock (_jobInfos)
		{
			jobInfo2.Id = _jobInfos.Count;
			_jobInfos.Add(jobInfo2);
		}
		job.Id = jobInfo2.Id;
		Log.WriteTag(34719074u, ComponentId.TwoPhaseJobQueue, Log.Level.Verbose, "TwoPhaseJobQueue: Enqueued a new job #{0}", jobInfo2.Id);
		Task item = ExecuteJob(jobInfo2, _cancellationTokenSource.Token, _tasks.LastOrDefault());
		_tasks.Add(item);
	}

	public void WaitForJobs()
	{
		Log.WriteTag(34719075u, ComponentId.TwoPhaseJobQueue, Log.Level.Verbose, "TwoPhaseJobQueue: Waiting for all {0} jobs finish", _tasks.Count);
		Task.WaitAll(_tasks.ToArray());
		Log.WriteTag(34719104u, ComponentId.TwoPhaseJobQueue, Log.Level.Verbose, "TwoPhaseJobQueue: All jobs finished. status: {0}", string.Join(", ", _tasks.Select((Task t) => t.Status.ToString()).ToArray()));
	}

	private async Task ExecuteJob(JobInfo info, CancellationToken cancellationToken, Task prerequisiteForPhase2)
	{
		try
		{
			info.Metrics.Phase1StartTime = _stopwatch.Elapsed;
			info.JobData = await info.TheJob.ExecutePhase1();
			info.Metrics.Phase1FinishTime = _stopwatch.Elapsed;
			cancellationToken.ThrowIfCancellationRequested();
			if (prerequisiteForPhase2 != null)
			{
				Log.WriteTag(34719105u, ComponentId.TwoPhaseJobQueue, Log.Level.Verbose, "TwoPhaseJobQueue: Job #{0}: Waiting for earlier job to finish.", info.Id);
				await prerequisiteForPhase2;
				cancellationToken.ThrowIfCancellationRequested();
			}
			info.Metrics.Phase2StartTime = _stopwatch.Elapsed;
			info.TheJob.ExecutePhase2(info.JobData);
			info.Metrics.Phase2FinishTime = _stopwatch.Elapsed;
			lock (_jobInfos)
			{
				info.Completed = true;
			}
		}
		catch (Exception ex)
		{
			try
			{
				info.TheJob.CleanUp(info.JobData);
			}
			catch
			{
			}
			_cancellationTokenSource.Cancel();
			Log.WriteTag(34719106u, ComponentId.TwoPhaseJobQueue, Log.Level.Error, "TwoPhaseJobQueue: Job #{0}: Error executing job. Cancelling all jobs. {1}", info.Id, ex);
			throw;
		}
	}
}
