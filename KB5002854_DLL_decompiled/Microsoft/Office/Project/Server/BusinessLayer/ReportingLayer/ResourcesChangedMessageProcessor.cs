using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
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
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingResourceSync, QueueConstants.QueueID.ProjectQ)]
internal class ResourcesChangedMessageProcessor : RDSBaseMessageProcessor
{
	public ResourcesChangedMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_00c1: Expected O, but got Unknown
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		if (!(msg.MessageBody is ReportResourceSyncMessageEx reportResourceSyncMessageEx))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		Guid guid = new Guid("638C2047-AA9E-418E-92F9-FA8B1A4BC1B3");
		if (!SPKillSwitch.IsActivated(guid, "1/25/2017", "ProjectServer_SkipDuplicateReportResourceSyncMessages") && reportResourceSyncMessageEx.ChangeType != ReportingChangeType.Delete && messageGroup.DuplicatesExist)
		{
			m_context.Error.SendTraceTag(21345734u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate ReportResourceSyncMessageEx message");
			mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			return;
		}
		try
		{
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			if (!CheckIfAllowedToProceed(reportResourceSyncMessageEx, mContext, messageGroup, jobTicket))
			{
				return;
			}
			runRDSTransformation(reportResourceSyncMessageEx);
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
			if (num <= SleepParameters.MaxTime)
			{
				m_context.Error.SendTraceTag(1635083637u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Message {0} cannot be executed yet. The RDS operation has slept for {1} minutes by now and it will wake up again in {2} minutes. Reason: {3}", msg.MessageBody.GetType().Name, num.ToString(), SleepParameters.TimeIncrement.ToString(), ex2);
				mContext.WakeupTime = new TimeSpan(0, SleepParameters.TimeIncrement, 0);
				mContext.SetQueueLocalStorage(num + SleepParameters.TimeIncrement);
			}
			else
			{
				m_context.Error.AddGeneralErrorTag(1635083638u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingResourceChangeMessageFailed, reportResourceSyncMessageEx.ToString(), ((Exception)(object)ex2).Message);
			}
		}
		catch (Exception ex3)
		{
			m_context.Error.AddGeneralErrorTag(1635084386u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingResourceChangeMessageFailed, reportResourceSyncMessageEx.ToString(), GetSafeExceptionMessage(ex3));
			m_context.Error.SendTraceTag(1635084388u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingResourceChangeMessageFailed was associated with exception: {0}", ex3);
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	internal void runRDSTransformation(ReportResourceSyncMessageEx resourceChangeMessage)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		switch (resourceChangeMessage.ChangeType)
		{
		case ReportingChangeType.Add:
		case ReportingChangeType.Alter:
			ResourceSet(resourceChangeMessage);
			break;
		case ReportingChangeType.Delete:
			ResourceDelete(resourceChangeMessage);
			break;
		default:
			throw new ReportException("Unhandled change type in ResourceChangeTransformation.run: '" + resourceChangeMessage.ChangeType.ToString() + "'");
		}
	}

	private void ResourceSet(ReportResourceSyncMessageEx resourceChangeMessage)
	{
		ReportingResourceDal reportingResource = m_context.Dal.Reporting.ReportingResource;
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		Guid resourceUID = resourceChangeMessage.ResourceUID;
		if (!reportingPlatformReader.ResourceExists(resourceUID))
		{
			m_context.Error.SendTraceTag(1635084643u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Resource operation cannot find the resource with UID '{0}' on published DB. Operation skipped.", resourceUID);
		}
		else if (reportingResource.ResourceExists(resourceUID))
		{
			ResourceSet(resourceUID, resourceChangeMessage.ChangeType, resourceChangeMessage.ResourceChangeType, isNewResource: false, resourceChangeMessage.IsRefreshItem);
		}
		else
		{
			ResourceSet(resourceUID, resourceChangeMessage.ChangeType, resourceChangeMessage.ResourceChangeType, isNewResource: true, resourceChangeMessage.IsRefreshItem);
		}
	}

	private void ResourceSet(Guid resourceUid, ReportingChangeType changeType, ReportingResourceChangeType resourceChangeType, bool isNewResource, bool isPartOfRefresh)
	{
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		ReportingResourceDal reportingResource = m_context.Dal.Reporting.ReportingResource;
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		ReportingResourceTimephasedDataSet reportingResourceTimephasedDataSet = null;
		NonTimephasedResourceData nonTimephasedResourceData = null;
		ArrayList arrayList = new ArrayList();
		bool[] array = new bool[1];
		bool[] validResourceFlagArray = array;
		Guid[] array2 = new Guid[1] { resourceUid };
		bool flag = (resourceChangeType & ReportingResourceChangeType.NonTimephasedChange) != 0;
		bool flag2 = (resourceChangeType & ReportingResourceChangeType.TimePhasedCapacity) != 0;
		bool flag3 = false;
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			List<Guid> transferedCustomFieldList = new List<Guid>();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Calendar, DAL.AppLockMode.Shared);
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Shared);
			try
			{
				nonTimephasedResourceData = reportingPlatformReader.GetNonTimePhasedResourceData(resourceUid, flag);
				if (flag)
				{
					BuildCustomFieldListInvolvedInResourceTransfer(nonTimephasedResourceData, transferedCustomFieldList);
				}
				ReportingResourceDataSet.ResourceDataRow resourceDataRow = nonTimephasedResourceData.m_resourceDataset.ResourceData.FindByResourceUID(resourceUid);
				if (resourceDataRow != null)
				{
					if (resourceDataRow.ResourceType == 1)
					{
						flag2 = false;
					}
					flag3 = (resourceDataRow.ResourceType != 2 && resourceDataRow.ResourceType != 20) || (!resourceDataRow.IsResourceIsTeamNull() && resourceDataRow.ResourceIsTeam);
				}
				if (!KillSwitch.ForceSetNonTimePhasedResourceDataKillSwitch_IsActivated)
				{
					m_context.Error.SendTraceTag(36262486u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS ReportResourceSync] ShouldTransferNonTimePhasedData: {0}, ShouldTransferTimePhaseCapacity: {1}, ShouldCleanUpCapacityData: {2}", flag, flag2, flag3);
				}
				if (flag2 || flag3)
				{
					TimeRange resourceCapacityTimeRange = reportingResource.GetResourceCapacityTimeRange();
					if (resourceCapacityTimeRange == null)
					{
						throw new ReportException($"Cannot set the resource capacity data in the project server reporting database for resource {resourceUid}The resource capacity time range is not defined.");
					}
					arrayList.Add(resourceCapacityTimeRange);
					if (!KillSwitch.ForceSetNonTimePhasedResourceDataKillSwitch_IsActivated)
					{
						m_context.Error.SendTraceTag(36262487u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS ReportResourceSync] TimePhaseCapacity timerange start: {0} and end: {1}", resourceCapacityTimeRange.Start, resourceCapacityTimeRange.End);
					}
				}
				if (flag2 && !flag3)
				{
					IReportingResourceSerializer reportingResourceSerializer = new ReportingResourceSerializer(m_context.Dal.Operational.Dataedit);
					reportingResourceTimephasedDataSet = reportingResourceSerializer.GetResourceTimephasedData(array2, validResourceFlagArray, resourceChangeType, arrayList, 1440);
				}
			}
			catch (Exception ex)
			{
				throw new ReportException("Failed to read the resource data from the published database. Resource UID='" + resourceUid, ex);
			}
			Utils.CheckCustomFieldsMetadata(transferedCustomFieldList, reportingMetadata, reportingPlatformReader, m_context.Error, m_context.Dal, resourceUid);
			if (flag || (!KillSwitch.ForceSetNonTimePhasedResourceDataKillSwitch_IsActivated && isNewResource))
			{
				m_context.Error.SendTraceTag(36262488u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS ReportResourceSync] Setting NonTimePhasedResourceData for the {0} resource: {1}", isNewResource ? "new" : "existing", resourceUid);
				reportingResource.SetNonTimePhasedResourceData(nonTimephasedResourceData);
			}
			if (flag3)
			{
				reportingResource.ClearTimephasedResourceData(arrayList, array2, new bool[1] { true });
			}
			if (flag2 && reportingResourceTimephasedDataSet != null && !flag3)
			{
				if (!KillSwitch.ForceSetNonTimePhasedResourceDataKillSwitch_IsActivated)
				{
					m_context.Error.SendTraceTag(36262489u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS ReportResourceSync] Setting {0} rows of ResourceTimephasedData for the {1} resource: {2}", reportingResourceTimephasedDataSet.ResourceTimephasedData.Rows.Count, isNewResource ? "new" : "existing", resourceUid);
				}
				reportingResource.SetTimephasedResourceData(arrayList, array2, validResourceFlagArray, reportingResourceTimephasedDataSet);
			}
			if (isNewResource && !isPartOfRefresh)
			{
				TransferTimesheetAssignmentsOwnedByResource(resourceUid);
			}
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex2)
		{
			m_context.Dal.RollbackTransaction();
			m_context.Error.SendTraceTag(1635084653u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportResourceSyncMessage (add/change) failed. The operation will be rolled back. Error: {0}", ex2);
			throw;
		}
		if (isNewResource)
		{
			ReportingPostResourceCreatedEventArgs e = new ReportingPostResourceCreatedEventArgs(resourceUid);
			try
			{
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireResourceCreated(m_context, e);
				return;
			}
			catch (Exception ex3)
			{
				m_context.Error.SendEventWithExceptionTag(1635084897u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ResourceCreated", e.ToString(), ex3);
				return;
			}
		}
		ReportingPostResourceChangedEventArgs e2 = new ReportingPostResourceChangedEventArgs(resourceUid, flag, flag2);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireResourceChanged(m_context, e2);
		}
		catch (Exception ex4)
		{
			m_context.Error.SendEventWithExceptionTag(1635084901u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ResourceChanged", e2.ToString(), ex4);
		}
	}

	private static void BuildCustomFieldListInvolvedInResourceTransfer(NonTimephasedResourceData nonTimephasedResourceData, List<Guid> transferedCustomFieldList)
	{
		if (nonTimephasedResourceData.m_customFieldValuesCode.CustomFieldCodeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(nonTimephasedResourceData.m_customFieldValuesCode, transferedCustomFieldList);
		}
		if (nonTimephasedResourceData.m_customFieldValuesDate.CustomFieldDateTimeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(nonTimephasedResourceData.m_customFieldValuesDate, transferedCustomFieldList);
		}
		if (nonTimephasedResourceData.m_customFieldValuesDuration.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(nonTimephasedResourceData.m_customFieldValuesDuration, transferedCustomFieldList);
		}
		if (nonTimephasedResourceData.m_customFieldValuesFlag.CustomFieldBooleanData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(nonTimephasedResourceData.m_customFieldValuesFlag, transferedCustomFieldList);
		}
		if (nonTimephasedResourceData.m_customFieldValuesNumber.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(nonTimephasedResourceData.m_customFieldValuesNumber, transferedCustomFieldList);
		}
		if (nonTimephasedResourceData.m_customFieldValuesText.CustomFieldStringData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(nonTimephasedResourceData.m_customFieldValuesText, transferedCustomFieldList);
		}
	}

	private void ResourceDelete(ReportResourceSyncMessageEx resourceChangeMessage)
	{
		ReportingResourceDal reportingResource = m_context.Dal.Reporting.ReportingResource;
		_ = m_context.Dal.Reporting.ReportingMetadata;
		bool flag = false;
		if (!reportingResource.ResourceExists(resourceChangeMessage.ResourceUID))
		{
			m_context.Error.SendTraceTag(1635084918u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Resource delete operation cannot find the resource with UID '{0}' on reporting DB. Operation skipped.", resourceChangeMessage.ResourceUID);
			return;
		}
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Calendar, DAL.AppLockMode.Shared);
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Resource_Delete, DAL.AppLockMode.Exclusive);
			flag = reportingResource.DeleteResource(resourceChangeMessage.ResourceUID);
			UpdateTimesheetProjectAfterResourceDelete(resourceChangeMessage.ResourceUID, resourceChangeMessage.IsRefreshItem);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635085170u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportResourceSyncMessage (delete) failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		if (!flag)
		{
			return;
		}
		ReportingPostResourceDeletedEventArgs e = new ReportingPostResourceDeletedEventArgs(resourceChangeMessage.ResourceUID);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireResourceDeleted(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635085422u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ResourceDeleted", e.ToString(), ex2);
		}
	}

	private void UpdateTimesheetProjectAfterResourceDelete(Guid resourceUid, bool isPartOfRefresh)
	{
		ReportingTimesheetDal reportingTimesheet = m_context.Dal.Reporting.ReportingTimesheet;
		if (!reportingTimesheet.GetTimesheetListForResource(resourceUid, out var timesheetUidListDataset))
		{
			return;
		}
		m_context.Error.SendTraceTag(895709547u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[RDS] Resource delete has update the timesheet project since the deleted resource owns timesheets. Resource UID: {0}.", new object[1] { resourceUid }));
		foreach (ReportingEntitiesListDataSet.ListOfEntitiesRow listOfEntity in timesheetUidListDataset.ListOfEntities)
		{
			Guid periodForTimesheet = reportingTimesheet.GetPeriodForTimesheet(listOfEntity.EntityUID);
			QueueSystem.SendTimesheetProjectAggregationMessage(m_context, periodForTimesheet, isPartOfRefresh);
		}
	}

	private void TransferTimesheetAssignmentsOwnedByResource(Guid resourceUid)
	{
		ReportingTimesheetDal reportingTimesheet = m_context.Dal.Reporting.ReportingTimesheet;
		if (!reportingTimesheet.GetTimesheetListForResource(resourceUid, out var timesheetUidListDataset))
		{
			return;
		}
		m_context.Error.SendTraceTag(895709548u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[RDS] Resource add has to transfer working admin timesheet lines in the timesheet project. This is a result of a race condition. The resource owner UID: {0} was not yet hosted in RDB when its timesheet were saved.", new object[1] { resourceUid }));
		HashSet<Guid> hashSet = new HashSet<Guid>();
		using (DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope())
		{
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Resource_Timesheet, DAL.AppLockMode.Exclusive, resourceUid.ToString());
			foreach (ReportingEntitiesListDataSet.ListOfEntitiesRow listOfEntity in timesheetUidListDataset.ListOfEntities)
			{
				reportingTimesheet.TransferTimesheetAssignments(listOfEntity.EntityUID);
				Guid periodForTimesheet = reportingTimesheet.GetPeriodForTimesheet(listOfEntity.EntityUID);
				if (!hashSet.Contains(periodForTimesheet))
				{
					hashSet.Add(periodForTimesheet);
				}
			}
		}
		foreach (Guid item in hashSet)
		{
			QueueSystem.SendTimesheetProjectAggregationMessage(m_context, item, isPartOfRefresh: false);
		}
	}
}
