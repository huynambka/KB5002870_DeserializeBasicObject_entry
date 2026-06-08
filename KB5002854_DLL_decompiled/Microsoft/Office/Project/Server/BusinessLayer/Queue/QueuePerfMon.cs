using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Project.Server.BusinessLayer.Perfmon;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QueuePerfMon : IQueuePerfMon, IDisposable
{
	private class SqlCallCounter
	{
		private int _sqlCallCount;

		private int _sqlCallRetryCount;

		private SecondsCountWindow _sqlCallsLastMinute;

		private SecondsCountWindow _sqlRetriesLastMinute;

		private CountWindow _sqlCallsLastHour;

		private CountWindow _sqlRetriesLastHour;

		private HoursCountWindow _sqlCallsLastDay;

		private HoursCountWindow _sqlRetriesLastDay;

		private DateTime _counterStartTime;

		public int SqlCallCount
		{
			get
			{
				lock (this)
				{
					return _sqlCallCount;
				}
			}
		}

		public int SqlCallRetryCount
		{
			get
			{
				lock (this)
				{
					return _sqlCallRetryCount;
				}
			}
		}

		public int SqlCallsLastMinute
		{
			get
			{
				lock (this)
				{
					return _sqlCallsLastMinute.LastPeriodCount;
				}
			}
		}

		public int SqlRetriesLastMinute
		{
			get
			{
				lock (this)
				{
					return _sqlRetriesLastMinute.LastPeriodCount;
				}
			}
		}

		public int PercentSqlRetriesLastMinute
		{
			get
			{
				lock (this)
				{
					if (_sqlCallsLastMinute.LastPeriodCount > 0)
					{
						return _sqlRetriesLastMinute.LastPeriodCount * 100 / _sqlCallsLastMinute.LastPeriodCount;
					}
					return 0;
				}
			}
		}

		public int SqlCallsLastHour
		{
			get
			{
				lock (this)
				{
					return _sqlCallsLastHour.LastPeriodCount;
				}
			}
		}

		public int SqlRetriesLastHour
		{
			get
			{
				lock (this)
				{
					return _sqlRetriesLastHour.LastPeriodCount;
				}
			}
		}

		public int PercentSqlRetriesLastHour
		{
			get
			{
				lock (this)
				{
					if (_sqlCallsLastHour.LastPeriodCount > 0)
					{
						return _sqlRetriesLastHour.LastPeriodCount * 100 / _sqlCallsLastHour.LastPeriodCount;
					}
					return 0;
				}
			}
		}

		public int SqlCallsLastDay
		{
			get
			{
				lock (this)
				{
					return _sqlCallsLastDay.LastPeriodCount;
				}
			}
		}

		public int SqlRetriesLastDay
		{
			get
			{
				lock (this)
				{
					return _sqlRetriesLastDay.LastPeriodCount;
				}
			}
		}

		public int PercentSqlRetriesLastDay
		{
			get
			{
				lock (this)
				{
					if (_sqlCallsLastDay.LastPeriodCount > 0)
					{
						return _sqlRetriesLastDay.LastPeriodCount * 100 / _sqlCallsLastDay.LastPeriodCount;
					}
					return 0;
				}
			}
		}

		public int SqlCallsPerHour
		{
			get
			{
				lock (this)
				{
					TimeSpan timeSpan = DateTime.UtcNow - _counterStartTime;
					if (timeSpan.Hours > 0)
					{
						return SqlCallsLastDay / Math.Min(timeSpan.Hours, 24);
					}
					return SqlCallsLastDay;
				}
			}
		}

		public SqlCallCounter()
		{
			_sqlCallsLastMinute = new SecondsCountWindow(60);
			_sqlRetriesLastMinute = new SecondsCountWindow(60);
			_sqlCallsLastHour = new CountWindow(60);
			_sqlRetriesLastHour = new CountWindow(60);
			_sqlCallsLastDay = new HoursCountWindow(24);
			_sqlRetriesLastDay = new HoursCountWindow(24);
			_counterStartTime = DateTime.UtcNow;
		}

		public void SqlCall()
		{
			lock (this)
			{
				_sqlCallCount++;
				_sqlCallsLastMinute.Update(1);
				_sqlCallsLastHour.Update(1);
				_sqlCallsLastDay.Update(1);
			}
		}

		public void SqlRetry()
		{
			lock (this)
			{
				_sqlCallRetryCount++;
				_sqlRetriesLastMinute.Update(1);
				_sqlRetriesLastHour.Update(1);
				_sqlRetriesLastDay.Update(1);
			}
		}
	}

	private class QueueDepthCounter
	{
		private int _queueDepthCount;

		private int _queueDepthUpdateCount;

		private int _queueDepthTotalCount;

		private SecondsCountWindow _newJobsLastMinute;

		private HoursCountWindow _newJobsLastDay;

		private HoursCountWindow _samplesLastDay;

		public int AverageQueueDepthLastDay => _newJobsLastDay.LastPeriodCount / _samplesLastDay.LastPeriodCount;

		public int QueueDepthCount => _queueDepthCount;

		public int JobsLastMinute => _newJobsLastMinute.LastPeriodCount;

		public int JobsLastDay => _newJobsLastDay.LastPeriodCount;

		public QueueDepthCounter()
		{
			_newJobsLastMinute = new SecondsCountWindow(60);
			_newJobsLastDay = new HoursCountWindow(24);
			_samplesLastDay = new HoursCountWindow(24);
		}

		public void Update(int depth, int newJobs)
		{
			_queueDepthCount = depth;
			_queueDepthTotalCount += depth;
			_queueDepthUpdateCount++;
			_newJobsLastMinute.Update(newJobs);
			_newJobsLastDay.Update(newJobs);
			_samplesLastDay.Update(1);
		}
	}

	private class JobStats
	{
		private SecondsCountWindow _processedLastMinute;

		private SecondsCountWindow _failedLastMinute;

		private SecondsCountWindow _retriedLastMinute;

		private SecondsCountWindow _waitTimeLastMinute;

		private SecondsCountWindow _processingTimeLastMinute;

		private CountWindow _processedLastHour;

		private CountWindow _failedLastHour;

		private CountWindow _retriedLastHour;

		private CountWindow _waitTimeLastHour;

		private CountWindow _processingTimeLastHour;

		private HoursCountWindow _processedLastDay;

		private HoursCountWindow _failedLastDay;

		private HoursCountWindow _retriedLastDay;

		private HoursCountWindow _waitTimeLastDay;

		private HoursCountWindow _processingTimeLastDay;

		private DateTime _counterStartTime;

		private int _numCompleted;

		private int _numFailed;

		private int _numRetried;

		private TimeSpan _waitTime;

		private TimeSpan _processingTime;

		public int ProcessedPerHour
		{
			get
			{
				TimeSpan timeSpan = DateTime.UtcNow - _counterStartTime;
				if (timeSpan.Hours > 0)
				{
					return ProcessedLastDay / Math.Min(timeSpan.Hours, 24);
				}
				return ProcessedLastDay;
			}
		}

		public int ProcessedLastMinute => _processedLastMinute.LastPeriodCount;

		public int FailedLastMinute => _failedLastMinute.LastPeriodCount;

		public int RetriedLastMinute => _retriedLastMinute.LastPeriodCount;

		public int WaitTimeLastMinute => _waitTimeLastMinute.LastPeriodCount;

		public int ProcessingTimeLastMinute => _processingTimeLastMinute.LastPeriodCount;

		public int ProcessedLastHour => _processedLastHour.LastPeriodCount;

		public int FailedLastHour => _failedLastHour.LastPeriodCount;

		public int RetriedLastHour => _retriedLastHour.LastPeriodCount;

		public int WaitTimeLastHour => _waitTimeLastHour.LastPeriodCount;

		public int ProcessingTimeLastHour => _processingTimeLastHour.LastPeriodCount;

		public int ProcessedLastDay => _processedLastDay.LastPeriodCount;

		public int FailedLastDay => _failedLastDay.LastPeriodCount;

		public int RetriedLastDay => _retriedLastDay.LastPeriodCount;

		public int WaitTimeLastDay => _waitTimeLastDay.LastPeriodCount;

		public int ProcessingTimeLastDay => _processingTimeLastDay.LastPeriodCount;

		public TimeSpan AverageWaitTimeLastMinute
		{
			get
			{
				if (ProcessedLastMinute > 0)
				{
					return new TimeSpan(0, 0, WaitTimeLastMinute / ProcessedLastMinute);
				}
				return new TimeSpan(0L);
			}
		}

		public TimeSpan AverageProcessingTimeLastMinute
		{
			get
			{
				if (ProcessedLastMinute > 0)
				{
					return new TimeSpan(0, 0, ProcessingTimeLastMinute / ProcessedLastMinute);
				}
				return new TimeSpan(0L);
			}
		}

		public TimeSpan AverageWaitTimeLastHour
		{
			get
			{
				if (ProcessedLastHour > 0)
				{
					return new TimeSpan(0, 0, WaitTimeLastHour / ProcessedLastHour);
				}
				return new TimeSpan(0L);
			}
		}

		public TimeSpan AverageProcessingTimeLastHour
		{
			get
			{
				if (ProcessedLastHour > 0)
				{
					return new TimeSpan(0, 0, ProcessingTimeLastHour / ProcessedLastHour);
				}
				return new TimeSpan(0L);
			}
		}

		public TimeSpan AverageWaitTimeLastDay
		{
			get
			{
				if (ProcessedLastDay > 0)
				{
					return new TimeSpan(0, 0, WaitTimeLastDay / ProcessedLastDay);
				}
				return new TimeSpan(0L);
			}
		}

		public TimeSpan AverageProcessingTimeLastDay
		{
			get
			{
				if (ProcessedLastDay > 0)
				{
					return new TimeSpan(0, 0, ProcessingTimeLastDay / ProcessedLastDay);
				}
				return new TimeSpan(0L);
			}
		}

		public int PercentFailedLastMinute
		{
			get
			{
				if (ProcessedLastMinute > 0)
				{
					return FailedLastMinute * 100 / ProcessedLastMinute;
				}
				return 0;
			}
		}

		public int PercentRetriedLastMinute
		{
			get
			{
				if (ProcessedLastMinute > 0)
				{
					return RetriedLastMinute * 100 / ProcessedLastMinute;
				}
				return 0;
			}
		}

		public int PercentFailedLastHour
		{
			get
			{
				if (ProcessedLastHour > 0)
				{
					return FailedLastHour * 100 / ProcessedLastHour;
				}
				return 0;
			}
		}

		public int PercentRetriedLastHour
		{
			get
			{
				if (ProcessedLastHour > 0)
				{
					return RetriedLastHour * 100 / ProcessedLastHour;
				}
				return 0;
			}
		}

		public int PercentFailedLastDay
		{
			get
			{
				if (ProcessedLastDay > 0)
				{
					return FailedLastDay * 100 / ProcessedLastDay;
				}
				return 0;
			}
		}

		public int PercentRetriedLastDay
		{
			get
			{
				if (ProcessedLastDay > 0)
				{
					return RetriedLastDay * 100 / ProcessedLastDay;
				}
				return 0;
			}
		}

		public int NumCompleted => _numCompleted;

		public int NumFailed => _numFailed;

		public int NumRetried => _numRetried;

		public TimeSpan WaitTime => _waitTime;

		public TimeSpan ProcessingTime => _processingTime;

		public JobStats()
		{
			_waitTime = new TimeSpan(0L);
			_processingTime = new TimeSpan(0L);
			_processedLastMinute = new SecondsCountWindow(60);
			_failedLastMinute = new SecondsCountWindow(60);
			_retriedLastMinute = new SecondsCountWindow(60);
			_waitTimeLastMinute = new SecondsCountWindow(60);
			_processingTimeLastMinute = new SecondsCountWindow(60);
			_processedLastHour = new CountWindow(60);
			_failedLastHour = new CountWindow(60);
			_retriedLastHour = new CountWindow(60);
			_waitTimeLastHour = new CountWindow(60);
			_processingTimeLastHour = new CountWindow(60);
			_processedLastDay = new HoursCountWindow(24);
			_failedLastDay = new HoursCountWindow(24);
			_retriedLastDay = new HoursCountWindow(24);
			_waitTimeLastDay = new HoursCountWindow(24);
			_processingTimeLastDay = new HoursCountWindow(24);
			_counterStartTime = DateTime.UtcNow;
		}

		public void Update(bool failed, bool retried, TimeSpan waitTime, TimeSpan processingTime)
		{
			_numCompleted++;
			if (failed)
			{
				_numFailed++;
			}
			if (retried)
			{
				_numRetried++;
			}
			_waitTime += waitTime;
			_processingTime += processingTime;
			_processedLastMinute.Update(1);
			_failedLastMinute.Update(failed ? 1 : 0);
			_retriedLastMinute.Update(retried ? 1 : 0);
			_waitTimeLastMinute.Update(waitTime.Seconds);
			_processingTimeLastMinute.Update(processingTime.Seconds);
			_processedLastHour.Update(1);
			_failedLastHour.Update(failed ? 1 : 0);
			_retriedLastHour.Update(retried ? 1 : 0);
			_waitTimeLastHour.Update(waitTime.Seconds);
			_processingTimeLastHour.Update(processingTime.Seconds);
			_processedLastDay.Update(1);
			_failedLastDay.Update(failed ? 1 : 0);
			_retriedLastDay.Update(retried ? 1 : 0);
			_waitTimeLastDay.Update(waitTime.Seconds);
			_processingTimeLastDay.Update(processingTime.Seconds);
		}
	}

	private string _queueInstanceString;

	private QueueConstants.QueueMsgType[] _perfMonMsgTypes;

	private Dictionary<QueueConstants.QueueMsgType, JobStats> _monitoredJobTable;

	private QueueDepthCounter _queueDepthCounter;

	private SqlCallCounter _sqlCallCounter;

	private PerfMonCounters _counters;

	private int _activeThreadsCount;

	private bool _disposed;

	private string _disposedMessage;

	public bool Enabled { get; set; }

	private int ActiveThreadsCount => _activeThreadsCount;

	public QueuePerfMon(string queueInstanceString, QueueConstants.QueueMsgType[] perfMonMsgTypes)
	{
		_queueInstanceString = queueInstanceString;
		_queueDepthCounter = new QueueDepthCounter();
		_sqlCallCounter = new SqlCallCounter();
		_monitoredJobTable = new Dictionary<QueueConstants.QueueMsgType, JobStats>();
		_perfMonMsgTypes = perfMonMsgTypes;
		if (_perfMonMsgTypes == null)
		{
			QueueConstants.QueueMsgType[] perfMonMsgTypes2 = new QueueConstants.QueueMsgType[1];
			_perfMonMsgTypes = perfMonMsgTypes2;
		}
		QueueConstants.QueueMsgType[] perfMonMsgTypes3 = _perfMonMsgTypes;
		foreach (QueueConstants.QueueMsgType key in perfMonMsgTypes3)
		{
			_monitoredJobTable.Add(key, new JobStats());
		}
		_counters = new PerfMonCounters();
	}

	public void InitCounters()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "QueuePerfMon", _disposedMessage);
		_counters.Add("MspsqsQueueGeneral_Obj", POID.MspsqsQueueGeneral_Obj, _queueInstanceString);
		QueueConstants.QueueMsgType[] perfMonMsgTypes = _perfMonMsgTypes;
		foreach (QueueConstants.QueueMsgType queueMsgType in perfMonMsgTypes)
		{
			string name = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
			{
				_queueInstanceString,
				(queueMsgType == QueueConstants.QueueMsgType.Unknown) ? "AllJobs" : queueMsgType.ToString()
			});
			_counters.Add(queueMsgType.ToString(), POID.MspsqsJobsInstance_Obj, name);
		}
	}

	public void CloseCounters()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "QueuePerfMon");
		_counters.RemoveAll();
	}

	public void UpdateCounters()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "QueuePerfMon");
		if (Enabled)
		{
			_counters.Update("MspsqsQueueGeneral_Obj", PCID.MspsqsCurrentQueueDepth_Count, _queueDepthCounter.QueueDepthCount);
			_counters.Update("MspsqsQueueGeneral_Obj", PCID.MspsqsAverageQueueDepth_Count, _queueDepthCounter.AverageQueueDepthLastDay);
			_counters.Update("MspsqsQueueGeneral_Obj", PCID.MspsqsActiveThread_Count, ActiveThreadsCount);
			_counters.Update("MspsqsQueueGeneral_Obj", PCID.MspsqsNewJobsLastHour_Count, _queueDepthCounter.JobsLastMinute);
			_counters.Update("MspsqsQueueGeneral_Obj", PCID.MspsqsSqlCallsPerHour, _sqlCallCounter.SqlCallsPerHour);
			_counters.Update("MspsqsQueueGeneral_Obj", PCID.MspsqsPercentSqlRetries, _sqlCallCounter.PercentSqlRetriesLastDay);
			_counters.Update("MspsqsQueueGeneral_Obj", PCID.MspsqsSqlCallsLastHour, _sqlCallCounter.SqlCallsLastMinute);
			_counters.Update("MspsqsQueueGeneral_Obj", PCID.MspsqsSqlRetriesLastHour, _sqlCallCounter.SqlRetriesLastMinute);
			_counters.Update("MspsqsQueueGeneral_Obj", PCID.MspsqsSqlPercentRetriesLastHour, _sqlCallCounter.PercentSqlRetriesLastHour);
			QueueConstants.QueueMsgType[] perfMonMsgTypes = _perfMonMsgTypes;
			foreach (QueueConstants.QueueMsgType queueMsgType in perfMonMsgTypes)
			{
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsJobsProcessedPerHour_Count, _monitoredJobTable[queueMsgType].ProcessedPerHour);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsJobsProcessedLastHour_Count, _monitoredJobTable[queueMsgType].ProcessedLastMinute);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsJobsFailedLastHour_Count, _monitoredJobTable[queueMsgType].FailedLastMinute);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsJobsRetriedLastHour_Count, _monitoredJobTable[queueMsgType].RetriedLastMinute);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsPercentJobsFailed, _monitoredJobTable[queueMsgType].PercentFailedLastDay);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsPercentJobsRetried, _monitoredJobTable[queueMsgType].PercentRetriedLastDay);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsPercentJobsFailedLastHour, _monitoredJobTable[queueMsgType].PercentFailedLastHour);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsPercentJobsRetriedLastHour, _monitoredJobTable[queueMsgType].PercentRetriedLastHour);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsAverageWaitTime, _monitoredJobTable[queueMsgType].AverageWaitTimeLastDay.Seconds);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsAverageWaitTimeLastHour, _monitoredJobTable[queueMsgType].AverageWaitTimeLastMinute.Seconds);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsAverageProcessingTime, _monitoredJobTable[queueMsgType].AverageProcessingTimeLastDay.Seconds);
				_counters.Update(queueMsgType.ToString(), PCID.MspsqsAverageProcessingTimeLastHour, _monitoredJobTable[queueMsgType].AverageProcessingTimeLastMinute.Seconds);
			}
		}
	}

	public void QueueDepth(int depth, int newJobs)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "QueuePerfMon");
		if (Enabled)
		{
			_queueDepthCounter.Update(depth, newJobs);
		}
	}

	public void ActiveThreads(int activeThreads)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "QueuePerfMon", _disposedMessage);
		if (Enabled)
		{
			_activeThreadsCount = activeThreads;
		}
	}

	public void JobComplete(QueueConstants.QueueMsgType msgType, QueueConstants.JobState jobState, bool jobWasRetried, TimeSpan waitTime, TimeSpan processTime)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
		if (Enabled)
		{
			UpdateTable(QueueConstants.QueueMsgType.Unknown, jobState, jobWasRetried, waitTime, processTime);
			if (_monitoredJobTable.ContainsKey(msgType))
			{
				UpdateTable(msgType, jobState, jobWasRetried, waitTime, processTime);
			}
		}
	}

	private void UpdateTable(QueueConstants.QueueMsgType msgType, QueueConstants.JobState jobState, bool jobWasRetried, TimeSpan waitTime, TimeSpan processTime)
	{
		_monitoredJobTable[msgType].Update(jobState == QueueConstants.JobState.Failed || jobState == QueueConstants.JobState.FailedNotBlocking, jobWasRetried, waitTime, processTime);
	}

	public void QueueSqlCall()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "QueuePerfMon");
		if (Enabled)
		{
			_sqlCallCounter.SqlCall();
		}
	}

	public void QueueSqlRetry()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "QueuePerfMon");
		if (Enabled)
		{
			_sqlCallCounter.SqlRetry();
		}
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing)
			{
				CloseCounters();
			}
			_disposed = true;
			_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
			{
				new StackTrace(),
				Thread.CurrentThread.ManagedThreadId
			});
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
