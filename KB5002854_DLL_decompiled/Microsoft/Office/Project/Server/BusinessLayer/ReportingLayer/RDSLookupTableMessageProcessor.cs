using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingLookupTableSync, QueueConstants.QueueID.ProjectQ, true)]
internal class RDSLookupTableMessageProcessor : RDSBaseMessageProcessor
{
	public RDSLookupTableMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_0055: Expected O, but got Unknown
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
			runRDSTransformation(msg2);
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
				m_context.Error.SendTraceTag(1635020393u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Message {0} cannot be executed yet. The RDS operation has slept for {1} minutes by now and it will wake up again in {2} minutes. Reason: {3}", msg.MessageBody.GetType().Name, num.ToString(), SleepParameters.TimeIncrement.ToString(), ex2);
				mContext.WakeupTime = new TimeSpan(0, SleepParameters.TimeIncrement, 0);
				mContext.SetQueueLocalStorage(num + SleepParameters.TimeIncrement);
			}
			else
			{
				m_context.Error.AddGeneralErrorTag(1635020394u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingLookupTableChangeMessageFailed, msg2.ToString(), ((Exception)(object)ex2).Message);
			}
		}
		catch (Exception ex3)
		{
			m_context.Error.AddGeneralErrorTag(1635020664u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingLookupTableChangeMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex3));
			m_context.Error.SendTraceTag(1635021158u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingLookupTableChangeMessageFailed was associated with exception: {0}", ex3);
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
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

	internal void runRDSTransformation(ReportLookupTableSyncMessageEx lookupTableChangeMessage)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		switch (lookupTableChangeMessage.ChangeType)
		{
		case ReportingChangeType.Add:
		case ReportingChangeType.Alter:
			LookupTableAlter(lookupTableChangeMessage.LookupTableUID, lookupTableChangeMessage);
			break;
		case ReportingChangeType.Delete:
			LookupTableDelete(lookupTableChangeMessage.LookupTableUID);
			break;
		default:
			throw new ReportException("Unhandled change type in LookupTableChangeTransformation.run: '" + lookupTableChangeMessage.ChangeType.ToString() + "'");
		}
	}

	private void LookupTableAlter(Guid lookupTableUID, ReportLookupTableSyncMessageEx lookupTableChangeMessage)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		ReportingLookupTableDal reportingLookupTable = m_context.Dal.Reporting.ReportingLookupTable;
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		LookupTableDescription val = null;
		bool flag = false;
		string text = "";
		DBRevision reportingLastKnownLookupTableRevision = reportingLookupTable.GetReportingLastKnownLookupTableRevision(lookupTableUID);
		bool flag2 = false;
		ReportingLookupTableData lookupTableData;
		try
		{
			if (reportingPlatformReader.GetLookupTableInfoPostRevision(lookupTableUID, reportingLastKnownLookupTableRevision, out var lookupTableMetadataDataset, out lookupTableData))
			{
				flag2 = true;
				val = GetLookupTableDescriptionFromMetadata(lookupTableMetadataDataset);
			}
		}
		catch (Exception ex)
		{
			throw new ReportException("Failed to read the lookup table data from the published database. Lookup Table UID='" + lookupTableUID.ToString(string.Empty, CultureInfo.InvariantCulture) + ". Lookup Name = " + text + ". Reporting Last Known Revision = " + reportingLastKnownLookupTableRevision.ToString(), ex);
		}
		if (!flag2)
		{
			m_context.Error.SendTraceTag(1635021665u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Lookup table operation type '{0}' cannot find the lookup table with UID '{1}' on published DB. Operation skipped.", lookupTableChangeMessage.ChangeType.ToString(), lookupTableUID);
			return;
		}
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Exclusive);
			bool lookupTableMetadataChanged = false;
			LookupTableDescription lookupTable = reportingMetadata.GetLookupTable(val.m_lookupTableUID);
			if (lookupTable == null)
			{
				flag = true;
				lookupTableMetadataChanged = true;
				string viewName;
				int num = reportingMetadata.AddLookupTable(val.m_lookupTableUID, val.m_strLookupTableName, val.m_fHasNoHierarchy, (byte)val.m_memberType, RDBUtils.IsRDBUserViewsEnabled(), out viewName);
				switch (num)
				{
				case -1:
					throw new ReportException(string.Concat("Unable to create the lookup table '", val.m_lookupTableUID, "'. MSP_Epm_AddLookupTable was called with invalid arguments."));
				default:
					throw new ReportException(string.Concat("Unable to create the lookup table '", val.m_lookupTableUID, "'. MSP_Epm_AddLookupTable failed. Return code=", num.ToString(CultureInfo.InvariantCulture)));
				case 0:
					break;
				}
			}
			else if (!val.CompareExternalFields(lookupTable))
			{
				lookupTableMetadataChanged = true;
				string viewName2;
				int num2 = reportingMetadata.AlterLookupTable(val.m_lookupTableUID, val.m_strLookupTableName, val.m_fHasNoHierarchy, (byte)val.m_memberType, RDBUtils.IsRDBUserViewsEnabled(), out viewName2);
				switch (num2)
				{
				case -1:
					throw new ReportException(string.Concat("Unable to alter the lookup table '", val.m_lookupTableUID, "'. MSP_Epm_AlterLookupTable2 was called with invalid arguments."));
				default:
					throw new ReportException(string.Concat("Unable to alter the lookup table '", val.m_lookupTableUID, "'. MSP_Epm_AlterLookupTable2 failed. Return code=", num2.ToString(CultureInfo.InvariantCulture)));
				case 0:
					break;
				}
			}
			reportingLookupTable.UpdateLookupTableData(lookupTableUID, lookupTableData);
			m_context.Dal.CommitTransaction();
			LogLookupTableDataset(lookupTableUID, flag, lookupTableMetadataChanged, lookupTableData);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendTraceTag(1635021686u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportLookupTableSyncMessage (add/change) failed. The operation will be rolled back. Error: {0}", ex2);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		if (flag)
		{
			ReportingPostLookupTableCreatedEventArgs e = new ReportingPostLookupTableCreatedEventArgs(lookupTableUID);
			try
			{
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireLookupTableCreated(m_context, e);
				return;
			}
			catch (Exception ex3)
			{
				m_context.Error.SendEventWithExceptionTag(1635021687u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "LookupTableCreated", e.ToString(), ex3);
				return;
			}
		}
		ReportingPostLookupTableChangedEventArgs e2 = new ReportingPostLookupTableChangedEventArgs(lookupTableUID);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireLookupTableChanged(m_context, e2);
		}
		catch (Exception ex4)
		{
			m_context.Error.SendEventWithExceptionTag(1635021688u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "LookupTableChanged", e2.ToString(), ex4);
		}
	}

	private void LookupTableDelete(Guid lookupTableUID)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		LookupTableDescription lookupTable = reportingMetadata.GetLookupTable(lookupTableUID);
		if (lookupTable == null)
		{
			m_context.Error.SendTraceTag(1635021940u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Lookup table delete operation cannot find the lookup table with UID '{0}' on reporting DB. Operation skipped.", lookupTableUID);
			return;
		}
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Exclusive);
			List<CustomField> allCustomFieldsData = reportingMetadata.GetAllCustomFieldsData();
			foreach (CustomField item in allCustomFieldsData)
			{
				if (item.m_lookupTableUID == lookupTableUID)
				{
					throw new ReportNeedsToWaitException((WaitReason)2, $"Cannot delete lookup table {lookupTable.m_strLookupTableName}, UID: '{lookupTableUID}'. There is still at least one custom field using it: {item.m_strCustomFieldName}, UID: '{item.m_customFieldTypeGuid}'");
				}
			}
			reportingMetadata.DeleteLookupTable(lookupTable);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635022179u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportLookupTableSyncMessage (delete) failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		ReportingPostLookupTableDeletedEventArgs e = new ReportingPostLookupTableDeletedEventArgs(lookupTableUID);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireLookupTableDeleted(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635022436u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "LookupTableDeleted", e.ToString(), ex2);
		}
	}

	private static LookupTableDescription GetLookupTableDescriptionFromMetadata(ReportingLookupTableMetadataDataSet lookupTableMetadataDataset)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (lookupTableMetadataDataset.LookupTableMetadata.Rows.Count != 1)
		{
			throw new ReportException("GetLookupTableDescriptionFromMetadata called with invalid dataset. Dataset rows count = " + lookupTableMetadataDataset.LookupTableMetadata.Rows.Count);
		}
		ReportingLookupTableMetadataDataSet.LookupTableMetadataRow lookupTableMetadataRow = lookupTableMetadataDataset.LookupTableMetadata[0];
		RDBLookupTableMemberType rDBLookupTableMember = GetRDBLookupTableMember((LookupTables.MaskSequence)lookupTableMetadataRow.MemberType);
		return new LookupTableDescription(lookupTableMetadataRow.LookupTableUID, lookupTableMetadataRow.LookupTableName, !lookupTableMetadataRow.HasHierarchy, rDBLookupTableMember);
	}

	private static RDBLookupTableMemberType GetRDBLookupTableMember(LookupTables.MaskSequence publishedMemberType)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		switch (publishedMemberType)
		{
		case LookupTables.MaskSequence.NUMBER_TEXT:
		case LookupTables.MaskSequence.UPPERCASE:
		case LookupTables.MaskSequence.LOWERCASE:
		case LookupTables.MaskSequence.CHARACTERS:
			return (RDBLookupTableMemberType)0;
		case LookupTables.MaskSequence.DATE:
			return (RDBLookupTableMemberType)4;
		case LookupTables.MaskSequence.COST:
			return (RDBLookupTableMemberType)5;
		case LookupTables.MaskSequence.DURATION:
			return (RDBLookupTableMemberType)6;
		case LookupTables.MaskSequence.NUMBER_DECIMAL:
			return (RDBLookupTableMemberType)7;
		case LookupTables.MaskSequence.FLAG:
			return (RDBLookupTableMemberType)8;
		default:
			throw new ReportException("Invalid call to GetRDBLookupTableMember. Member type as read from the published database is invalid: " + publishedMemberType);
		}
	}

	private void LogLookupTableDataset(Guid lookupTableUID, bool fIsANewLookupTable, bool lookupTableMetadataChanged, ReportingLookupTableData lookupTableData)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LookupTableUID=");
			stringBuilder.Append(lookupTableUID.ToString(string.Empty, CultureInfo.InvariantCulture));
			stringBuilder.Append(" NewLookupTable=");
			stringBuilder.Append(fIsANewLookupTable.ToString());
			stringBuilder.Append(" LookupTableMetadataChanged=");
			stringBuilder.Append(lookupTableMetadataChanged.ToString());
			if (lookupTableData != null)
			{
				stringBuilder.Append(" Transfered Revision={R:");
				stringBuilder.Append(lookupTableData.m_transferRevision.RevisionRank.ToString());
				stringBuilder.Append(",C:");
				stringBuilder.Append(lookupTableData.m_transferRevision.RevisionCounter.ToString());
				stringBuilder.Append("}");
				stringBuilder.Append(" Transfered LookupTableData rows=");
				stringBuilder.Append(lookupTableData.m_lookupTableData.LookupTableData.Count);
			}
			else
			{
				stringBuilder.Append(" LookupTableData=null");
			}
			m_context.Error.SendTraceTag(1635022439u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Lookup table transfer stats: " + stringBuilder.ToString());
		}
		catch (Exception)
		{
		}
	}

	private static bool GetMessage(object msgBody, out ReportLookupTableSyncMessageEx msg)
	{
		msg = msgBody as ReportLookupTableSyncMessageEx;
		return msg != null;
	}
}
