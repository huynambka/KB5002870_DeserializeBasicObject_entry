using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingProjectDelete, QueueConstants.QueueID.ProjectQ)]
internal class ProjectDeleteMessageProcessor : RDSBaseMessageProcessor
{
	public ProjectDeleteMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		try
		{
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			if (!CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				return;
			}
			runRDSTransformation(msg2);
			flag = true;
		}
		catch (Exception ex)
		{
			m_context.Error.AddGeneralErrorTag(1635022448u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingProjectChangeMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(1635022454u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingProjectChangeMessageFailed (delete) was associated with exception: {0}", ex);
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

	internal void runRDSTransformation(ReportProjectDeleteMessageEx projectDeleteMessage)
	{
		ProjectDelete(projectDeleteMessage.ProjectUID);
		m_context.Error.SendTraceTag(1635022693u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "[RDS] QueueSynchronizeProjectWorkspace for Project Uid={0}", projectDeleteMessage.ProjectUID);
		QueueSystem.SendSynchronizeProjectWorkspaceMessage(PSUtility.NewSequentialUid(), m_context, projectDeleteMessage.ProjectUID, forceFullSync: false);
	}

	private void ProjectDelete(Guid projectGuid)
	{
		ReportingProjectDal reportingProject = m_context.Dal.Reporting.ReportingProject;
		try
		{
			reportingProject.DeleteResourcePlan(projectGuid);
			reportingProject.DeleteProject(projectGuid);
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635022694u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportProjectDEleteMessage for project {0} failed. The operation will be rolled back. Error: {1}", projectGuid, ex);
			throw;
		}
		ReportingPostProjectDeletedEventArgs e = new ReportingPostProjectDeletedEventArgs(projectGuid);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireProjectDeleted(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635022695u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ProjectDeleted", e.ToString(), ex2);
		}
	}

	private static bool GetMessage(object msgBody, out ReportProjectDeleteMessageEx msg)
	{
		msg = msgBody as ReportProjectDeleteMessageEx;
		return msg != null;
	}
}
