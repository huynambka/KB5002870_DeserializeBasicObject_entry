using System;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal abstract class RDSBaseMessageProcessor : ProcessMessageBase
{
	private enum CheckRefreshDuplicateResult
	{
		DuplicateIsPartOfRefresh,
		DuplicateIsNotPartOfRefresh,
		RefreshMessageNotFound
	}

	protected IPlatformContext m_context;

	public RDSBaseMessageProcessor(IPlatformContext context)
	{
		m_context = context;
	}

	public abstract override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext);

	public abstract override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext);

	public abstract override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete);

	internal Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus GetRefreshOperationStatus(MessageAreaType messageArea)
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		DateTime startDate;
		DateTime endDate;
		return messageArea switch
		{
			MessageAreaType.Epm => reportingMetadata.GetEpmRefreshStatus(out startDate, out endDate), 
			MessageAreaType.Timesheet => reportingMetadata.GetTimesheetRefreshStatus(out startDate, out endDate), 
			MessageAreaType.Wss => reportingMetadata.GetWssRefreshStatus(out startDate, out endDate), 
			_ => throw new ArgumentException($"GetRefreshOperationStatus invoked with an illegal parameter messageArea: {messageArea}"), 
		};
	}

	protected virtual bool CheckIfAllowedToProceed(ReportingBaseMessage msg, MessageContext msgContext, Group messageGroup, JobTicket jobTicket)
	{
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		if (msg.MessageArea != MessageAreaType.Epm && msg.MessageArea != MessageAreaType.Wss && msg.MessageArea != MessageAreaType.Timesheet)
		{
			msgContext.ReturnValue = QueueProcReturnType.CancelGroup;
			throw new ArgumentException($"CheckIfAllowedToProceed invoked with an illegal parameter msg.MessageArea: {msg.MessageArea}");
		}
		Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus refreshOperationStatus = GetRefreshOperationStatus(msg.MessageArea);
		if (refreshOperationStatus == Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.InProgress && !GetIsRefreshMessageAliveFromQueue(msg.MessageArea))
		{
			MarkRefreshJobCancelled(msg.MessageArea);
			refreshOperationStatus = GetRefreshOperationStatus(msg.MessageArea);
		}
		if (msg.IsRefreshItem)
		{
			switch (refreshOperationStatus)
			{
			case Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.InProgress:
				return true;
			case Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.StoppingDueToPendingDuplicate:
				m_context.Error.SendTraceTag(930442288u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] The RDS message will stop because the RDS Refresh that has generated it is aborting.");
				msgContext.ReturnValue = QueueProcReturnType.SkipGroup;
				return false;
			default:
				msgContext.ReturnValue = QueueProcReturnType.CancelGroup;
				throw new ReportException("A RDS message that was spawned during a RDB refresh operation attempted to execute outside of the time range in which the refresh operation run.");
			}
		}
		switch (refreshOperationStatus)
		{
		case Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.FailedLocked:
			msgContext.ReturnValue = QueueProcReturnType.CancelGroup;
			throw new ReportException("The last reporting database refresh failed in a way that most likely corrupted the reporting database. No RDS message will run until the reporting database is refreshed successfully.");
		case Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.StoppingDueToPendingDuplicate:
			m_context.Error.SendTraceTag(930442289u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] The RDS message will stop because there is a RDS Refresh that is aborting, which means a newer one is already queued.");
			msgContext.ReturnValue = QueueProcReturnType.CancelGroup;
			return false;
		case Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.InProgress:
			try
			{
				bool flag = false;
				if (messageGroup.DuplicatesExist)
				{
					CheckRefreshDuplicateResult checkRefreshDuplicateResult = CheckIfTheDuplicateIsRefreshMessage(msg.MessageArea, messageGroup.CorrelationId, messageGroup.MessageType);
					switch (checkRefreshDuplicateResult)
					{
					case CheckRefreshDuplicateResult.DuplicateIsPartOfRefresh:
						m_context.Error.SendTraceTag(964194170u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] The RDS message will be skipped because a duplicate job that's part of a RDB Refresh was found.");
						msgContext.ReturnValue = QueueProcReturnType.SkipGroup;
						return false;
					case CheckRefreshDuplicateResult.RefreshMessageNotFound:
						m_context.Error.SendTraceTag(964194352u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "[RDS] The MSP_AdminStatus table indicates that RDS Refresh is in progress but no RDB Refresh message could be found in progres in the queue. This message will proced");
						return true;
					case CheckRefreshDuplicateResult.DuplicateIsNotPartOfRefresh:
						break;
					default:
						throw new ReportException($"Invalid result ({checkRefreshDuplicateResult}) came from CheckIfTheDuplicateIsRefreshMessage(...) call");
					}
					m_context.Error.SendTraceTag(964194353u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "[RDS] The RDS message will go to sleep because a RDB Refresh is in progress.");
					flag = true;
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					msgContext.WakeupTime = new TimeSpan(0, 5, 0);
					return false;
				}
			}
			catch (Exception ex)
			{
				m_context.Error.SendTraceTag(964194354u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] The RDS message failed to obtain the refresh in progress data: {0}", ex);
				throw new ReportException($"Failed obtain the refresh in progress data: {ex.Message}", ex);
			}
			break;
		}
		return true;
	}

	protected string GetSafeExceptionMessage(Exception ex)
	{
		if (SqlExceptionMatch(ex, 18456, 15151, 229, 15247, 15151))
		{
			return "Queue service identity does not have enough permissions to be able to write to the project server database";
		}
		return ex.Message;
	}

	private bool SqlExceptionMatch(Exception ex, params int[] errorCodes)
	{
		if (!(ex is SqlException ex2))
		{
			return false;
		}
		if (errorCodes == null || errorCodes.Length == 0)
		{
			return true;
		}
		return errorCodes.Contains(ex2.Number);
	}

	private bool GetIsRefreshMessageAliveFromQueue(MessageAreaType messageArea)
	{
		QueueSystem queueSystem = new QueueSystem(m_context);
		QueueStatusDataSet queueStatusDataSet = queueSystem.ReadQueueLocalStorageForJobs(new QueueConstants.JobState[3]
		{
			QueueConstants.JobState.ReadyForProcessing,
			QueueConstants.JobState.Processing,
			QueueConstants.JobState.Sleeping
		}, new QueueConstants.QueueMsgType[1] { QueueConstants.QueueMsgType.ReportingRefresh }, new Guid[1] { QueueSystem.GetReportingRefreshCorrelationUIDForArea(messageArea) }, new DateTime(1753, 1, 1), PlatformContextUtility.GetCurrentDateTime(m_context), int.MaxValue, includeWaitTime: false, QueueConstants.SortColumn.Undefined, QueueConstants.SortOrder.Undefined);
		if (queueStatusDataSet != null && queueStatusDataSet.Status.Rows.Count > 0)
		{
			return true;
		}
		return false;
	}

	private void MarkRefreshJobCancelled(MessageAreaType messageArea)
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		if ((messageArea & MessageAreaType.Epm) != 0)
		{
			reportingMetadata.EpmRefreshCompleted(-1);
		}
		if ((messageArea & MessageAreaType.Timesheet) != 0)
		{
			reportingMetadata.TimesheetRefreshCompleted(-1);
		}
		if ((messageArea & MessageAreaType.Wss) != 0)
		{
			reportingMetadata.WssRefreshCompleted(-1);
		}
	}

	private CheckRefreshDuplicateResult CheckIfTheDuplicateIsRefreshMessage(MessageAreaType area, Guid correlationUid, QueueConstants.QueueMsgType msgType)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		QueueSystem queueSystem = new QueueSystem(m_context);
		QueueStatusDataSet queueStatusDataSet = queueSystem.ReadQueueLocalStorageForJobs(new QueueConstants.JobState[3]
		{
			QueueConstants.JobState.ReadyForProcessing,
			QueueConstants.JobState.Processing,
			QueueConstants.JobState.Sleeping
		}, new QueueConstants.QueueMsgType[1] { QueueConstants.QueueMsgType.ReportingRefresh }, new Guid[1] { QueueSystem.GetReportingRefreshCorrelationUIDForArea(area) }, new DateTime(1753, 1, 1), DateTime.MaxValue, int.MaxValue, includeWaitTime: false, QueueConstants.SortColumn.Undefined, QueueConstants.SortOrder.Undefined);
		if (queueStatusDataSet.Tables.Count == 0)
		{
			throw new ReportException("Failed to read Reporting Refresh QLC");
		}
		if (queueStatusDataSet.Tables[0].Rows.Count > 1)
		{
			throw new ReportException("More than one Reporting Database Refresh message was found in execution");
		}
		if (queueStatusDataSet.Tables[0].Rows.Count == 0)
		{
			return CheckRefreshDuplicateResult.RefreshMessageNotFound;
		}
		RefreshStorageData refreshStorageData = null;
		if (!queueStatusDataSet.Status[0].IsQueueLocalStorageNull())
		{
			QueueBlobObject queueBlobObject = new QueueBlobObject(queueStatusDataSet.Status[0].QueueLocalStorage);
			refreshStorageData = queueBlobObject.QueueBlob as RefreshStorageData;
			if (refreshStorageData == null)
			{
				m_context.Error.SendTraceTag(964194355u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to deserialize the Reporting Refresh information. Assuming the duplicate message is NOT part of Reporting Refresh.");
			}
		}
		Guid messageAreaRefreshTrackingUid = GetMessageAreaRefreshTrackingUid(area, refreshStorageData);
		if (messageAreaRefreshTrackingUid == Guid.Empty)
		{
			return CheckRefreshDuplicateResult.DuplicateIsNotPartOfRefresh;
		}
		try
		{
			QueueStatusDataSet jobsForCorrelationAndStatus = queueSystem.GetJobsForCorrelationAndStatus(new Guid[1] { correlationUid }, new QueueConstants.JobState[1] { QueueConstants.JobState.ReadyForProcessing }, new QueueConstants.QueueMsgType[1] { msgType });
			for (int i = 0; i < jobsForCorrelationAndStatus.Status.Count; i++)
			{
				if (jobsForCorrelationAndStatus.Status[i].JobInfoGUID == messageAreaRefreshTrackingUid)
				{
					return CheckRefreshDuplicateResult.DuplicateIsPartOfRefresh;
				}
			}
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(964194356u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to retreive the list of messages spawned by Reporting Database Refresh. Assuming the duplicate message is NOT part of Reporting Refresh. Exception: {0}", ex);
		}
		return CheckRefreshDuplicateResult.DuplicateIsNotPartOfRefresh;
	}

	private static Guid GetMessageAreaRefreshTrackingUid(MessageAreaType area, RefreshStorageData refreshStorageData)
	{
		if (refreshStorageData == null)
		{
			return Guid.Empty;
		}
		return area switch
		{
			MessageAreaType.Epm => refreshStorageData.EpmRefreshTrackingUid, 
			MessageAreaType.Timesheet => refreshStorageData.TimesheetRefreshTrackingUid, 
			MessageAreaType.Wss => refreshStorageData.WssRefreshTrackingUid, 
			_ => Guid.Empty, 
		};
	}
}
