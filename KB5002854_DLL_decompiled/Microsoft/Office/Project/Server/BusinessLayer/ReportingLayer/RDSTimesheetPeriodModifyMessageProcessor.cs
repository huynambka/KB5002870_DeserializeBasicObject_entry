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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingTimesheetPeriodSync, QueueConstants.QueueID.TimesheetQ)]
internal class RDSTimesheetPeriodModifyMessageProcessor : RDSTimesheetMessageProcessor
{
	public RDSTimesheetPeriodModifyMessageProcessor(IPlatformContext context)
		: base(context)
	{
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
		bool flag = reportingTimesheet.PeriodExists(msg.PeriodUID);
		try
		{
			m_context.Dal.BeginTransaction();
			reportingTimesheet.ModifyPeriod(msg);
			if (!flag)
			{
				m_context.Error.SendTraceTag(895709551u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, $"[RDS] ReportTimesheetPeriodSyncMessage will transfer the new period in the timesheet project. PeriodUID: '{msg.PeriodUID}'. PeriodName:'{PIIUtility.FormatForPIIScrub(msg.PeriodName)}'");
				reportingTimesheet.AddPeriodToTimesheetProject(msg.PeriodUID, msg.PeriodName);
			}
			else
			{
				m_context.Error.SendTraceTag(895709556u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, $"[RDS] ReportTimesheetPeriodSyncMessage will sync up the name of an existing period in the timesheet project. PeriodUID: '{msg.PeriodUID}'. PeriodName:'{PIIUtility.FormatForPIIScrub(msg.PeriodName)}'");
				reportingTimesheet.SyncPeriodInTimesheetProject(msg.PeriodUID, msg.PeriodName);
			}
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635085682u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportTimesheetPeriodSyncMessage failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		if (flag)
		{
			ReportingPostTimesheetPeriodChangedEventArgs e = new ReportingPostTimesheetPeriodChangedEventArgs(msg.PeriodUID, msg.PeriodStartDate, msg.PeriodEndDate, msg.PeriodName, msg.PeriodStatus);
			try
			{
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireTimesheetPeriodChanged(m_context, e);
			}
			catch (Exception ex2)
			{
				m_context.Error.SendEventWithExceptionTag(1635085683u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "TimesheetPeriodChanged", e.ToString(), ex2);
			}
		}
		else
		{
			ReportingPostTimesheetPeriodCreatedEventArgs e2 = new ReportingPostTimesheetPeriodCreatedEventArgs(msg.PeriodUID, msg.PeriodStartDate, msg.PeriodEndDate, msg.PeriodName, msg.PeriodStatus);
			try
			{
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireTimesheetPeriodCreated(m_context, e2);
			}
			catch (Exception ex3)
			{
				m_context.Error.SendEventWithExceptionTag(1635085684u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "TimesheetPeriodCreated", e2.ToString(), ex3);
			}
		}
		return true;
	}

	private static bool GetMessage(object msgBody, out ReportTimesheetPeriodSyncMessageEx msg)
	{
		msg = msgBody as ReportTimesheetPeriodSyncMessageEx;
		return msg != null;
	}
}
