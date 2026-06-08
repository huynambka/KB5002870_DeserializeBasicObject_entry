using System;
using System.Data.SqlClient;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingTimesheetPeriodDelete, QueueConstants.QueueID.TimesheetQ)]
internal class RDSTimesheetPeriodDeleteMessageProcessor : RDSTimesheetMessageProcessor
{
	public RDSTimesheetPeriodDeleteMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override bool RunRDSTimesheetTransformation(object timesheetMessage, MessageContext mContext, Group messageGroup, JobTicket jobTicket)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!GetMessage(timesheetMessage, out var msg))
		{
			throw new ArgumentException("RunRDSTimesheetTransformation is caled with an invalid message parameter");
		}
		if (!CheckIfAllowedToProceed(msg, mContext, messageGroup, jobTicket))
		{
			return false;
		}
		ReportingTimesheetDal reportingTimesheet = m_context.Dal.Reporting.ReportingTimesheet;
		try
		{
			m_context.Dal.BeginTransaction();
			if (!reportingTimesheet.PeriodExists(msg.PeriodUID))
			{
				throw new ReportException($"[RDS] Failed to delete period UID {msg.PeriodUID} from reporting database. This period is not stored on reporting database.");
			}
			reportingTimesheet.PeriodDelete(msg.PeriodUID);
			reportingTimesheet.DeletePeriodFromTimesheetProject(msg.PeriodUID);
			QueueSystem.SendTimesheetProjectAggregationMessage(m_context, msg.PeriodUID, isPartOfRefresh: false);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635085680u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportTimesheetPeriodDeleteMessage failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			if (ex is SqlException ex2 && ex2.IsForeignKeyConstraintViolation())
			{
				throw new ReportNeedsToWaitException((WaitReason)4, $"Cannot delete the period UID: '{msg.PeriodUID}'. A FK constraint was thrown.", (Exception)ex2);
			}
			throw;
		}
		ReportingPostTimesheetPeriodDeletedEventArgs e = new ReportingPostTimesheetPeriodDeletedEventArgs(msg.PeriodUID);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireTimesheetPeriodDeleted(m_context, e);
		}
		catch (Exception ex3)
		{
			m_context.Error.SendEventWithExceptionTag(1635085681u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "TimesheetPeriodDeleted", e.ToString(), ex3);
		}
		return true;
	}

	private static bool GetMessage(object msgBody, out ReportTimesheetPeriodDeleteMessageEx msg)
	{
		msg = msgBody as ReportTimesheetPeriodDeleteMessageEx;
		return msg != null;
	}
}
