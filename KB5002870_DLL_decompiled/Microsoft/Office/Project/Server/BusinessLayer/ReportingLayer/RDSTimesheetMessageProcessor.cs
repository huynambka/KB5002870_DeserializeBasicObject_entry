using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal abstract class RDSTimesheetMessageProcessor : RDSBaseMessageProcessor
{
	public RDSTimesheetMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_0053: Expected O, but got Unknown
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			if (msg == null || msg.MessageBody == null)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				return;
			}
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			if (!RunRDSTimesheetTransformation(msg.MessageBody, mContext, messageGroup, jobTicket))
			{
				return;
			}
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
			PSErrorID psErrorID;
			if (num <= SleepParameters.MaxTime)
			{
				m_context.Error.SendTraceTag(1635085676u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Message {0} cannot be executed yet. The RDS operation has slept for {1} minutes by now and it will wake up again in {2} minutes. Reason: {3}", msg.MessageBody.GetType().Name, num.ToString(), SleepParameters.TimeIncrement.ToString(), ex2);
				mContext.WakeupTime = new TimeSpan(0, SleepParameters.TimeIncrement, 0);
				mContext.SetQueueLocalStorage(num + SleepParameters.TimeIncrement);
			}
			else if (TryGetPsErrorID(msg.MessageBody, m_context, (Exception)(object)ex2, out psErrorID))
			{
				m_context.Error.AddGeneralErrorTag(1635085677u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", psErrorID, msg.MessageBody.ToString(), ((Exception)(object)ex2).Message);
			}
		}
		catch (ArgumentException)
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		catch (Exception ex4)
		{
			if (TryGetPsErrorID(msg.MessageBody, m_context, ex4, out var psErrorID2))
			{
				m_context.Error.AddGeneralErrorTag(1635085678u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", psErrorID2, msg.MessageBody.ToString(), GetSafeExceptionMessage(ex4));
				m_context.Error.SendTraceTag(1635085679u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: {0} was associated with exception: {1}", psErrorID2.ToString(), ex4);
			}
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	private static bool TryGetPsErrorID(object messageBody, IPlatformContext context, Exception ex, out PSErrorID psErrorID)
	{
		switch (messageBody.GetType().Name)
		{
		case "ReportTimesheetAdjustMessage":
		case "ReportTimesheetAdjustMessageEx":
			psErrorID = PSErrorID.ReportingTimesheetAdjustMessageFailed;
			return true;
		case "ReportTimesheetClassSyncMessage":
		case "ReportTimesheetClassSyncMessageEx":
			psErrorID = PSErrorID.ReportingTimesheetClassCreateMessageFailed;
			return true;
		case "ReportTimesheetDeleteMessage":
		case "ReportTimesheetDeleteMessageEx":
			psErrorID = PSErrorID.ReportingTimesheetDeleteMessageFailed;
			return true;
		case "ReportTimesheetPeriodDeleteMessage":
		case "ReportTimesheetPeriodDeleteMessageEx":
			psErrorID = PSErrorID.ReportingTimesheetPeriodDeleteMessageFailed;
			return true;
		case "ReportTimesheetPeriodSyncMessage":
		case "ReportTimesheetPeriodSyncMessageEx":
			psErrorID = PSErrorID.ReportingTimesheetPeriodMessageFailed;
			return true;
		case "ReportTimesheetSaveMessage":
		case "ReportTimesheetSaveMessageEx":
			psErrorID = PSErrorID.ReportingTimesheetSaveMessageFailed;
			return true;
		case "ReportTimesheetStatusSyncMessage":
		case "ReportTimesheetStatusSyncMessageEx":
			psErrorID = PSErrorID.ReportingTimesheetStatusChangeMessageFailed;
			return true;
		default:
			context.Error.SendTraceTag(846608247u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Unable to determine the correct error ID when handling an error in RDS Timesheet section. GetPsErrorID called with invalid object type: {0}. Original error: {1}", messageBody.GetType().Name, ex);
			psErrorID = PSErrorID.GeneralInvalidValue;
			return false;
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	protected static List<Guid> BuildCustomFieldListInvolvedInTimesheetTransfer(TimesheetCustomFieldData timesheetCustomFieldData)
	{
		List<Guid> list = new List<Guid>();
		if (timesheetCustomFieldData.CustomFieldValuesCode.CustomFieldCodeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(timesheetCustomFieldData.CustomFieldValuesCode, list);
		}
		if (timesheetCustomFieldData.CustomFieldValuesDate.CustomFieldDateTimeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(timesheetCustomFieldData.CustomFieldValuesDate, list);
		}
		if (timesheetCustomFieldData.CustomFieldValuesDuration.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(timesheetCustomFieldData.CustomFieldValuesDuration, list);
		}
		if (timesheetCustomFieldData.CustomFieldValuesFlag.CustomFieldBooleanData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(timesheetCustomFieldData.CustomFieldValuesFlag, list);
		}
		if (timesheetCustomFieldData.CustomFieldValuesNumber.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(timesheetCustomFieldData.CustomFieldValuesNumber, list);
		}
		if (timesheetCustomFieldData.CustomFieldValuesText.CustomFieldStringData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(timesheetCustomFieldData.CustomFieldValuesText, list);
		}
		return list;
	}

	protected ReportingTimesheetCustomFieldMetadataDataSet PrepareCustomFieldDataInvolvedInTimesheetTransfer(Guid timesheetUid, TimesheetCustomFieldData timesheetCustomFieldData)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
			List<Guid> list = BuildCustomFieldListInvolvedInTimesheetTransfer(timesheetCustomFieldData);
			ReportingTimesheetCustomFieldMetadataDataSet timesheetCustomFieldMetadata = reportingPlatformReader.GetTimesheetCustomFieldMetadata(timesheetUid);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Guid item in list)
			{
				ReportingTimesheetCustomFieldMetadataDataSet.CustomFieldMetadataRow customFieldMetadataRow = timesheetCustomFieldMetadata.CustomFieldMetadata.FindByCustomFieldTypeUID(item);
				if (customFieldMetadataRow == null)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(item.ToString(string.Empty, CultureInfo.InvariantCulture));
				}
			}
			if (stringBuilder.Length > 0)
			{
				throw new ReportException($"There are several custom field values for wich the metadata is missing from MSP_TIMESHEET_CUSTOM_FIELD_DEFINITION. Timesheet: '{timesheetUid}'. Custom field List: {stringBuilder.ToString()}");
			}
			return timesheetCustomFieldMetadata;
		}
		catch (ReportNeedsToWaitException)
		{
			throw;
		}
		catch (ReportException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			throw new ReportException("Failed to verify the custom field metadata while transfering timesheet data", ex3);
		}
	}

	protected void TransferTimesheetAssignments(Guid timesheetUid)
	{
		_ = m_context.Dal.Reporting.ReportingMetadata;
		RunWithDeadlockRetry(delegate(ReportingTimesheetDal reportingTimesheetDal)
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Resource_Delete, DAL.AppLockMode.Shared);
			ReportingResourceDal reportingResource = m_context.Dal.Reporting.ReportingResource;
			if (reportingResource.TimesheetOwnerExists(timesheetUid, out var resourceUid))
			{
				appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Resource_Timesheet, DAL.AppLockMode.Exclusive, resourceUid.ToString());
				reportingTimesheetDal.TransferTimesheetAssignments(timesheetUid);
				Guid periodForTimesheet = reportingTimesheetDal.GetPeriodForTimesheet(timesheetUid);
				QueueSystem.SendTimesheetProjectAggregationMessage(m_context, periodForTimesheet, isPartOfRefresh: false);
			}
			else
			{
				m_context.Error.SendTraceTag(895709550u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, $"[RDS] Timesheet save or adjust will NOT transfer the working admin timesheet lines in the timesheet project. The resource owner UID: {resourceUid} is not yet hosted in RDB.");
			}
		});
	}

	protected void RunWithDeadlockRetry(Action<ReportingTimesheetDal> action, int maxRetries = 255, int retrySleepMs = 100)
	{
		ReportingTimesheetDal reportingTimesheet = m_context.Dal.Reporting.ReportingTimesheet;
		int num = 0;
		while (true)
		{
			try
			{
				m_context.Dal.BeginTransaction();
				action(reportingTimesheet);
				m_context.Dal.CommitTransaction();
				break;
			}
			catch (Exception ex)
			{
				m_context.Dal.RollbackTransaction();
				if (!(ex is SqlException ex2) || !ex2.IsDeadlockError())
				{
					throw;
				}
				if (num > maxRetries)
				{
					throw;
				}
			}
			num++;
			Thread.Sleep(retrySleepMs);
		}
	}

	public abstract bool RunRDSTimesheetTransformation(object timesheetMessage, MessageContext mContext, Group messageGroup, JobTicket jobTicket);
}
