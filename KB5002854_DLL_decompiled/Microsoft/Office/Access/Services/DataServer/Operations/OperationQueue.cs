using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal class OperationQueue
{
	internal delegate void OperateOnOperationSiteHandler(OperationSite site);

	internal class QueueOperationAsyncArgs : AsyncArgsWithCallback<QueueOperationAsyncArgs>
	{
		private OperationSite m_site;

		internal OperationSite OperationSite
		{
			get
			{
				return m_site;
			}
			set
			{
				m_site = value;
			}
		}

		internal QueueOperationAsyncArgs()
		{
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}

	private const int OperationQueueLimit = 50;

	private List<OperationSite> m_pendingOperationList = new List<OperationSite>();

	private LockInfo m_lockInfo = new LockInfo();

	private LinkedList<OperationSite> m_currentlyRunningOperationSites = new LinkedList<OperationSite>();

	private SessionId m_sessionId;

	private TimeStamp m_operationCountThreasholdDetectionTime;

	private TimeStamp OperationCountThresholdDetectionTime
	{
		get
		{
			return m_operationCountThreasholdDetectionTime;
		}
		set
		{
			m_operationCountThreasholdDetectionTime = value;
		}
	}

	internal OperationQueue()
	{
	}

	internal void SetSessionId(SessionId sessionId)
	{
		m_sessionId = sessionId;
	}

	internal void OperateOnCurrentlyRunningSites(OperateOnOperationSiteHandler handler)
	{
		using (new ExcelServerLock(m_lockInfo))
		{
			foreach (OperationSite currentlyRunningOperationSite in m_currentlyRunningOperationSites)
			{
				handler(currentlyRunningOperationSite);
			}
		}
	}

	internal void OperateOnAllSites(OperateOnOperationSiteHandler handler)
	{
		using (new ExcelServerLock(m_lockInfo))
		{
			foreach (OperationSite currentlyRunningOperationSite in m_currentlyRunningOperationSites)
			{
				handler(currentlyRunningOperationSite);
			}
			foreach (OperationSite pendingOperation in m_pendingOperationList)
			{
				handler(pendingOperation);
			}
		}
	}

	internal void Dump()
	{
		if (m_sessionId == null)
		{
			return;
		}
		using (new ExcelServerLock(m_lockInfo))
		{
			if (m_pendingOperationList.Count == 0)
			{
				ULS.SendTraceTag(79243u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "---- No pending operations on session {0}.", m_sessionId);
				return;
			}
			ULS.SendTraceTag(79244u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "-------------- Begin List - Pending operations on session {0} ----------------", m_sessionId);
			foreach (OperationSite pendingOperation in m_pendingOperationList)
			{
				ULS.SendTraceTag(79245u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Operation '{0}' was queued on {1}", pendingOperation, pendingOperation.CreationTime);
			}
			ULS.SendTraceTag(79246u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "-------------- End List - Pending operations on session {0} ----------------", m_sessionId);
		}
	}

	internal void LogAllOperations()
	{
		ULS.SendTraceTag(4587530u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "OperationQueue.LogAllOperations: Listing operations currently in the queue...");
		OperateOnAllSites(delegate(OperationSite site)
		{
			try
			{
				if (!(site.Operation is UserOperation userOperation))
				{
					ULS.SendTraceTag(4587531u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "OperationQueue.LogAllOperations: Non-user operation: {0}", site.Operation.GetType().Name);
				}
				else
				{
					string text = "[none]";
					string text2 = "[none]";
					string text3 = "[none]";
					try
					{
						if (userOperation.Request != null)
						{
							text = "Running operations";
							text2 = userOperation.ExcelServiceBase.Request.StartTime.ToString();
						}
						else
						{
							text = "Pending operations";
						}
						text3 = userOperation.ExcelServiceBase.RequestCorrelationId.ToString();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(4587532u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "OperationQueue.LogAllOperations: Exception while listing a user operation. {{{0}}}", ex);
					}
					ULS.SendTraceTag(4587533u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "OperationQueue.LogAllOperations: Operation Queue: {0}, Web-Method: {1}, Started at: {2}, Correlation ID: {3}", text, userOperation.ExcelServiceBase.WebMethodType, text2, text3);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4587534u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "OperationQueue.LogAllOperations: Exception while listing an unspecified operation. {{{0}}}", ex2);
			}
		});
		ULS.SendTraceTag(4587535u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "OperationQueue.LogAllOperations: Done listing all operations.");
	}

	internal void QueueOperationAsync(AsyncHandler<QueueOperationAsyncArgs> callback, object userState, Operation operation, QueueOperationFlags flags)
	{
		QueueOperationAsync(callback, userState, new Operation[1] { operation }, flags, 0);
	}

	internal void QueueOperationAsync(AsyncHandler<QueueOperationAsyncArgs> callback, object userState, Operation operation, QueueOperationFlags flags, int departureTimeout)
	{
		QueueOperationAsync(callback, userState, new Operation[1] { operation }, flags, departureTimeout);
	}

	internal void QueueOperationAsync(AsyncHandler<QueueOperationAsyncArgs> callback, object userState, Operation[] operations, QueueOperationFlags flags)
	{
		QueueOperationAsync(callback, userState, operations, flags, 0);
	}

	internal void QueueOperationAsync(AsyncHandler<QueueOperationAsyncArgs> callback, object userState, Operation[] operations, QueueOperationFlags flags, int departureTimeout)
	{
		if ((flags & QueueOperationFlags.ForceAsync) == 0 && operations.Length > 1)
		{
			ULS.SendTraceTag(79248u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "OperationQueue.QueueOperationAsync: When queueing more than one operation, you must specify the async flag.");
			throw new InvalidOperationException();
		}
		bool flag = (flags & QueueOperationFlags.ForceAsync) == QueueOperationFlags.ForceAsync;
		bool autoDispose = (flags & QueueOperationFlags.AutoDispose) == QueueOperationFlags.AutoDispose;
		OperationSite[] array = new OperationSite[operations.Length];
		QueueOperationAsyncArgs[] array2 = new QueueOperationAsyncArgs[operations.Length];
		for (int i = 0; i < operations.Length; i++)
		{
			array[i] = new OperationSite(operations[i], autoDispose, departureTimeout);
			array2[i] = new QueueOperationAsyncArgs();
			array2[i].SetCallback(callback);
			array2[i].UserState = userState;
			array[i].QueueOperationAsyncArgs = array2[i];
			array2[i].OperationSite = array[i];
		}
		bool flag2 = flag;
		List<OperationSite> list = null;
		bool flag3 = false;
		try
		{
			using (new ExcelServerLock(m_lockInfo))
			{
				for (int j = 0; j < operations.Length; j++)
				{
					bool flag4 = false;
					OperationSite operationSite = array[j];
					_ = array2[j];
					ULS.SendTraceTag(79249u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationQueue.QueueOperation: Queuing operation {0}.", operationSite.Operation);
					flag4 = UnsafeCanProcess(operationSite);
					ULS.SendTraceTag(79250u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationQueue.QueueOperationAsync: UserOperation Site '{0}' has been tested for processing and has returned: {1}", operationSite, flag4);
					if (flag2)
					{
						flag4 = false;
					}
					if (flag4)
					{
						ULS.SendTraceTag(79251u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationQueue.QueueOperation: Attempting to run operation on originating thread (this may still cause an Async operation).");
						UnsafeAddToProcessingList(operationSite);
						if (list == null)
						{
							list = new List<OperationSite>();
						}
						list.Add(operationSite);
					}
					else
					{
						UnsafeAddToPendingList(operationSite);
					}
				}
			}
			if (list != null)
			{
				foreach (OperationSite item in list)
				{
					try
					{
						RunOperation(item);
					}
					catch
					{
						flag3 = true;
						throw;
					}
				}
			}
			if (flag2)
			{
				ProcessQueue();
			}
		}
		catch (Exception ex)
		{
			if (flag3)
			{
				ULS.SendTraceTag(79253u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "OperationQueue.QueueOperationAsync: Error when running the operation synchronously. Error was: {0}", ex);
			}
			else
			{
				ULS.SendTraceTag(79254u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "OperationQueue.QueueOperationAsync: Failed with error {0}", ex);
			}
			QueueOperationAsyncArgs[] array3 = array2;
			foreach (QueueOperationAsyncArgs queueOperationAsyncArgs in array3)
			{
				queueOperationAsyncArgs.SetCallback(null);
				queueOperationAsyncArgs.Dispose();
			}
			if (list != null)
			{
				foreach (OperationSite item2 in list)
				{
					if (item2.Node != null)
					{
						RemoveSiteFromRunningOperations(item2);
					}
				}
			}
			throw;
		}
	}

	internal void RemovePendingOperationSite(OperationSite operationSiteToRemove)
	{
		int num = -1;
		using (new ExcelServerLock(m_lockInfo))
		{
			for (int i = 0; i < m_pendingOperationList.Count; i++)
			{
				if (object.ReferenceEquals(m_pendingOperationList[i], operationSiteToRemove))
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				m_pendingOperationList.RemoveAt(num);
				operationSiteToRemove.ExecutionState.Dispose();
				operationSiteToRemove.Operation.OnRemoveFromPendingPrematurely();
			}
		}
		if (num != -1)
		{
			try
			{
				operationSiteToRemove.QueueOperationAsyncArgs.OneTimeCallback(operationSiteToRemove.QueueOperationAsyncArgs);
			}
			finally
			{
				operationSiteToRemove.QueueOperationAsyncArgs.Dispose();
			}
		}
	}

	private void ValidateQueueReadyForInsertion()
	{
		int num = 50;
		int count = m_pendingOperationList.Count;
		if (count > num)
		{
			ULS.SendTraceTag(79255u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "OperationQueue.ValidateQueueReadyForInsertion: The queue is too long (limit is '{0}' and count is '{1}'). Checking to see if we need to reject request.", num, count);
			if (OperationCountThresholdDetectionTime == null)
			{
				OperationCountThresholdDetectionTime = new TimeStamp(stamp: true);
				return;
			}
			int num2 = 60;
			if (OperationCountThresholdDetectionTime.HasExpired(num2))
			{
				ULS.SendTraceTag(79256u, UlsInformation.CalculationServer, ULSTraceLevel.Monitorable, "OperationQueue.ValidateQueueReadyForInsertion: Queue length has been over the limit for {0} seconds which is over the limit of {1}. Rejecting the request.", OperationCountThresholdDetectionTime.GetAge().TotalSeconds, num2);
				LogAllOperations();
				throw new SessionException(AccessServerMessageId.RetryError);
			}
		}
		else if (OperationCountThresholdDetectionTime != null)
		{
			ULS.SendTraceTag(79257u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "OperationQueue.ValidateQueueReadyForInsertion: The queue is no longer over the limit. Resetting the timestamp.");
			OperationCountThresholdDetectionTime = null;
		}
	}

	private void UnsafeAddToPendingList(OperationSite site)
	{
		ULS.SendTraceTag(79258u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationQueue.UnsafeAddToPendingList: Session currently occupied, or an explicit async operation was issued - queuing operation site '{0}' for later processing. PendingCount={1}", site, m_pendingOperationList.Count);
		ValidateQueueReadyForInsertion();
		site.InheritExecutionState();
		m_pendingOperationList.Add(site);
	}

	private bool UnsafeCanProcess(OperationSite site)
	{
		bool flag = m_currentlyRunningOperationSites.Count == 0 || site.Behavior.OutOfBand;
		if (!flag)
		{
			OperationSite operationSite = null;
			if (m_pendingOperationList.Count > 0)
			{
				operationSite = m_pendingOperationList[0];
			}
			if (operationSite == site || operationSite == null)
			{
				int num = 0;
				int num2 = 0;
				int count = m_currentlyRunningOperationSites.Count;
				foreach (OperationSite currentlyRunningOperationSite in m_currentlyRunningOperationSites)
				{
					if (currentlyRunningOperationSite.Behavior.ConcurrentRequest)
					{
						num2++;
					}
					else if (currentlyRunningOperationSite.Behavior.OutOfBand)
					{
						num++;
					}
				}
				if (count == num)
				{
					flag = true;
				}
				else if (count == num + num2 && site.Behavior.ConcurrentRequest)
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	private void UnsafeAddToProcessingList(OperationSite site)
	{
		LinkedListNode<OperationSite> node = m_currentlyRunningOperationSites.AddLast(site);
		site.Node = node;
	}

	private void RunOperation(OperationSite site)
	{
		site.ExecuteContainedOperationComplete += ExecuteContainedOperationComplete;
		site.ExecuteContainedOperationAsync(site);
	}

	private void ExecuteContainedOperationComplete(OperationSite.ExecuteContainedOperationAsyncArgs args)
	{
		OperationSite operationSite = (OperationSite)args.UserState;
		ULS.SendTraceTag(79259u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationQueue.ExecuteContainedOperationComplete: Got completion event after execution of {0}", operationSite);
		QueueOperationAsyncArgs queueOperationAsyncArgs = operationSite.QueueOperationAsyncArgs;
		if (args.HasError)
		{
			queueOperationAsyncArgs.Exception = args.Exception;
		}
		FinalizeQueueOperation(queueOperationAsyncArgs);
	}

	private void FinalizeQueueOperation(QueueOperationAsyncArgs queueOperationArgs)
	{
		try
		{
			queueOperationArgs.OneTimeCallback(queueOperationArgs);
		}
		finally
		{
			RemoveSiteFromRunningOperations(queueOperationArgs.OperationSite);
			queueOperationArgs.Dispose();
			ProcessQueue();
		}
	}

	private void ProcessQueue()
	{
		bool flag = false;
		while (!flag)
		{
			OperationSite operationSite = null;
			using (new ExcelServerLock(m_lockInfo))
			{
				if (m_pendingOperationList.Count > 0)
				{
					OperationSite operationSite2 = m_pendingOperationList[0];
					if (UnsafeCanProcess(operationSite2))
					{
						UnsafeAddToProcessingList(operationSite2);
						operationSite = operationSite2;
						m_pendingOperationList.RemoveAt(0);
					}
				}
			}
			flag = operationSite == null;
			if (!flag)
			{
				ULS.SendTraceTag(79260u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationQueue.ProcessQueue: Processing the next operation on the queue. Operation={0} PendingCount={1}", operationSite, m_pendingOperationList.Count);
				ExcelServerThreadPool.QueueUserWorkItem(DeferredRunOperation, operationSite, operationSite.ExecutionState);
			}
		}
	}

	private void DeferredRunOperation(object o)
	{
		OperationSite operationSite = o as OperationSite;
		try
		{
			RunOperation(operationSite);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(79263u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationQueue.DeferredRunOperation: Pending operation site '{0}' threw an exeception when executed:{1}", operationSite, ex);
			operationSite.QueueOperationAsyncArgs.Exception = ex;
			FinalizeQueueOperation(operationSite.QueueOperationAsyncArgs);
		}
	}

	private void RemoveSiteFromRunningOperations(OperationSite site)
	{
		using (new ExcelServerLock(m_lockInfo))
		{
			m_currentlyRunningOperationSites.Remove(site.Node);
			site.Node = null;
		}
	}
}
