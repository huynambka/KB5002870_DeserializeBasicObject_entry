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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingTimesheetSave, QueueConstants.QueueID.TimesheetQ)]
internal class RDSTimesheetSaveMessageProcessor : RDSTimesheetMessageProcessor
{
	public RDSTimesheetSaveMessageProcessor(IPlatformContext context)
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
		ReportingTimesheetSaveDataSet timesheetSaveDataset = null;
		TimesheetCustomFieldData timesheetCustomFieldData = null;
		try
		{
			reportingPlatformReader.GetTimesheetData(msg.TimesheetUID, out timesheetSaveDataset, out timesheetCustomFieldData);
			if (timesheetSaveDataset.TimesheetData.Count == 0)
			{
				return true;
			}
			ReportingTimesheetCustomFieldMetadataDataSet timesheetCustomFieldsMetadataData = PrepareCustomFieldDataInvolvedInTimesheetTransfer(msg.TimesheetUID, timesheetCustomFieldData);
			reportingTimesheet.TimesheetSave(msg.TimesheetUID, timesheetSaveDataset, timesheetCustomFieldData, timesheetCustomFieldsMetadataData, out var refreshTimesheetLineUserView);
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
						m_context.Error.SendTraceTag(3549347u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Skipping reporting view creation due to multiple tenants in database");
					}
				}
				catch (Exception ex)
				{
					m_context.Error.SendEventWithExceptionTag(875771502u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.TimsheetUserViewRefreshMessagedNotQueued, ULSTraceLevel.High, ex);
				}
			}
			ReportingPostTimesheetSavedEventArgs e = new ReportingPostTimesheetSavedEventArgs(msg.TimesheetUID);
			try
			{
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireTimesheetSaved(m_context, e);
			}
			catch (Exception ex2)
			{
				m_context.Error.SendEventWithExceptionTag(1635085685u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "TimesheetSaved", e.ToString(), ex2);
			}
			return true;
		}
		catch
		{
			throw;
		}
		finally
		{
			timesheetSaveDataset?.Dispose();
			timesheetCustomFieldData?.Dispose();
		}
	}

	private static bool GetMessage(object msgBody, out ReportTimesheetSaveMessageEx msg)
	{
		msg = msgBody as ReportTimesheetSaveMessageEx;
		return msg != null;
	}
}
