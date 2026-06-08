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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingTimesheetClassSync, QueueConstants.QueueID.TimesheetQ)]
internal class RDSTimesheetClassCreateMessageProcessor : RDSTimesheetMessageProcessor
{
	public RDSTimesheetClassCreateMessageProcessor(IPlatformContext context)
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
		try
		{
			m_context.Dal.BeginTransaction();
			reportingTimesheet.CreateClass(msg);
			reportingTimesheet.UpdateTimesheetClassInEpm(msg);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635085672u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportTimesheetClassSyncMessage failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		ReportingPostTimesheetClassChangedEventArgs e = new ReportingPostTimesheetClassChangedEventArgs(msg.ClassUID, msg.ClassType, msg.ClassName, msg.ClassDescription);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireTimesheetClassChanged(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635085673u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "TimesheetClassChanged", e.ToString(), ex2);
		}
		return true;
	}

	private static bool GetMessage(object msgBody, out ReportTimesheetClassSyncMessageEx msg)
	{
		msg = msgBody as ReportTimesheetClassSyncMessageEx;
		return msg != null;
	}
}
