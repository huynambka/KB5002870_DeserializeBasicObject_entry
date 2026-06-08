using System;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WinProjSaveQueue
{
	private QueueSystem queueSys;

	private Sender sender;

	private WinProjTraceContext traceContext;

	private Guid projectId;

	private Guid jobGuid;

	private bool sessionInitialized;

	private WinProjSaveQueue(WinProjTraceContext traceContext, Guid projectId, Guid jobGuid)
	{
		this.traceContext = traceContext;
		queueSys = new QueueSystem(traceContext.Context);
		sender = queueSys.GetQueueSender();
		this.projectId = projectId;
		sessionInitialized = false;
		this.jobGuid = jobGuid;
	}

	internal void CancelExistingJobs()
	{
		queueSys.CancelCorrelation(projectId, cancelSendIncompleteJobs: true);
	}

	internal void CreateJob(QueueConstants.QueueMsgType jobType)
	{
		try
		{
			JobTicket jobTicket = new JobTicket(jobGuid, traceContext.Context.TrackingId, projectId);
			QueueConstants.QueueMsgPriority priority = QueueConstants.QueueMsgPriority.StandardPriority;
			QueueConstants.CorrelationPriority correlationPriority = QueueConstants.CorrelationPriority.StandardPriority;
			sender.UnsafeBeginMessageGroup(jobType, priority, correlationPriority, projectId, null, jobTicket, null, null);
			sessionInitialized = true;
		}
		catch (CorrelationBlockedException innerEx)
		{
			throw new WinProjException(traceContext, innerEx, "Correlation blocked for " + projectId, PSErrorID.GeneralQueueCorrelationBlocked);
		}
	}

	private void ReestablishContextForJobIfNeeded()
	{
		if (!sessionInitialized)
		{
			sender.UnsafeResumeMessageGroup(jobGuid);
			sessionInitialized = true;
		}
	}

	private void CommitJob()
	{
		sender.UnsafeEndMessageGroup();
	}

	internal static WinProjSaveQueue GetQueue(Guid projGuid, Guid jobGuid, WinProjTraceContext wpTraceContext)
	{
		return new WinProjSaveQueue(wpTraceContext, projGuid, jobGuid);
	}

	internal void AddSaveChunkToJob(SerializableProjectSaveData saveData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("WinProjSaveQueue - AddSaveChunkToJob", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ReestablishContextForJobIfNeeded();
			SaveProjectChunkMessage saveProjectChunkMessage = new SaveProjectChunkMessage(saveData);
			byte[] messageBody = saveProjectChunkMessage.Serialize();
			sender.UnsafeSend(messageBody);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void SaveFinalChunkAndCommitJob(SerializableProjectPostSaveData saveData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("WinProjSaveQueue - SaveFinalChunkAndCommitJob", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ReestablishContextForJobIfNeeded();
			SaveProjectFinalChunkMessage saveProjectFinalChunkMessage = new SaveProjectFinalChunkMessage(saveData);
			byte[] messageBody = saveProjectFinalChunkMessage.Serialize();
			sender.UnsafeSend(messageBody);
			CommitJob();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
