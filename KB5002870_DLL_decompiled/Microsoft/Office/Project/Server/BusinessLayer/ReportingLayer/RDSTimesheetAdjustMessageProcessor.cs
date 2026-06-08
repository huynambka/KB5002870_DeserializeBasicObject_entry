using System;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingTimesheetAdjust, QueueConstants.QueueID.TimesheetQ)]
internal class RDSTimesheetAdjustMessageProcessor : RDSTimesheetMessageProcessor
{
	public RDSTimesheetAdjustMessageProcessor(IPlatformContext context)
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
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		ReportingTimesheetAdjustDataSet timesheetAdjustData = null;
		TimesheetCustomFieldData timesheetCustomFieldData = null;
		try
		{
			reportingPlatformReader.GetTimesheetAdjustData(msg.TimesheetUID, out timesheetAdjustData, out timesheetCustomFieldData);
			ReportingTimesheetCustomFieldMetadataDataSet timesheetCustomFieldsMetadataData = PrepareCustomFieldDataInvolvedInTimesheetTransfer(msg.TimesheetUID, timesheetCustomFieldData);
			reportingTimesheet.TimesheetAdjust(msg.TimesheetUID, timesheetAdjustData, timesheetCustomFieldData, timesheetCustomFieldsMetadataData, out var refreshTimesheetLineUserView);
			TransferTimesheetAssignments(msg.TimesheetUID);
			if (refreshTimesheetLineUserView)
			{
				try
				{
					Guid jobInfoUID = jobTicket.JobInfoUID;
					if (m_context.Dal.Reporting.ReportingMetadata.GetSiteCollectionCount() == 1)
					{
						QueueSystem.SendReportingUserViewRefresh(m_context, Microsoft.Office.Project.Server.Library.Reporting.TimesheetEntityUID, msg.IsRefreshItem, jobInfoUID);
					}
					else
					{
						m_context.Error.SendTraceTag(3549346u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Skipping reporting view creation due to multiple tenants in database");
					}
				}
				catch (Exception ex)
				{
					m_context.Error.SendEventWithExceptionTag(875771501u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.TimsheetUserViewRefreshMessagedNotQueued, ULSTraceLevel.High, ex);
				}
			}
			ReportingPostTimesheetAdjustedEventArgs e = new ReportingPostTimesheetAdjustedEventArgs(msg.TimesheetUID, msg.AdjustmentUID);
			try
			{
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireTimesheetAdjusted(m_context, e);
			}
			catch (Exception ex2)
			{
				m_context.Error.SendEventWithExceptionTag(1635085671u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "TimesheetAdjusted", e.ToString(), ex2);
			}
			return true;
		}
		catch
		{
			throw;
		}
		finally
		{
			timesheetAdjustData?.Dispose();
			timesheetCustomFieldData?.Dispose();
		}
	}

	private static bool GetMessage(object msgBody, out ReportTimesheetAdjustMessageEx msg)
	{
		msg = msgBody as ReportTimesheetAdjustMessageEx;
		return msg != null;
	}
}
