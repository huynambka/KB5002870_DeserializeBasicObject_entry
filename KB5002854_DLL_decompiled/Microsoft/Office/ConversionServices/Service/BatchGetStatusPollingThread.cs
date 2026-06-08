using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.ConversionServices.Service.Messages;
using Microsoft.Office.Word.Server;

namespace Microsoft.Office.ConversionServices.Service;

internal class BatchGetStatusPollingThread : IFormattable
{
	private ReaderWriterLockSlim m_syncJobsLock;

	private ConversionServiceApplicationProxy m_serviceAppProxy;

	private Dictionary<Ucid, SyncJobStatus> m_syncJobs;

	private bool m_abortThread;

	private Uri m_endpointAddress;

	private Guid m_id;

	internal ReaderWriterLockSlim pollingThreadLock => m_syncJobsLock;

	internal bool AbortThread
	{
		get
		{
			return m_abortThread;
		}
		set
		{
			m_abortThread = value;
		}
	}

	internal bool GetAbortThreadWithLock
	{
		get
		{
			m_syncJobsLock.EnterReadLock();
			try
			{
				return m_abortThread;
			}
			finally
			{
				m_syncJobsLock.ExitReadLock();
			}
		}
	}

	internal BatchGetStatusPollingThread(ConversionServiceApplicationProxy serviceAppProxy, Uri endpointAddress)
	{
		m_serviceAppProxy = serviceAppProxy;
		m_syncJobs = new Dictionary<Ucid, SyncJobStatus>();
		m_syncJobsLock = new ReaderWriterLockSlim();
		m_abortThread = false;
		m_endpointAddress = endpointAddress;
		m_id = Guid.NewGuid();
	}

	internal void Start()
	{
		Log.TraceTag(81925u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: polling thread starts", this);
		Thread thread = new Thread(Run);
		thread.Start();
		while (!thread.IsAlive)
		{
		}
	}

	internal void Run()
	{
		while (!GetAbortThreadWithLock)
		{
			Log.TraceTag(81926u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: Enter while loop of the Run method in BatchGetStatusPollingThread", this);
			HashSet<WaitHandle> hashSet = new HashSet<WaitHandle>();
			m_syncJobsLock.EnterWriteLock();
			try
			{
				if (m_syncJobs.Count > 0)
				{
					BatchGetSyncJobStatusResponse batchGetSyncJobStatusResponse = m_serviceAppProxy.BatchGetSyncJobStatus(m_syncJobs.Keys, m_endpointAddress);
					Ucid[] array = Helper.UcidsFromJobIds(batchGetSyncJobStatusResponse.JobIds);
					int?[] errorCodes = batchGetSyncJobStatusResponse.ErrorCodes;
					byte[][] outputStreamsInBytes = batchGetSyncJobStatusResponse.OutputStreamsInBytes;
					if (array.Length != errorCodes.Length)
					{
						Exception ex = new Exception();
						Log.SendExceptionTag(81927u, Log.Category.SyncJob, ex, "length of Ucids and errorCodes don't match in batchGetStatusResponse");
						throw ex;
					}
					for (int i = 0; i < array.Length; i++)
					{
						if (!errorCodes[i].HasValue)
						{
							Log.TraceTag(81928u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: error code is null: success {1}", this, array[i]);
							SyncJobStatus syncJobStatus = m_syncJobs[array[i]];
							syncJobStatus.ErrorCode = null;
							syncJobStatus.OutputStreamInBytes = outputStreamsInBytes[i];
							syncJobStatus.FinishedEvent.Set();
							hashSet.Add(syncJobStatus.PollingThreadWaitHandle);
							continue;
						}
						int? num = errorCodes[i];
						if (num.GetValueOrDefault() == 0 && num.HasValue)
						{
							Log.TraceTag(81929u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: error code is Result.NotFailed: in progress. Do nothing here. Will check back later {1}", this, array[i]);
							continue;
						}
						Log.TraceTag(81930u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}:  Other kinds of error code: finished with some kind of failure {1}", this, array[i]);
						SyncJobStatus syncJobStatus2 = m_syncJobs[array[i]];
						syncJobStatus2.ErrorCode = (Result)errorCodes[i].Value;
						syncJobStatus2.OutputStreamInBytes = null;
						syncJobStatus2.FinishedEvent.Set();
						hashSet.Add(syncJobStatus2.PollingThreadWaitHandle);
					}
				}
				else
				{
					m_abortThread = true;
				}
			}
			finally
			{
				m_syncJobsLock.ExitWriteLock();
			}
			if (hashSet.Count <= 0)
			{
				continue;
			}
			WaitHandle[] array2 = new WaitHandle[hashSet.Count];
			int num2 = 0;
			foreach (WaitHandle item in hashSet)
			{
				array2[num2] = item;
				num2++;
			}
			WaitHandle.WaitAll(array2);
		}
	}

	internal void AddJob(Ucid ucid)
	{
		SyncJobStatus value = new SyncJobStatus();
		m_syncJobs[ucid] = value;
	}

	internal Result? GetStatus(Ucid ucid, out byte[] outputStreamInBytes)
	{
		Log.TraceTag(104414u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Query status of job: {1}", this, ucid);
		outputStreamInBytes = null;
		m_syncJobsLock.EnterReadLock();
		SyncJobStatus syncJobStatus;
		try
		{
			syncJobStatus = m_syncJobs[ucid];
		}
		finally
		{
			m_syncJobsLock.ExitReadLock();
		}
		Log.TraceTag(81932u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: Wait on the polling thread to query and change status of this job {1}", this, ucid);
		bool flag = syncJobStatus.FinishedEvent.WaitOne(Constants.ImmediateJobGetStatusTimeOut);
		m_syncJobsLock.EnterWriteLock();
		try
		{
			if (!flag)
			{
				Log.TraceTag(81933u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: Waiting for too long that we no longer cares about the status of this job {1}", this, ucid);
				m_syncJobs.Remove(ucid);
				syncJobStatus.PollingThreadWaitHandle.Set();
				return Result.ItemExceededMaxConversionTime;
			}
			Result? errorCode = m_syncJobs[ucid].ErrorCode;
			m_syncJobs.Remove(ucid);
			syncJobStatus.PollingThreadWaitHandle.Set();
			if (!errorCode.HasValue)
			{
				Log.TraceTag(104415u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: Job succeessful {1}", this, ucid);
				outputStreamInBytes = syncJobStatus.OutputStreamInBytes;
			}
			else
			{
				Log.TraceTag(81935u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: Job failed {1}", this, ucid);
			}
			return errorCode;
		}
		finally
		{
			m_syncJobsLock.ExitWriteLock();
		}
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		if (string.Equals(format, "T", StringComparison.Ordinal))
		{
			return string.Concat("Batch Get Status Polling Thread", " '", m_id, "'");
		}
		return this.ToFixedTraceString(format, "Batch Get Status Polling Thread", formatProvider);
	}
}
