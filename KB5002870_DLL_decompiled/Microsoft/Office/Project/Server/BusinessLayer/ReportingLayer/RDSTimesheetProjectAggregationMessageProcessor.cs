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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingTimesheetProjectAggregation, QueueConstants.QueueID.TimesheetQ)]
internal class RDSTimesheetProjectAggregationMessageProcessor : RDSBaseMessageProcessor
{
	public RDSTimesheetProjectAggregationMessageProcessor(IPlatformContext context)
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
			m_context.Error.AddGeneralErrorTag(895709748u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingTimesheetProjectAggregationMessageFailed, msg2.ToString(), ex.Message);
			m_context.Error.SendTraceTag(895709811u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingTimesheetProjectAggregationMessageFailed was associated with exception: {0}", ex);
			flag = false;
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (messageGroup.DuplicatesExist)
		{
			mContext.ReturnValue = QueueProcReturnType.SkipGroup;
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	internal void runRDSTransformation(ReportTimesheetProjectAggregationMessage timesheetProjectAggregationMessage)
	{
		ReportingProjectDal reportingProject = m_context.Dal.Reporting.ReportingProject;
		Guid periodUid = timesheetProjectAggregationMessage.PeriodUid;
		try
		{
			m_context.Dal.BeginTransaction();
			reportingProject.AggregateTimesheetProject(periodUid);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(895709815u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportTimesheetProjectAggregationMessage '{0}' failed. The operation will be rolled back. Error: {1}", timesheetProjectAggregationMessage.ToString(), ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		ReportingPostTimesheetProjectAggregatedEventArgs e = new ReportingPostTimesheetProjectAggregatedEventArgs(periodUid);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireTimesheetProjectAggregated(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(895709816u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "TimesheetProjectAggregated", e.ToString(), ex2);
		}
	}

	private static bool GetMessage(object msgBody, out ReportTimesheetProjectAggregationMessage msg)
	{
		msg = msgBody as ReportTimesheetProjectAggregationMessage;
		return msg != null;
	}
}
