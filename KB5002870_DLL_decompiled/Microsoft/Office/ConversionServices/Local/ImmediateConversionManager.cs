using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Word.Server;

namespace Microsoft.Office.ConversionServices.Local;

internal class ImmediateConversionManager : IFormattable
{
	private ReaderWriterLockSlim conversionStateLock;

	private Dictionary<Ucid, ImmediateConversionState> m_conversionStates;

	private LocalController m_localController;

	private DateTime? m_lastDeadJobRemoveTime;

	private Guid m_id;

	internal ImmediateConversionManager(LocalController localController)
	{
		m_conversionStates = new Dictionary<Ucid, ImmediateConversionState>();
		conversionStateLock = new ReaderWriterLockSlim();
		m_localController = localController;
		m_lastDeadJobRemoveTime = null;
		m_id = Guid.NewGuid();
	}

	internal bool ContainsUcid(Ucid ucid)
	{
		conversionStateLock.EnterWriteLock();
		try
		{
			return m_conversionStates.ContainsKey(ucid);
		}
		finally
		{
			conversionStateLock.ExitWriteLock();
		}
	}

	internal void RemoveDeadJobs()
	{
		if (!m_lastDeadJobRemoveTime.HasValue)
		{
			m_lastDeadJobRemoveTime = DateTime.Now;
		}
		else
		{
			if (!(m_lastDeadJobRemoveTime + Constants.ImmediateConversionManagerDeadJobsRemoveInterval < DateTime.Now))
			{
				return;
			}
			HashSet<Ucid> hashSet = new HashSet<Ucid>();
			conversionStateLock.EnterWriteLock();
			try
			{
				foreach (Ucid key in m_conversionStates.Keys)
				{
					ImmediateConversionState immediateConversionState = m_conversionStates[key];
					if (immediateConversionState.IsStream && !immediateConversionState.StreamSubmitComplete && immediateConversionState.LastPieceSubmitTime < DateTime.Now - Constants.ImmediateConversionManagerDeadJobsRemoveInterval)
					{
						hashSet.Add(key);
						m_localController.DecrementCurrentSyncConversionRequests();
					}
					else if (immediateConversionState.FinishTime.HasValue && immediateConversionState.FinishTime < DateTime.Now - Constants.ImmediateConversionManagerDeadJobsRemoveInterval)
					{
						hashSet.Add(key);
					}
				}
				foreach (Ucid item in hashSet)
				{
					ImmediateConversionState immediateConversionState2 = m_conversionStates[item];
					if (immediateConversionState2.IsStream && immediateConversionState2.Item != null)
					{
						m_localController.CleanupRequestTempDirectory(immediateConversionState2.Item, noLogging: true);
					}
					m_conversionStates.Remove(item);
				}
			}
			finally
			{
				conversionStateLock.ExitWriteLock();
			}
			m_lastDeadJobRemoveTime = DateTime.Now;
		}
	}

	internal void Register(bool isStream, LocalConversionItem convertRequest, Guid? partitionId)
	{
		conversionStateLock.EnterWriteLock();
		try
		{
			if (!m_conversionStates.ContainsKey(convertRequest.Ucid))
			{
				ImmediateConversionState value = new ImmediateConversionState(isStream, convertRequest, partitionId);
				m_conversionStates[convertRequest.Ucid] = value;
			}
			else
			{
				ImmediateConversionState value = m_conversionStates[convertRequest.Ucid];
				value.Item = convertRequest;
				value.PartitionId = partitionId;
			}
		}
		finally
		{
			conversionStateLock.ExitWriteLock();
		}
	}

	internal void RemoveFinished(Ucid ucid)
	{
		conversionStateLock.EnterWriteLock();
		try
		{
			m_conversionStates.Remove(ucid);
		}
		finally
		{
			conversionStateLock.ExitWriteLock();
		}
	}

	internal void MarkJobFinished(Ucid ucid, DateTime finishTime, Result? resultCode)
	{
		conversionStateLock.EnterWriteLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				ImmediateConversionState immediateConversionState = m_conversionStates[ucid];
				immediateConversionState.JobFinished = true;
				immediateConversionState.FinishTime = finishTime;
				immediateConversionState.ErrorCode = resultCode;
			}
		}
		finally
		{
			conversionStateLock.ExitWriteLock();
		}
	}

	internal ImmediateConversionState GetImmediateConversionState(Ucid ucid)
	{
		conversionStateLock.EnterReadLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				return m_conversionStates[ucid];
			}
			return null;
		}
		finally
		{
			conversionStateLock.ExitReadLock();
		}
	}

	internal void SetWaitHandle(Ucid ucid)
	{
		conversionStateLock.EnterWriteLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				ImmediateConversionState immediateConversionState = m_conversionStates[ucid];
				immediateConversionState.FinishedWorkersEvent.Set();
			}
		}
		finally
		{
			conversionStateLock.ExitWriteLock();
		}
	}

	internal ManualResetEvent GetWaitHandle(Ucid ucid)
	{
		conversionStateLock.EnterReadLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				ImmediateConversionState immediateConversionState = m_conversionStates[ucid];
				return immediateConversionState.FinishedWorkersEvent;
			}
			return null;
		}
		finally
		{
			conversionStateLock.ExitReadLock();
		}
	}

	internal WaitHandle[] BatchGetWaitHandles(Ucid[] ucids)
	{
		WaitHandle[] array = new WaitHandle[ucids.Length];
		conversionStateLock.EnterReadLock();
		try
		{
			for (int i = 0; i < ucids.Length; i++)
			{
				if (m_conversionStates.ContainsKey(ucids[i]))
				{
					ImmediateConversionState immediateConversionState = m_conversionStates[ucids[i]];
					array[i] = immediateConversionState.FinishedWorkersEvent;
					continue;
				}
				Exception ex = new Exception();
				Log.SendExceptionTag(81936u, Log.Category.SyncJob, ex, "{0:T}: We are trying to get wait handle for a ucid no existing on this server {1}", this, ucids[i]);
				throw ex;
			}
			return array;
		}
		finally
		{
			conversionStateLock.ExitReadLock();
		}
	}

	internal int?[] BatchGetStatus(Ucid[] ucids, out byte[][] outputStreamsInBytes)
	{
		int?[] array = new int?[ucids.Length];
		outputStreamsInBytes = new byte[ucids.Length][];
		conversionStateLock.EnterWriteLock();
		int num = 1677721;
		try
		{
			for (int i = 0; i < ucids.Length; i++)
			{
				if (m_conversionStates.ContainsKey(ucids[i]))
				{
					ImmediateConversionState immediateConversionState = m_conversionStates[ucids[i]];
					if (!immediateConversionState.ErrorCode.HasValue)
					{
						array[i] = null;
						if (immediateConversionState.IsStream)
						{
							string outputTempFile = immediateConversionState.Item.OutputTempFile;
							byte[] array2 = StreamUtil.LoadFileIntoBytes(outputTempFile, num);
							if (array2 != null)
							{
								outputStreamsInBytes[i] = array2;
								num -= array2.Length;
								m_localController.CleanupRequestTempDirectory(immediateConversionState.Item, noLogging: true);
								m_conversionStates.Remove(ucids[i]);
								Log.TraceTag(131204u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: BatchGetStatus: Stream temp file cleaned up: {1}", this, ucids[i]);
							}
							else
							{
								outputStreamsInBytes[i] = null;
							}
						}
						else
						{
							m_conversionStates.Remove(ucids[i]);
						}
						Log.TraceTag(131205u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: BatchGetStatus: job succeeded: {1}; Records are cleaned up", this, ucids[i]);
						continue;
					}
					ref int? reference = ref array[i];
					reference = (int)immediateConversionState.ErrorCode.Value;
					outputStreamsInBytes[i] = null;
					int? num2 = array[i];
					if (num2.GetValueOrDefault() != 0 || !num2.HasValue)
					{
						if (immediateConversionState.IsStream)
						{
							m_localController.CleanupRequestTempDirectory(immediateConversionState.Item, noLogging: true);
							Log.TraceTag(131206u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: BatchGetStatus: Stream temp file cleaned up: {1}", this, ucids[i]);
						}
						m_conversionStates.Remove(ucids[i]);
						Log.TraceTag(131207u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: BatchGetStatus: job failed: {1}; Records are cleaned up", this, ucids[i]);
					}
					else
					{
						Log.TraceTag(583058u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: BatchGetStatus: job in progress: {1};", this, ucids[i]);
					}
					continue;
				}
				Exception ex = new Exception();
				Log.SendExceptionTag(131208u, Log.Category.SyncJob, ex, "{0:T}: BatchGetStatus: We are trying to get status for a ucid no existing on this server: {1}", this, ucids[i]);
				throw ex;
			}
			return array;
		}
		finally
		{
			conversionStateLock.ExitWriteLock();
		}
	}

	internal void AppendInputStreamBytes(Ucid ucid, byte[] inputStreamBytes, bool isLastPiece)
	{
		conversionStateLock.EnterWriteLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				ImmediateConversionState immediateConversionState = m_conversionStates[ucid];
				int num = immediateConversionState.InputStreamBytes.Length;
				byte[] array = new byte[num + inputStreamBytes.Length];
				Array.Copy(immediateConversionState.InputStreamBytes, 0, array, 0, num);
				Array.Copy(inputStreamBytes, 0, array, num, inputStreamBytes.Length);
				immediateConversionState.InputStreamBytes = array;
				immediateConversionState.StreamSubmitComplete = isLastPiece;
				immediateConversionState.LastPieceSubmitTime = DateTime.Now;
			}
			else
			{
				ImmediateConversionState immediateConversionState = new ImmediateConversionState(isStream: true, null, null, isLastPiece);
				immediateConversionState.InputStreamBytes = inputStreamBytes;
				m_conversionStates[ucid] = immediateConversionState;
			}
		}
		finally
		{
			conversionStateLock.ExitWriteLock();
		}
	}

	internal byte[] GetInputStreamBytesForUcid(Ucid ucid)
	{
		conversionStateLock.EnterReadLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				ImmediateConversionState immediateConversionState = m_conversionStates[ucid];
				return immediateConversionState.InputStreamBytes;
			}
			return null;
		}
		finally
		{
			conversionStateLock.ExitReadLock();
		}
	}

	internal byte[] GetOutputStreamBytesForUcid(Ucid ucid, int startIndex, int lengthToRead)
	{
		conversionStateLock.EnterReadLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				ImmediateConversionState immediateConversionState = m_conversionStates[ucid];
				immediateConversionState.OutputStreamBytes = StreamUtil.LoadFilePieceIntoBytes(immediateConversionState.Item.OutputTempFile, null, startIndex, lengthToRead);
				return immediateConversionState.OutputStreamBytes;
			}
			return null;
		}
		finally
		{
			conversionStateLock.ExitReadLock();
		}
	}

	internal long? GetOutputStreamSizeForUcid(Ucid ucid)
	{
		conversionStateLock.EnterReadLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				ImmediateConversionState immediateConversionState = m_conversionStates[ucid];
				FileInfo fileInfo = new FileInfo(immediateConversionState.Item.OutputTempFile);
				return fileInfo.Length;
			}
			return null;
		}
		finally
		{
			conversionStateLock.ExitReadLock();
		}
	}

	internal void StoreOutputStreamBytes(Ucid ucid, byte[] outputStreamBytes)
	{
		conversionStateLock.EnterWriteLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				ImmediateConversionState immediateConversionState = m_conversionStates[ucid];
				immediateConversionState.OutputStreamBytes = outputStreamBytes;
				return;
			}
			Exception ex = new Exception();
			Log.SendExceptionTag(104419u, Log.Category.SyncJob, ex, "{0:T}: We are trying to store output stream bytes status for a ucid no existing on this server: {1}", this, ucid);
			throw ex;
		}
		finally
		{
			conversionStateLock.ExitWriteLock();
		}
	}

	internal void CleanupRequestTempDirectoryAndRecord(Ucid ucid)
	{
		conversionStateLock.EnterReadLock();
		try
		{
			if (m_conversionStates.ContainsKey(ucid))
			{
				ImmediateConversionState immediateConversionState = m_conversionStates[ucid];
				if (immediateConversionState.IsStream)
				{
					m_localController.CleanupRequestTempDirectory(immediateConversionState.Item, noLogging: true);
				}
				m_conversionStates.Remove(ucid);
			}
		}
		finally
		{
			conversionStateLock.ExitReadLock();
		}
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		if (string.Equals(format, "T", StringComparison.Ordinal))
		{
			return string.Concat("Immediate Conversion Manager", " '", m_id, "'");
		}
		return this.ToFixedTraceString(format, "Immediate Conversion Manager", formatProvider);
	}
}
