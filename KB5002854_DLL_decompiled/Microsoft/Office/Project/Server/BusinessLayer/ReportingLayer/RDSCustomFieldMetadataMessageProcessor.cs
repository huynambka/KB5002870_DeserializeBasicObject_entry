using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.Administration;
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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingCustomFieldMetadataSync, QueueConstants.QueueID.ProjectQ, true)]
internal class RDSCustomFieldMetadataMessageProcessor : RDSBaseMessageProcessor
{
	public RDSCustomFieldMetadataMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_005d: Expected O, but got Unknown
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		try
		{
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			if (!CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				return;
			}
			runRDSTransformation(msg2, jobTicket.JobInfoUID, out var _);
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
				m_context.Error.SendTraceTag(1635019621u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Message {0} cannot be executed yet. The RDS operation has slept for {1} minutes by now and it will wake up again in {2} minutes. Reason: {3}", msg.MessageBody.GetType().Name, num.ToString(), SleepParameters.TimeIncrement.ToString(), ex2);
				mContext.WakeupTime = new TimeSpan(0, SleepParameters.TimeIncrement, 0);
				mContext.SetQueueLocalStorage(num + SleepParameters.TimeIncrement);
			}
			else
			{
				m_context.Error.AddGeneralErrorTag(1635019622u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingCustomFieldMetadataChangeMessageFailed, msg2.ToString(), ((Exception)(object)ex2).Message);
			}
		}
		catch (Exception ex3)
		{
			m_context.Error.AddGeneralErrorTag(1635019623u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingCustomFieldMetadataChangeMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex3));
			m_context.Error.SendTraceTag(1635019628u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingCustomFieldMetadataChangeMessageFailed was associated with exception: {0}", ex3);
			flag = false;
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (messageGroup.DuplicatesExist)
		{
			Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus refreshOperationStatus = GetRefreshOperationStatus(MessageAreaType.Epm);
			if (refreshOperationStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.InProgress && refreshOperationStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.StoppingDueToPendingDuplicate)
			{
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	internal void runRDSTransformation(ReportCustomFieldMetadataSyncMessageEx customFieldMetadataChangeMessage, Guid jobInfoUid, out Guid secondaryCustomFieldUid)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		switch (customFieldMetadataChangeMessage.ChangeType)
		{
		case ReportingChangeType.Add:
		case ReportingChangeType.Alter:
			SyncCustomField(customFieldMetadataChangeMessage.CustomFieldTypeUID, customFieldMetadataChangeMessage.IsRefreshItem, jobInfoUid, out secondaryCustomFieldUid);
			break;
		case ReportingChangeType.Delete:
			CustomFieldDelete(customFieldMetadataChangeMessage.CustomFieldTypeUID, customFieldMetadataChangeMessage.IsRefreshItem, jobInfoUid, out secondaryCustomFieldUid);
			break;
		default:
			throw new ReportException("Unhandled change type in CustomFieldMetadataChangeTransformation.run: '" + customFieldMetadataChangeMessage.ChangeType.ToString() + "'");
		}
	}

	private void SyncCustomField(Guid customFieldTypeGuid, bool isRefreshJob, Guid jobInfoUid, out Guid secondaryCustomFieldUid)
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		if (reportingMetadata.CustomFieldExists(customFieldTypeGuid))
		{
			CustomFieldAlter(customFieldTypeGuid, isRefreshJob, jobInfoUid, out secondaryCustomFieldUid);
		}
		else
		{
			CustomFieldAdd(customFieldTypeGuid, isRefreshJob, jobInfoUid, out secondaryCustomFieldUid);
		}
	}

	private void CustomFieldAdd(Guid customFieldTypeGuid, bool isRefreshJob, Guid jobInfoUid, out Guid secondaryCustomFieldUid)
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		secondaryCustomFieldUid = Guid.Empty;
		if (!reportingPlatformReader.GetCustomFieldMetadata2(customFieldTypeGuid, out var customFieldMetadataData, out var secondaryCustomFieldMetadataData))
		{
			m_context.Error.SendTraceTag(1635019631u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Custom field add cannot find the custom field with UID '{0}' on published DB. Operation skipped.", customFieldTypeGuid);
			return;
		}
		CustomField reportingCustomField = ReportingMetadataDal.GetReportingCustomField(customFieldMetadataData.CustomFieldMetadata[0]);
		CustomField val = null;
		if (secondaryCustomFieldMetadataData != null)
		{
			val = ReportingMetadataDal.GetReportingCustomField(secondaryCustomFieldMetadataData.CustomFieldMetadata[0]);
			secondaryCustomFieldUid = val.m_customFieldTypeGuid;
		}
		if (CustomField.TEAM_MD_PROP_UID == customFieldTypeGuid && reportingCustomField.m_lookupTableUID == Guid.Empty)
		{
			m_context.Error.SendTraceTag(1635019634u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] A RDS Custom Field Create was queued for the 'Team Name' custom field. This CF does not have yet a lookup table associated so we won't transfer it in RDB at this point.");
			return;
		}
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Exclusive);
			if (reportingCustomField.m_lookupTableUID != Guid.Empty && !reportingMetadata.LookupTableExists(reportingCustomField.m_lookupTableUID))
			{
				throw new ReportNeedsToWaitException((WaitReason)3, $"Cannot transfer into RDB the custom field UID: '{reportingCustomField.m_customFieldTypeGuid}'. Required lookup table UID: '{reportingCustomField.m_lookupTableUID}' is not yet in RDB");
			}
			int num = reportingMetadata.AddCustomField(reportingCustomField.m_parentEntityTypeGuid, reportingCustomField.m_customFieldTypeGuid, reportingCustomField.m_secondaryCustomFieldGuid, reportingCustomField.m_strCustomFieldName, (byte)reportingCustomField.m_customFieldDataType, reportingCustomField.m_lookupTableUID.ToString(), reportingCustomField.m_fCustomFieldHasWeights, reportingCustomField.m_fAssignmentRollDown, reportingCustomField.m_fCustomFieldIsMultiValueEnabled, reportingCustomField.m_createdDate, reportingCustomField.m_modificationDate, Guid.Empty, 0, RDBUtils.IsRDBUserViewsEnabled());
			switch (num)
			{
			case -1:
				throw new ReportException(string.Concat("Unable to add a custom field: Custom Field: '", reportingCustomField.m_customFieldTypeGuid, "'. MSP_Epm_AddCustomFieldCustom2 was called with invalid arguments."));
			default:
				throw new ReportException(string.Concat("Unable to add a custom field: Custom Field: '", reportingCustomField.m_customFieldTypeGuid, "'. MSP_Epm_AddCustomFieldCustom2 failed. Return code=", num));
			case 0:
				if (val != null)
				{
					num = reportingMetadata.AddCustomField(val.m_parentEntityTypeGuid, val.m_customFieldTypeGuid, val.m_secondaryCustomFieldGuid, val.m_strCustomFieldName, (byte)val.m_customFieldDataType, val.m_lookupTableUID.ToString(), val.m_fCustomFieldHasWeights, val.m_fAssignmentRollDown, val.m_fCustomFieldIsMultiValueEnabled, val.m_createdDate, val.m_modificationDate, Guid.Empty, 0, RDBUtils.IsRDBUserViewsEnabled());
					switch (num)
					{
					case -1:
						throw new ReportException(string.Concat("Unable to add a custom field: Custom Field: '", val.m_customFieldTypeGuid, "'. MSP_Epm_AddCustomFieldCustom2 was called with invalid arguments."));
					default:
						throw new ReportException(string.Concat("Unable to add a custom field: Custom Field: '", val.m_customFieldTypeGuid, "'. MSP_Epm_AddCustomFieldCustom2 failed. Return code=", num));
					case 0:
						break;
					}
				}
				m_context.Dal.CommitTransaction();
				break;
			}
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635019642u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportCustomFieldMetadataSyncMessage (add) failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		try
		{
			if (reportingMetadata.GetSiteCollectionCount() == 1)
			{
				QueueSystem.SendReportingUserViewRefresh(m_context, reportingCustomField.m_parentEntityTypeGuid, isRefreshJob, jobInfoUid);
			}
			else
			{
				m_context.Error.SendTraceTag(3549341u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Skipping reporting view creation due to multiple tenants in database");
			}
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635019876u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.UserViewRefreshMessagedNotQueued, ULSTraceLevel.High, "CustomFieldAdd", reportingCustomField.m_customFieldTypeGuid, Utils.GetEntityName(reportingCustomField.m_parentEntityTypeGuid), ex2);
		}
		if (val != null)
		{
			try
			{
				if (reportingMetadata.GetSiteCollectionCount() == 1)
				{
					QueueSystem.SendReportingUserViewRefresh(m_context, val.m_parentEntityTypeGuid, isRefreshJob, jobInfoUid);
				}
				else
				{
					m_context.Error.SendTraceTag(3549342u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Skipping reporting view creation due to multiple tenants in database");
				}
			}
			catch (Exception ex3)
			{
				m_context.Error.SendEventWithExceptionTag(1635019881u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.UserViewRefreshMessagedNotQueued, ULSTraceLevel.High, "CustomFieldAdd", val.m_customFieldTypeGuid, Utils.GetEntityName(val.m_parentEntityTypeGuid), ex3);
			}
		}
		ReportingPostCustomFieldCreatedEventArgs e = new ReportingPostCustomFieldCreatedEventArgs(customFieldTypeGuid, customFieldMetadataData);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireCustomFieldCreated(m_context, e);
		}
		catch (Exception ex4)
		{
			m_context.Error.SendEventWithExceptionTag(1635019887u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "CustomFieldCreated", e.ToString(), ex4);
		}
		if (val == null)
		{
			return;
		}
		ReportingPostCustomFieldCreatedEventArgs e2 = new ReportingPostCustomFieldCreatedEventArgs(val.m_customFieldTypeGuid, secondaryCustomFieldMetadataData);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireCustomFieldCreated(m_context, e2);
		}
		catch (Exception ex5)
		{
			m_context.Error.SendEventWithExceptionTag(1635019888u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "CustomFieldCreated", e2.ToString(), ex5);
		}
	}

	private void CustomFieldAlter(Guid primaryCustomFieldTypeGuid, bool isRefreshJob, Guid jobInfoUid, out Guid secondaryCustomFieldUid)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		secondaryCustomFieldUid = reportingMetadata.GetSecondaryCustomFieldUid(primaryCustomFieldTypeGuid);
		List<Guid> relatedCustomFieldList = reportingMetadata.GetRelatedCustomFieldList(primaryCustomFieldTypeGuid);
		CustomField customFieldInPubDB;
		CustomFieldDifference val = DetermineCustomFieldDifference(primaryCustomFieldTypeGuid, out customFieldInPubDB);
		if ((int)val == 0)
		{
			return;
		}
		List<Guid> list = new List<Guid>();
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Exclusive);
			foreach (Guid item in relatedCustomFieldList)
			{
				if (InternalCustomFieldAlter(item, customFieldInPubDB, val))
				{
					list.Add(item);
				}
			}
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635019897u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportCustomFieldMetadataSyncMessage (change) failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		Dictionary<Guid, CustomField> dictionary = new Dictionary<Guid, CustomField>();
		foreach (Guid item2 in list)
		{
			CustomField customField = reportingMetadata.GetCustomField(item2);
			dictionary.Add(item2, customField);
		}
		if ((int)val != 0)
		{
			Dictionary<Guid, bool> dictionary2 = new Dictionary<Guid, bool>();
			foreach (CustomField value in dictionary.Values)
			{
				if (!dictionary2.ContainsKey(value.m_parentEntityTypeGuid))
				{
					RefreshUserView(value.m_customFieldTypeGuid, value.m_parentEntityTypeGuid, isRefreshJob, jobInfoUid);
				}
			}
		}
		foreach (Guid item3 in list)
		{
			FireCustomFieldChangePostEvent(item3, dictionary[item3]);
		}
	}

	private CustomFieldDifference DetermineCustomFieldDifference(Guid customFieldTypeGuid, out CustomField customFieldInPubDB)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		ReportingCustomFieldMetadataDataSet secondaryCustomFieldMetadataData = null;
		customFieldInPubDB = null;
		if (!reportingPlatformReader.GetCustomFieldMetadata2(customFieldTypeGuid, out var customFieldMetadataData, out secondaryCustomFieldMetadataData))
		{
			m_context.Error.SendTraceTag(1635019889u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Custom field change cannot find the custom field with UID '{0}' on published DB. Operation skipped.", customFieldTypeGuid);
			return (CustomFieldDifference)0;
		}
		customFieldInPubDB = ReportingMetadataDal.GetReportingCustomField(customFieldMetadataData.CustomFieldMetadata[0]);
		if (secondaryCustomFieldMetadataData != null && secondaryCustomFieldMetadataData.CustomFieldMetadata.Count > 0)
		{
			customFieldInPubDB.m_fAssignmentRollDown = secondaryCustomFieldMetadataData.CustomFieldMetadata[0].AssignmentRollDown;
		}
		CustomField customField = reportingMetadata.GetCustomField(customFieldTypeGuid);
		if (secondaryCustomFieldMetadataData != null && secondaryCustomFieldMetadataData.CustomFieldMetadata.Count > 0)
		{
			CustomField customField2 = reportingMetadata.GetCustomField(secondaryCustomFieldMetadataData.CustomFieldMetadata[0].CustomFieldTypeUID);
			if (customField2 != null)
			{
				customField.m_fAssignmentRollDown = customField2.m_fAssignmentRollDown;
			}
		}
		CustomFieldDifference val = customField.CompareExternalFieldsEx(customFieldInPubDB);
		if ((int)val == 0)
		{
			return (CustomFieldDifference)0;
		}
		CustomFieldDifference val2 = (CustomFieldDifference)2626;
		if ((val & ~val2) != 0)
		{
			throw new ReportException($"Unable to transfer the custom field metadata change. The custom field UID: '{customField.m_customFieldTypeGuid}' was subjected to an unsupported change: '{((object)val).ToString()}'");
		}
		return val;
	}

	private bool InternalCustomFieldAlter(Guid customFieldTypeGuid, CustomField primaryCustomFieldInPubDb, CustomFieldDifference customFieldDifference)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Invalid comparison between Unknown and I4
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		CustomField customField = reportingMetadata.GetCustomField(customFieldTypeGuid);
		if ((customFieldDifference & 0x40) != 0)
		{
			if (customField.m_fCustomFieldIsMultiValueEnabled || !primaryCustomFieldInPubDb.m_fCustomFieldIsMultiValueEnabled)
			{
				throw new ReportException(string.Concat("Switching a custom field from multi-value to single value is unsupported. Custom Field UID: {", customField.m_customFieldTypeGuid, "}"));
			}
			int num = reportingMetadata.AlterCustomFieldSwitchToMultiValue(customFieldTypeGuid, primaryCustomFieldInPubDb.m_modificationDate, RDBUtils.IsRDBUserViewsEnabled());
			switch (num)
			{
			case -1:
				throw new ReportException(string.Concat("Unable to switch a custom field to multi-value: Custom Field: '", primaryCustomFieldInPubDb.m_customFieldTypeGuid, "'. MSP_Epm_AlterCustomFieldSwitchToMultiValue2 was called with invalid arguments."));
			default:
				throw new ReportException(string.Concat("Unable to switch a custom field to multi-value: Custom Field: '", primaryCustomFieldInPubDb.m_customFieldTypeGuid, "'. MSP_Epm_AlterCustomFieldSwitchToMultiValue2 failed. Return code=", num));
			case 0:
				break;
			}
			result = true;
		}
		if ((customFieldDifference & 2) != 0)
		{
			int num2 = reportingMetadata.AlterCustomFieldName(customFieldTypeGuid, primaryCustomFieldInPubDb.m_strCustomFieldName, primaryCustomFieldInPubDb.m_modificationDate, RDBUtils.IsRDBUserViewsEnabled());
			switch (num2)
			{
			case -1:
				throw new ReportException(string.Concat("Unable to alter the name for the custom field: Custom Field: '", primaryCustomFieldInPubDb.m_customFieldTypeGuid, "'. MSP_Epm_AlterCustomFieldName2 was called with invalid arguments."));
			default:
				throw new ReportException(string.Concat("Unable to alter the name for the custom field: Custom Field: '", primaryCustomFieldInPubDb.m_customFieldTypeGuid, "'. MSP_Epm_AlterCustomFieldName2 failed. Return code=", num2));
			case 0:
				break;
			}
			result = true;
		}
		if (string.Compare(customField.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture), EntityCollection.Entities.AssignmentEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0 && (customFieldDifference & 0x200) != 0)
		{
			reportingMetadata.ChangeAssignmentRollDown(customFieldTypeGuid, primaryCustomFieldInPubDb.m_strCustomFieldName, primaryCustomFieldInPubDb.m_fAssignmentRollDown, primaryCustomFieldInPubDb.m_modificationDate);
			result = true;
		}
		if ((int)customFieldDifference == 2048)
		{
			reportingMetadata.AlterCustomFieldModificationDate(customFieldTypeGuid, primaryCustomFieldInPubDb.m_modificationDate);
			result = true;
		}
		return result;
	}

	private void RefreshUserView(Guid customFieldTypeGuid, Guid entityTypeGuid, bool isRefreshJob, Guid jobInfoUid)
	{
		try
		{
			if (m_context.Dal.Reporting.ReportingMetadata.GetSiteCollectionCount() == 1)
			{
				QueueSystem.SendReportingUserViewRefresh(m_context, entityTypeGuid, isRefreshJob, jobInfoUid);
			}
			else
			{
				m_context.Error.SendTraceTag(3549343u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Skipping reporting view creation due to multiple tenants in database");
			}
		}
		catch (Exception ex)
		{
			m_context.Error.SendEventWithExceptionTag(1635019898u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.UserViewRefreshMessagedNotQueued, ULSTraceLevel.High, "CustomFieldChange", customFieldTypeGuid, Utils.GetEntityName(entityTypeGuid), ex);
		}
	}

	private void FireCustomFieldChangePostEvent(Guid customFieldTypeGuid, CustomField customFieldInRdb)
	{
		ReportingCustomFieldMetadataDataSet customFieldDataSet = ReportingMetadataDal.GetCustomFieldDataSet(customFieldInRdb);
		ReportingPostCustomFieldChangedEventArgs e = new ReportingPostCustomFieldChangedEventArgs(customFieldTypeGuid, customFieldDataSet);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireCustomFieldChanged(m_context, e);
		}
		catch (Exception ex)
		{
			m_context.Error.SendEventWithExceptionTag(1635020144u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "CustomFieldChanged", e.ToString(), ex);
		}
	}

	private void CustomFieldDelete(Guid customFieldTypeGuid, bool isRefreshJob, Guid jobInfoUid, out Guid secondaryCustomFieldUid)
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		secondaryCustomFieldUid = Guid.Empty;
		CustomField customField = reportingMetadata.GetCustomField(customFieldTypeGuid);
		if (customField == null)
		{
			m_context.Error.SendTraceTag(1635020146u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Custom field delete cannot find the custom field with UID '{0}' on reporting DB. Operation skipped.", customFieldTypeGuid);
			return;
		}
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Exclusive);
			reportingMetadata.DeleteCustomField(customFieldTypeGuid);
			if (customField.m_secondaryCustomFieldGuid != Guid.Empty)
			{
				secondaryCustomFieldUid = customField.m_secondaryCustomFieldGuid;
				reportingMetadata.DeleteCustomField(secondaryCustomFieldUid);
			}
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635020147u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportCustomFieldMetadataSyncMessage (delete) failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		try
		{
			if (reportingMetadata.GetSiteCollectionCount() == 1)
			{
				QueueSystem.SendReportingUserViewRefresh(m_context, customField.m_parentEntityTypeGuid, isRefreshJob, jobInfoUid);
			}
			else
			{
				m_context.Error.SendTraceTag(3549344u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Skipping reporting view creation due to multiple tenants in database");
			}
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635020148u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.UserViewRefreshMessagedNotQueued, ULSTraceLevel.High, "CustomFieldDelete", customField.m_customFieldTypeGuid, Utils.GetEntityName(customField.m_parentEntityTypeGuid), ex2);
		}
		if (customField.m_secondaryCustomFieldGuid != Guid.Empty)
		{
			try
			{
				if (reportingMetadata.GetSiteCollectionCount() == 1)
				{
					QueueSystem.SendReportingUserViewRefresh(m_context, new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), isRefreshJob, jobInfoUid);
				}
				else
				{
					m_context.Error.SendTraceTag(3549345u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Skipping reporting view creation due to multiple tenants in database");
				}
			}
			catch (Exception ex3)
			{
				m_context.Error.SendEventWithExceptionTag(1635020149u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.UserViewRefreshMessagedNotQueued, ULSTraceLevel.High, "CustomFieldDelete", customField.m_secondaryCustomFieldGuid, "Assignment", ex3);
			}
		}
		ReportingPostCustomFieldDeletedEventArgs e = new ReportingPostCustomFieldDeletedEventArgs(customFieldTypeGuid);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireCustomFieldDeleted(m_context, e);
		}
		catch (Exception ex4)
		{
			m_context.Error.SendEventWithExceptionTag(1635020150u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "CustomFieldDeleted", e.ToString(), ex4);
		}
		if (!(customField.m_secondaryCustomFieldGuid != Guid.Empty))
		{
			return;
		}
		ReportingPostCustomFieldDeletedEventArgs e2 = new ReportingPostCustomFieldDeletedEventArgs(customField.m_secondaryCustomFieldGuid);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireCustomFieldDeleted(m_context, e2);
		}
		catch (Exception ex5)
		{
			m_context.Error.SendEventWithExceptionTag(1635020151u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "CustomFieldDeleted", e2.ToString(), ex5);
		}
	}

	private static bool GetMessage(object msgBody, out ReportCustomFieldMetadataSyncMessageEx msg)
	{
		msg = msgBody as ReportCustomFieldMetadataSyncMessageEx;
		return msg != null;
	}
}
