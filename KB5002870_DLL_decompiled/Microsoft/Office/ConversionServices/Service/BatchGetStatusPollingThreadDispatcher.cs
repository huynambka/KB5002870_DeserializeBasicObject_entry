using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Word.Server;

namespace Microsoft.Office.ConversionServices.Service;

internal class BatchGetStatusPollingThreadDispatcher
{
	private static Dictionary<Uri, BatchGetStatusPollingThread> m_batchGetStatusPollingThreads = new Dictionary<Uri, BatchGetStatusPollingThread>();

	private static ReaderWriterLockSlim m_dispatcherLock = new ReaderWriterLockSlim();

	internal static Result? GetStatusFromMyPollingThread(Uri endpointAddress, ConversionServiceApplicationProxy serviceAppProxy, Ucid ucid)
	{
		byte[] outputStreamInBytes;
		return GetStatusFromMyPollingThread(endpointAddress, serviceAppProxy, ucid, out outputStreamInBytes);
	}

	internal static Result? GetStatusFromMyPollingThread(Uri endpointAddress, ConversionServiceApplicationProxy serviceAppProxy, Ucid ucid, out byte[] outputStreamInBytes)
	{
		m_dispatcherLock.EnterWriteLock();
		BatchGetStatusPollingThread batchGetStatusPollingThread4;
		try
		{
			if (!m_batchGetStatusPollingThreads.ContainsKey(endpointAddress))
			{
				Log.TraceTag(81921u, Log.Category.ObjectModel, Log.Level.Info, "{0}: Create a new polling thread for batch get status", ucid);
				BatchGetStatusPollingThread batchGetStatusPollingThread = new BatchGetStatusPollingThread(serviceAppProxy, endpointAddress);
				m_batchGetStatusPollingThreads[endpointAddress] = batchGetStatusPollingThread;
				batchGetStatusPollingThread.AddJob(ucid);
				batchGetStatusPollingThread.Start();
			}
			else
			{
				Log.TraceTag(81922u, Log.Category.ObjectModel, Log.Level.Info, "{0}: Try to reuse the existing polling thread", ucid);
				BatchGetStatusPollingThread batchGetStatusPollingThread2 = m_batchGetStatusPollingThreads[endpointAddress];
				batchGetStatusPollingThread2.pollingThreadLock.EnterWriteLock();
				try
				{
					if (batchGetStatusPollingThread2.AbortThread)
					{
						Log.TraceTag(81923u, Log.Category.ObjectModel, Log.Level.Info, "{0}: The existing polling thread has been aborted. Create a new one.", ucid);
						BatchGetStatusPollingThread batchGetStatusPollingThread3 = new BatchGetStatusPollingThread(serviceAppProxy, endpointAddress);
						m_batchGetStatusPollingThreads[endpointAddress] = batchGetStatusPollingThread3;
						batchGetStatusPollingThread3.AddJob(ucid);
						batchGetStatusPollingThread3.Start();
					}
					else
					{
						Log.TraceTag(81924u, Log.Category.ObjectModel, Log.Level.Info, "{0}: Reuse the existing polling thread", ucid);
						batchGetStatusPollingThread2.AddJob(ucid);
					}
				}
				finally
				{
					batchGetStatusPollingThread2.pollingThreadLock.ExitWriteLock();
				}
			}
			batchGetStatusPollingThread4 = m_batchGetStatusPollingThreads[endpointAddress];
		}
		finally
		{
			m_dispatcherLock.ExitWriteLock();
		}
		return batchGetStatusPollingThread4.GetStatus(ucid, out outputStreamInBytes);
	}
}
