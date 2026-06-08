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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingTimesheetDelete, QueueConstants.QueueID.TimesheetQ)]
internal class RDSTimesheetDeleteMessageProcessor : RDSTimesheetMessageProcessor
{
	public RDSTimesheetDeleteMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override bool RunRDSTimesheetTransformation(object timesheetMessage, MessageContext mContext, Group messageGroup, JobTicket jobTicket)
	{
		if (!GetMessage(timesheetMessage, out var timesheetDeleteMessage))
		{
			throw new ArgumentException("RunRDSTimesheetTransformation is called with an invalid message parameter");
		}
		if (!CheckIfAllowedToProceed(timesheetDeleteMessage, mContext, messageGroup, jobTicket))
		{
			return false;
		}
		try
		{
			RunWithDeadlockRetry(delegate(ReportingTimesheetDal reportingTimesheetDal)
			{
				reportingTimesheetDal.TimesheetDelete(timesheetDeleteMessage.TimesheetUID);
			});
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635085674u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportTimesheetDeleteMessage failed. The operation was rolled back. Error: {0}", ex);
			throw;
		}
		ReportingPostTimesheetDeletedEventArgs e = new ReportingPostTimesheetDeletedEventArgs(timesheetDeleteMessage.TimesheetUID);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireTimesheetDeleted(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635085675u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "TimesheetDeleted", e.ToString(), ex2);
		}
		return true;
	}

	private static bool GetMessage(object msgBody, out ReportTimesheetDeleteMessageEx msg)
	{
		msg = msgBody as ReportTimesheetDeleteMessageEx;
		return msg != null;
	}
}
