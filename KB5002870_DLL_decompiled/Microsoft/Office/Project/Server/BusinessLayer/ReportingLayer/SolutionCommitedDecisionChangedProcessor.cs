using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingSolutionCommitedDecisionSync, QueueConstants.QueueID.ProjectQ)]
internal class SolutionCommitedDecisionChangedProcessor : RDSBaseMessageProcessor
{
	public SolutionCommitedDecisionChangedProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_0081: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Invalid message body received: '{0}' could not be converted to 'ReportCommitedSolutionDecisionSyncMessage'", new object[1] { msg.MessageBody.GetType().Name }));
		}
		try
		{
			if (!CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				return;
			}
			runRDSTransformation(msg2);
			FirePostSyncEvent(msg2.OptimizerSolutionUID);
			flag = true;
		}
		catch (ReportNeedsToWaitException ex)
		{
			ReportNeedsToWaitException ex2 = ex;
			flag = false;
			int num = 0;
			object queueLocalStorage = mContext.GetQueueLocalStorage();
			if (queueLocalStorage != null)
			{
				num = (int)queueLocalStorage;
			}
			if (num <= SleepParameters.MaxTime)
			{
				m_context.Error.SendTraceTag(963473201u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Message {0} cannot be executed yet. The RDS operation has slept for {1} minutes by now and it will wake up again in {2} minutes. Reason: {3}", msg.MessageBody.GetType().Name, num.ToString(), SleepParameters.TimeIncrement.ToString(), ex2);
				mContext.WakeupTime = new TimeSpan(0, SleepParameters.TimeIncrement, 0);
				mContext.SetQueueLocalStorage(num + SleepParameters.TimeIncrement);
			}
			else
			{
				m_context.Error.AddGeneralErrorTag(963473202u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingSolutionCommitedDecisionChangedMessageFailed, msg2.ToString(), ((Exception)(object)ex2).Message);
			}
		}
		catch (Exception ex3)
		{
			m_context.Error.AddGeneralErrorTag(963473203u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingSolutionCommitedDecisionChangedMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex3));
			m_context.Error.SendTraceTag(963473204u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingSolutionCommittedDecisionChangedMessageFailed was associated with exception: {0}", ex3);
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (messageGroup.DuplicatesExist)
		{
			Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus refreshOperationStatus = GetRefreshOperationStatus(MessageAreaType.Epm);
			if (refreshOperationStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.InProgress && refreshOperationStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.StoppingDueToPendingDuplicate)
			{
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	internal void runRDSTransformation(ReportCommitedSolutionDecisionSyncMessage message)
	{
		ProjectDal project = m_context.Dal.Operational.Project;
		ReportingProjectDal reportingProject = m_context.Dal.Reporting.ReportingProject;
		m_context.Dal.BeginTransaction();
		try
		{
			ReportingProjectCommitDataSet solutionCommittedDecisions = project.GetSolutionCommittedDecisions(message.OptimizerSolutionUID);
			IEnumerable<Guid> source = (from row in solutionCommittedDecisions.CommittedDecisionsData.OfType<ReportingProjectCommitDataSet.CommittedDecisionsDataRow>()
				select row.ProjectUID).Distinct();
			reportingProject.ClearSolutionCommittedDecisionsNoResult(source.ToArray());
			reportingProject.InsertSolutionCommitedData(solutionCommittedDecisions);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	internal void FirePostSyncEvent(Guid optimizerSolutionUid)
	{
		try
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(m_context);
			ReportingEventManager reporting = serverEventManager.Reporting;
			reporting.FireCommittedSolutionDecisionChanged(m_context, new ReportingPostCommittedSolutionDecisionChangedEventArgs(optimizerSolutionUid));
		}
		catch (Exception ex)
		{
			m_context.Error.SendEventWithExceptionTag(963473205u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "CommittedSolutionDecisionChanged", string.Format(CultureInfo.InvariantCulture, "{0} SolutionUID = {1}", new object[2] { "Optimizer", optimizerSolutionUid }), ex);
		}
	}

	private static bool GetMessage(object msgBody, out ReportCommitedSolutionDecisionSyncMessage msg)
	{
		msg = msgBody as ReportCommitedSolutionDecisionSyncMessage;
		return msg != null;
	}
}
