using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class Utils
{
	internal const string ProjectLastPublishedDate = "ProjectLastPublishedDate";

	private Utils()
	{
	}

	internal static string GetEntityName(Guid entityTypeUid)
	{
		string strA = entityTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture);
		if (string.Compare(strA, EntityCollection.Entities.ProjectEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Project";
		}
		if (string.Compare(strA, EntityCollection.Entities.TaskEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Task";
		}
		if (string.Compare(strA, EntityCollection.Entities.AssignmentEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Assignment";
		}
		if (string.Compare(strA, EntityCollection.Entities.ResourceEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Resource";
		}
		if (string.Compare(strA, Microsoft.Office.Project.Server.Library.Reporting.TimesheetEntityUID.ToString(string.Empty, CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Timesheet";
		}
		throw new ArgumentException("GetEntityName called with an illegal entity type UID: {" + entityTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "}");
	}

	[Conditional("DEBUG")]
	internal static void LogTableLocks(DAL dal, DataStoreEnum store, string contextString)
	{
	}

	internal static void LogStartRDSMessage(JobTicket jobTicket, Message msg, IPSError psError)
	{
		try
		{
			psError.SendTraceTag(1647342192u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[RDS] Start processing RDS job {0}. Message type {1}. Message: {2}.", new object[3]
			{
				jobTicket.JobUID,
				msg.MessageBody.GetType().Name.ToString(),
				msg.MessageBody.ToString()
			}));
		}
		catch (Exception)
		{
		}
	}

	internal static void CheckCustomFieldsMetadata(List<Guid> transferedCustomFieldList, ReportingMetadataDal reportingMetadataDal, ReportingPlatformReaderDal reportingPlatformReaderDal, IPSError psError, DAL dal, Guid EntityUID)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Dictionary<Guid, CustomField> customFieldMetadataListFromPubDB = reportingPlatformReaderDal.GetCustomFieldMetadataListFromPubDB(transferedCustomFieldList);
			Dictionary<Guid, CustomField> customFieldMetadataListFromRDB = reportingMetadataDal.GetCustomFieldMetadataListFromRDB(transferedCustomFieldList);
			CustomFieldMetadataMismatch customFieldMetadataMismatch = DetectCustomFieldMetadataMismatch(customFieldMetadataListFromPubDB, customFieldMetadataListFromRDB, psError, dal, reportingMetadataDal, (DAL dl, ReportingMetadataDal reportingMetadatadal, Guid cfUid, string cpType) => GetCPTableForCF(dl, reportingMetadatadal, cfUid, cpType));
			if ((customFieldMetadataMismatch & CustomFieldMetadataMismatch.MustWait) != CustomFieldMetadataMismatch.NoMismatch)
			{
				throw new ReportNeedsToWaitException((WaitReason)1, string.Format(CultureInfo.InvariantCulture, "One or more custom field metadata mismatch were detected while transfering Entity '{0}'", new object[1] { EntityUID.ToString(string.Empty, CultureInfo.InvariantCulture) }));
			}
		}
		catch (ReportNeedsToWaitException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new ReportException("Failed to verify the custom field metadata while transfering project data", ex2);
		}
	}

	internal static CustomFieldMetadataMismatch DetectCustomFieldMetadataMismatch(Dictionary<Guid, CustomField> customFieldMetadataOnPubDB, Dictionary<Guid, CustomField> customFieldMetadataOnRDB, IPSError psError, DAL dal, ReportingMetadataDal reportingMetadataDal, Func<DAL, ReportingMetadataDal, Guid, string, string> GetCPTable)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		CustomFieldMetadataMismatch customFieldMetadataMismatch = CustomFieldMetadataMismatch.NoMismatch;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (CustomField value5 in customFieldMetadataOnPubDB.Values)
		{
			if (customFieldMetadataOnRDB.TryGetValue(value5.m_customFieldTypeGuid, out var value))
			{
				CustomFieldDifference val = value5.CompareExternalFieldsEx(value);
				if ((val & 0xF8) != 0)
				{
					customFieldMetadataMismatch |= CustomFieldMetadataMismatch.StorageTypeMismatch;
					psError.SendTraceTag(1647342193u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[RDS] During custom field metadata comparision we detected a custom field metadata mismatch that will prevent transfering custom field values. Custom field name = {0}. Custom field UID = {1}. Metadata differences: {2}", new object[3]
					{
						PIIUtility.FormatForPIIScrub(value5.CustomFieldName),
						value5.m_customFieldTypeGuid,
						((object)val).ToString()
					}));
				}
				continue;
			}
			if (!value5.m_fCustomFieldIsMultiValueEnabled)
			{
				string key = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
				{
					GetCPTableNameSubstringForCustomFieldParentType(value5),
					GetCPTableNameSubstringForCustomFieldDataType(value5)
				});
				string text = (string.IsNullOrEmpty(GetCPTableNameSubstringForSecondaryCustomFieldParentType(value5)) ? string.Empty : string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
				{
					GetCPTableNameSubstringForSecondaryCustomFieldParentType(value5),
					GetCPTableNameSubstringForCustomFieldDataType(value5)
				}));
				string value2 = "";
				string value3 = "";
				if (!dictionary.TryGetValue(key, out value2))
				{
					value2 = GetCPTable(dal, reportingMetadataDal, value5.m_parentEntityTypeGuid, GetCPTableTypeSubstringForCustomFieldDataType(value5));
					dictionary.Add(key, value2);
				}
				if (!string.IsNullOrEmpty(value3) && !dictionary.TryGetValue(text, out value3))
				{
					value3 = GetCPTable(dal, reportingMetadataDal, new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), GetCPTableTypeSubstringForCustomFieldDataType(value5));
					dictionary.Add(text, value3);
				}
				if (string.IsNullOrEmpty(value2) || (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(value3)))
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "[RDS] During custom field metadata comparision we detected a custom field that is not present on RDB due to maximum capacity reached . Custom field name = {0}. Custom field UID = {1}", new object[2] { value5.CustomFieldName, value5.m_customFieldTypeGuid });
					psError.SendTraceTag(3147727u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, text2);
					psError.AddGeneralErrorTag(3147728u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting Custom Field Value Transfer Failed", PSErrorID.ReportingCustomPoolTableCapacityExceeded, text2);
					if (psError is PSError)
					{
						(psError as PSError).SendEventTag(0u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingColumnPoolTableCapacityExceeded, text2);
					}
					continue;
				}
			}
			customFieldMetadataMismatch |= CustomFieldMetadataMismatch.NotFoundOnRDB;
			psError.SendTraceTag(1647342194u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[RDS] During custom field metadata comparision we detected a custom field that is present on published DB but not yet on RDB. Custom field name = {0}. Custom field UID = {1}", new object[2]
			{
				PIIUtility.FormatForPIIScrub(value5.CustomFieldName),
				value5.m_customFieldTypeGuid
			}));
		}
		foreach (CustomField value6 in customFieldMetadataOnRDB.Values)
		{
			if (!customFieldMetadataOnPubDB.TryGetValue(value6.m_customFieldTypeGuid, out var _))
			{
				customFieldMetadataMismatch |= CustomFieldMetadataMismatch.NotFoundOnPublishedDB;
				psError.SendTraceTag(1647342195u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[RDS] During custom field metadata comparision we detected a custom field that is no longer present on published . Custom field name = {0}. Custom field UID = {1}", new object[2]
				{
					PIIUtility.FormatForPIIScrub(value6.CustomFieldName),
					value6.m_customFieldTypeGuid
				}));
			}
		}
		return customFieldMetadataMismatch;
	}

	internal static string GetCPTableForCF(DAL dal, ReportingMetadataDal reportingMetadataDal, Guid parentEntityType, string columnPoolTableType)
	{
		try
		{
			return reportingMetadataDal.GetAvailableCPTable(parentEntityType, columnPoolTableType);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3147726u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to read the list of empty CP tables in the RDB with Exception: {0}", ex);
			throw;
		}
	}

	internal static string GetCPTableNameSubstringForCustomFieldParentType(CustomField customFieldInRDB)
	{
		string strA = customFieldInRDB.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture);
		if (string.Compare(strA, EntityCollection.Entities.ProjectEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Proj";
		}
		if (string.Compare(strA, EntityCollection.Entities.TaskEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Task";
		}
		if (string.Compare(strA, EntityCollection.Entities.AssignmentEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Assn";
		}
		if (string.Compare(strA, EntityCollection.Entities.ResourceEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Res";
		}
		if (string.Compare(strA, Microsoft.Office.Project.Server.Library.Reporting.TimesheetEntityUID.ToString(string.Empty, CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Timesheet";
		}
		throw new ArgumentException("GetEntityName called with an illegal entity type UID: {" + customFieldInRDB.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "}");
	}

	internal static string GetCPTableNameSubstringForCustomFieldDataType(CustomField customFieldInRDB)
	{
		_ = customFieldInRDB.m_lookupTableUID;
		if (customFieldInRDB.m_lookupTableUID != Guid.Empty)
		{
			return "Uid";
		}
		if (customFieldInRDB.m_customFieldDataType == CustomField.Type.TEXT)
		{
			return "Str";
		}
		return "Var";
	}

	internal static string GetCPTableNameSubstringForSecondaryCustomFieldParentType(CustomField customFieldInRDB)
	{
		string strA = customFieldInRDB.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture);
		if (string.Compare(strA, EntityCollection.Entities.ProjectEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "";
		}
		if (string.Compare(strA, EntityCollection.Entities.TaskEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Assn";
		}
		if (string.Compare(strA, EntityCollection.Entities.AssignmentEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "";
		}
		if (string.Compare(strA, EntityCollection.Entities.ResourceEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "Assn";
		}
		if (string.Compare(strA, Microsoft.Office.Project.Server.Library.Reporting.TimesheetEntityUID.ToString(string.Empty, CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "";
		}
		throw new ArgumentException("GetEntityName called with an illegal entity type UID: {" + customFieldInRDB.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "}");
	}

	internal static string GetCPTableTypeSubstringForCustomFieldDataType(CustomField customFieldInRDB)
	{
		_ = customFieldInRDB.m_lookupTableUID;
		if (customFieldInRDB.m_lookupTableUID != Guid.Empty)
		{
			return "UID";
		}
		if (customFieldInRDB.m_customFieldDataType == CustomField.Type.TEXT)
		{
			return "STRING";
		}
		return "VAR";
	}

	internal void GetJobListStatus(List<Guid> jobUidList)
	{
	}

	internal static string SchemaQualifiedRDBTableName(string tableName, IProjectServerSqlSessionProvider sessionProvider)
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0}].{1}", new object[2]
		{
			DataStoreEnum.ReportingStore.GetSchemaName(sessionProvider),
			tableName
		});
	}
}
