using System;
using System.Collections.Generic;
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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingTimesheetStatusSync, QueueConstants.QueueID.TimesheetQ)]
internal class RDSTimesheetStatusChangeMessageProcessor : RDSTimesheetMessageProcessor
{
	private static List<TSStatusTransition> Transitions = InitTransitionsList();

	public RDSTimesheetStatusChangeMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	private static List<TSStatusTransition> InitTransitionsList()
	{
		List<TSStatusTransition> list = new List<TSStatusTransition>(13);
		list.Add(new TSStatusTransition(TimesheetEnum.Status.InProgress, TimesheetEnum.Status.Submitted));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Submitted, TimesheetEnum.Status.InProgress));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Submitted, TimesheetEnum.Status.Acceptable));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Submitted, TimesheetEnum.Status.Approved));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Submitted, TimesheetEnum.Status.Rejected));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Acceptable, TimesheetEnum.Status.InProgress));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Acceptable, TimesheetEnum.Status.Submitted));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Acceptable, TimesheetEnum.Status.Acceptable));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Acceptable, TimesheetEnum.Status.Approved));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Acceptable, TimesheetEnum.Status.Rejected));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Approved, TimesheetEnum.Status.InProgress));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Approved, TimesheetEnum.Status.Acceptable));
		list.Add(new TSStatusTransition(TimesheetEnum.Status.Rejected, TimesheetEnum.Status.Submitted));
		return list;
	}

	public override bool RunRDSTimesheetTransformation(object timesheetMessage, MessageContext mContext, Group messageGroup, JobTicket jobTicket)
	{
		if (!GetMessage(timesheetMessage, out var msg))
		{
			throw new ArgumentException("RunRDSTimesheetTransformation is caled with an invalid message parameter");
		}
		if (!CheckIfAllowedToProceed(msg, mContext, messageGroup, jobTicket))
		{
			return false;
		}
		ReportingTimesheetDal reportingTimesheet = m_context.Dal.Reporting.ReportingTimesheet;
		ReportingTimesheetDataSet reportingTimesheetData = reportingTimesheet.GetReportingTimesheetData(msg.TimesheetUID);
		try
		{
			m_context.Dal.BeginTransaction();
			reportingTimesheet.StatusChange(msg);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635085686u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportTimesheetStatusSyncMessage failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		if (reportingTimesheetData.TimesheetData.Rows.Count > 0)
		{
			ReportingTimesheetDataSet.TimesheetDataRow timesheetDataRow = (ReportingTimesheetDataSet.TimesheetDataRow)reportingTimesheetData.TimesheetData.Rows[0];
			TimesheetEnum.Status timesheetStatusID = (TimesheetEnum.Status)timesheetDataRow.TimesheetStatusID;
			if (!Transitions.Contains(new TSStatusTransition(timesheetStatusID, msg.TimesheetStatus)))
			{
				m_context.Error.SendTraceTag(1635085687u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, $"[RDS] ReportTimesheetStatusSyncMessage for a status change between initial timesheet status '{timesheetStatusID.ToString()}' to current timesheet status {msg.TimesheetStatus.ToString()} was missed by RDS.");
			}
		}
		ReportingPostTimesheetStatusChangedEventArgs e = new ReportingPostTimesheetStatusChangedEventArgs(msg.TimesheetUID, msg.TimesheetStatus, msg.ModifiedDate, msg.ResourceUID, msg.ResourceName);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireTimesheetStatusChanged(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635085688u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "TimesheetStatusChanged", e.ToString(), ex2);
		}
		return true;
	}

	private static bool GetMessage(object msgBody, out ReportTimesheetStatusSyncMessageEx msg)
	{
		msg = msgBody as ReportTimesheetStatusSyncMessageEx;
		return msg != null;
	}
}
