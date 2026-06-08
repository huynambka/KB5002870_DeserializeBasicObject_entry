using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PI.CBSCommon;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ProjectReportingUtils;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingMetadataDal : ReportingMetadataDalBase, ICBSStagingDBProvider
{
	private Lazy<IDictionary<Guid, CustomField>> _customFieldCache;

	internal ReportingMetadataDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingMetadataDal can only be created on Reporting Store. This is a request to create ReportingMetadataDal on " + store);
		}
		_customFieldCache = new Lazy<IDictionary<Guid, CustomField>>(() => GetAllCustomFieldsDataInternal());
	}

	internal void AddCustomField(CustomField customField)
	{
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			object objectValue = DBNull.Value;
			if (customField.m_lookupTableUID != Guid.Empty)
			{
				objectValue = customField.m_lookupTableUID;
			}
			object objectValue2 = DBNull.Value;
			if (customField.m_secondaryCustomFieldGuid != Guid.Empty)
			{
				objectValue2 = customField.m_secondaryCustomFieldGuid;
			}
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUID", customField.m_parentEntityTypeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customField.m_customFieldTypeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@SecondaryCustomFieldTypeUID", objectValue2, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldName", customField.m_strCustomFieldName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
			SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldType", customField.m_customFieldDataType, SqlDbType.Int, ParameterDirection.Input);
			SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", objectValue, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldHasWeights", customField.m_fCustomFieldHasWeights, SqlDbType.Bit, ParameterDirection.Input);
			SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@AssignmentRollDown", customField.m_fAssignmentRollDown, SqlDbType.Bit, ParameterDirection.Input);
			SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldIsMultiValueEnabled", customField.m_fCustomFieldIsMultiValueEnabled, SqlDbType.Bit, ParameterDirection.Input);
			SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@CreatedDate", customField.m_createdDate, SqlDbType.DateTime, ParameterDirection.Input);
			SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@ModificationDate", customField.m_modificationDate, SqlDbType.DateTime, ParameterDirection.Input);
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_AddCustomField", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11);
			switch (num)
			{
			case -1:
				throw new ReportException("Unable to add the custom field: '" + customField.m_strCustomFieldName + "'. MSP_Epm_AddCustomField was called with invalid arguments.");
			default:
				throw new ReportException("Unable to add the custom field: '" + customField.m_strCustomFieldName + "'. MSP_Epm_AddCustomField failed. Return code=" + num.ToString(CultureInfo.InvariantCulture));
			case 0:
				break;
			}
		}
		catch (SqlException ex)
		{
			foreach (SqlError error in ex.Errors)
			{
				if (string.Compare(error.Message, "CPMaxCapacityReached", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ULS.SendTraceTag(3147729u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "Unable to add Custom Field {0} Exception {1}", customField.m_customFieldTypeGuid, error);
					throw new ReportException("Unable to add the custom field: '" + customField.m_strCustomFieldName + "'.Max capacity reached in the Column Pool Tables. MSP_Epm_AddCustomField failed.", (Exception)ex);
				}
			}
			throw new ReportException("Unable to add the custom field: '" + customField.m_strCustomFieldName + "'. MSP_Epm_AddCustomField failed.", (Exception)ex);
		}
	}

	internal void AlterCustomFieldName(Guid customFieldUid, string strCustomFieldName, DateTime modificationDate)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldName", strCustomFieldName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
			SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ModificationDate", modificationDate, SqlDbType.DateTime, ParameterDirection.Input);
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_AlterCustomFieldName", sqlParameter, sqlParameter2, sqlParameter3);
			switch (num)
			{
			case -1:
				throw new ReportException("Unable to alter the name for the custom field: '" + strCustomFieldName + "'. MSP_Epm_AlterCustomFieldName was called with invalid arguments.");
			default:
				throw new ReportException("Unable to alter the name for the custom field: '" + strCustomFieldName + "'. MSP_Epm_AlterCustomFieldName failed. Return code=" + num.ToString(CultureInfo.InvariantCulture));
			case 0:
				break;
			}
		}
		catch (SqlException ex)
		{
			throw new ReportException("Unable to alter the name for the custom field: '" + strCustomFieldName + "'. MSP_Epm_AlterCustomFieldName failed. ", (Exception)ex);
		}
	}

	internal void AlterCustomFieldModificationDate(Guid customFieldUid, DateTime modificationDate)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ModificationDate", modificationDate, SqlDbType.DateTime, ParameterDirection.Input);
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_ChangeCustomFieldModificationDate", sqlParameter, sqlParameter2);
			if (num != 0)
			{
				throw new ReportException("Unable to change the rolldown setting for the custom field UID: '" + customFieldUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'. MSP_Epm_ChangeAssignmentRollDown failed. Return code=" + num.ToString(CultureInfo.InvariantCulture));
			}
		}
		catch (SqlException ex)
		{
			throw new ReportException("Unable to change the rolldown setting for the custom field UID: '" + customFieldUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'. MSP_Epm_ChangeAssignmentRollDown failed. ", (Exception)ex);
		}
	}

	internal void ChangeAssignmentRollDown(Guid customFieldUid, string strCustomFieldName, bool fAssignmentRollDown, DateTime modificationDate)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@AssignmentRollDown", fAssignmentRollDown, SqlDbType.Bit, ParameterDirection.Input);
			SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ModificationDate", modificationDate, SqlDbType.DateTime, ParameterDirection.Input);
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_ChangeAssignmentRollDown", sqlParameter, sqlParameter2, sqlParameter3);
			switch (num)
			{
			case -1:
				throw new ReportException("Unable to change the rolldown setting for the custom field: '" + strCustomFieldName + "'. MSP_Epm_ChangeAssignmentRollDown was called with invalid arguments.");
			default:
				throw new ReportException("Unable to change the rolldown setting for the custom field: '" + strCustomFieldName + "'. MSP_Epm_ChangeAssignmentRollDown failed. Return code=" + num.ToString(CultureInfo.InvariantCulture));
			case 0:
				break;
			}
		}
		catch (SqlException ex)
		{
			throw new ReportException("Unable to change the rolldown setting for the custom field: '" + strCustomFieldName + "'. MSP_Epm_ChangeAssignmentRollDown failed. ", (Exception)ex);
		}
	}

	internal void ChangeReportingOlapDatabaseSettings(Guid olapDatabaseUid, bool IsInactiveTasksEnabled)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsInactiveTasksEnabled", IsInactiveTasksEnabled, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_SetOlapDatabaseSettings", sqlParameter, sqlParameter2);
	}

	internal void ChangeAttributeCubeSettings(Guid attributeUID, Guid olapDatabaseUid, FieldsAssocSettingsDataSet fieldsOlapSettingsData)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AttributeTypeUID", attributeUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_ClearAttributeCubeSettings", sqlParameter2, sqlParameter);
		TransferDataTableUsingSproc(fieldsOlapSettingsData.FieldsAssocSettings, "MSP_Epm_SetAttributeCubeSettings");
	}

	internal void ChangeAttributeCubeDepartments(Guid attributeUID, Guid olapDatabaseUid, Guid CustomFieldPropUid, CubeDepartmentsAssocDataSet cubeDepartmentsSettingsData)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AttributeTypeUID", attributeUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldPropUid", CustomFieldPropUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_ClearAttributeCubeDepartments", sqlParameter, sqlParameter2, sqlParameter3);
		TransferDataTableUsingSproc(cubeDepartmentsSettingsData.DepartmentsAssocSettings, "MSP_Epm_SetAttributeCubeDepartments");
	}

	internal void RefreshOlapViews(Guid olapDatabaseUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_RefreshDynamicOlapViewsForDatabase", sqlParameter);
	}

	internal void CustomFieldAlterSwitchToMultiValue(Guid customFieldUid, string strCustomFieldName, DateTime modificationDate)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ModificationDate", modificationDate, SqlDbType.DateTime, ParameterDirection.Input);
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_AlterCustomFieldSwitchToMultiValue", sqlParameter, sqlParameter2);
			switch (num)
			{
			case -1:
				throw new ReportException("Unable to switch a custom field to multi-value: Custom Field name: '" + strCustomFieldName + "'. MSP_Epm_AlterCustomFieldSwitchToMultiValue was called with invalid arguments.");
			default:
				throw new ReportException("Unable to switch a custom field to multi-value: Custom Field name: '" + strCustomFieldName + "'. MSP_Epm_AlterCustomFieldSwitchToMultiValue failed. Return code=" + num.ToString(CultureInfo.InvariantCulture));
			case 0:
				break;
			}
		}
		catch (SqlException ex)
		{
			throw new ReportException("Unable to switch a custom field to multi-value: Custom Field name: '" + strCustomFieldName + "'. MSP_Epm_AlterCustomFieldSwitchToMultiValue failed.", (Exception)ex);
		}
	}

	internal void DeleteCustomField(Guid customFieldUid)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_DeleteCustomField", sqlParameter);
			switch (num)
			{
			case -1:
				throw new ReportException("Unable to delete the custom field with UID: '" + customFieldUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'. MSP_Epm_DeleteCustomField was called with invalid arguments.");
			default:
				throw new ReportException("Unable to delete the custom field with UID: '" + customFieldUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'. MSP_Epm_DeleteCustomField failed. Return code=" + num.ToString(CultureInfo.InvariantCulture));
			case 0:
				break;
			}
		}
		catch (SqlException ex)
		{
			throw new ReportException("Unable to delete the custom field with UID: '" + customFieldUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'. MSP_Epm_DeleteCustomField failed.", (Exception)ex);
		}
	}

	internal List<CustomField> GetAllCustomFieldsData()
	{
		return _customFieldCache.Value.Values.ToList();
	}

	private IDictionary<Guid, CustomField> GetAllCustomFieldsDataInternal()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		Dictionary<Guid, CustomField> dictionary = new Dictionary<Guid, CustomField>();
		using IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_Epm_GetAllCustomFieldsData");
		while (projectServerDataReader.Read())
		{
			CustomField.Type type = (CustomField.Type)projectServerDataReader.GetByte(4);
			Guid guid = DBUtils.GetGuid(projectServerDataReader, 9);
			bool flag = guid == Guid.Empty;
			Guid guid2 = projectServerDataReader.GetGuid(0);
			Guid guid3 = projectServerDataReader.GetGuid(1);
			dictionary.Add(guid3, new CustomField(guid2, guid3, DBUtils.GetGuid(projectServerDataReader, 2), DBUtils.GetString(projectServerDataReader, 3, fTrim: true), type, guid, projectServerDataReader.GetBoolean(6), projectServerDataReader.GetBoolean(7), projectServerDataReader.GetBoolean(8), projectServerDataReader.GetDateTime(17), projectServerDataReader.GetDateTime(18), flag, DBUtils.GetString(projectServerDataReader, 5, fTrim: true), DBUtils.GetString(projectServerDataReader, 10, fTrim: true), DBUtils.GetString(projectServerDataReader, 11, fTrim: true), DBUtils.GetString(projectServerDataReader, 12, fTrim: true), DBUtils.GetString(projectServerDataReader, 13, fTrim: true), DBUtils.GetString(projectServerDataReader, 14, fTrim: true), DBUtils.GetString(projectServerDataReader, 15, fTrim: true), DBUtils.GetString(projectServerDataReader, 16, fTrim: true), projectServerDataReader.GetBoolean(19)));
		}
		return dictionary;
	}

	internal Dictionary<Guid, CustomField> GetCustomFieldMetadataListFromRDB(List<Guid> transferedCustomFieldList)
	{
		Dictionary<Guid, CustomField> dictionary = new Dictionary<Guid, CustomField>();
		if (transferedCustomFieldList.Count > 0)
		{
			ReportingCustomFieldMetadataDataSet allCustomFieldMetadata = GetAllCustomFieldMetadata();
			foreach (Guid transferedCustomField in transferedCustomFieldList)
			{
				ReportingCustomFieldMetadataDataSet.CustomFieldMetadataRow customFieldMetadataRow = allCustomFieldMetadata.CustomFieldMetadata.FindByCustomFieldTypeUID(transferedCustomField);
				if (customFieldMetadataRow != null)
				{
					CustomField reportingCustomField = GetReportingCustomField(customFieldMetadataRow);
					dictionary.Add(transferedCustomField, reportingCustomField);
				}
			}
		}
		return dictionary;
	}

	internal CustomField GetCustomField(Guid customFieldTypeUid)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		if (ReportingProjectDal.IsFastReportingPublishEnabled())
		{
			try
			{
				return _customFieldCache.Value[customFieldTypeUid];
			}
			catch (KeyNotFoundException)
			{
				return null;
			}
		}
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		CustomField result = null;
		using (IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_Epm_GetCustomFieldData", sqlParameter))
		{
			if (projectServerDataReader.Read())
			{
				CustomField.Type type = (CustomField.Type)projectServerDataReader.GetByte(4);
				Guid guid = DBUtils.GetGuid(projectServerDataReader, 9);
				bool flag = guid == Guid.Empty;
				result = new CustomField(projectServerDataReader.GetGuid(0), customFieldTypeUid, DBUtils.GetGuid(projectServerDataReader, 2), DBUtils.GetString(projectServerDataReader, 3, fTrim: true), type, guid, projectServerDataReader.GetBoolean(6), projectServerDataReader.GetBoolean(7), projectServerDataReader.GetBoolean(8), projectServerDataReader.GetDateTime(17), projectServerDataReader.GetDateTime(18), flag, DBUtils.GetString(projectServerDataReader, 5, fTrim: true), DBUtils.GetString(projectServerDataReader, 10, fTrim: true), DBUtils.GetString(projectServerDataReader, 11, fTrim: true), DBUtils.GetString(projectServerDataReader, 12, fTrim: true), DBUtils.GetString(projectServerDataReader, 13, fTrim: true), DBUtils.GetString(projectServerDataReader, 14, fTrim: true), DBUtils.GetString(projectServerDataReader, 15, fTrim: true), DBUtils.GetString(projectServerDataReader, 16, fTrim: true), projectServerDataReader.GetBoolean(19));
			}
		}
		return result;
	}

	public List<ICustomField> GetCustomFieldsWithMeasureRole(Guid olapDatabaseUid)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		List<ICustomField> list = new List<ICustomField>();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using (IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_Epm_GetCustomFieldsWithMeasureRoleData", sqlParameter))
		{
			while (projectServerDataReader.Read())
			{
				CustomField.Type type = (CustomField.Type)projectServerDataReader.GetByte(4);
				Guid guid = DBUtils.GetGuid(projectServerDataReader, 9);
				bool flag = guid == Guid.Empty;
				list.Add((ICustomField)new CustomField(projectServerDataReader.GetGuid(0), projectServerDataReader.GetGuid(1), DBUtils.GetGuid(projectServerDataReader, 2), DBUtils.GetString(projectServerDataReader, 3, fTrim: true), type, guid, projectServerDataReader.GetBoolean(6), projectServerDataReader.GetBoolean(7), projectServerDataReader.GetBoolean(8), projectServerDataReader.GetDateTime(17), projectServerDataReader.GetDateTime(18), flag, DBUtils.GetString(projectServerDataReader, 5, fTrim: true), DBUtils.GetString(projectServerDataReader, 10, fTrim: true), DBUtils.GetString(projectServerDataReader, 11, fTrim: true), DBUtils.GetString(projectServerDataReader, 12, fTrim: true), DBUtils.GetString(projectServerDataReader, 13, fTrim: true), DBUtils.GetString(projectServerDataReader, 14, fTrim: true), DBUtils.GetString(projectServerDataReader, 15, fTrim: true), DBUtils.GetString(projectServerDataReader, 16, fTrim: true), projectServerDataReader.GetBoolean(19)));
			}
		}
		foreach (CustomField item in list)
		{
			CustomField customField = item;
			GetCustomFieldRole(customField, olapDatabaseUid);
		}
		return list;
	}

	public List<ICustomField> GetCustomFieldsWithDimensionRole(Guid olapDatabaseUid)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		List<ICustomField> list = new List<ICustomField>();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using (IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_Epm_GetCustomFieldsWithDimensionRoleData", sqlParameter))
		{
			while (projectServerDataReader.Read())
			{
				CustomField.Type type = (CustomField.Type)projectServerDataReader.GetByte(4);
				Guid guid = DBUtils.GetGuid(projectServerDataReader, 9);
				bool flag = guid == Guid.Empty;
				list.Add((ICustomField)new CustomField(projectServerDataReader.GetGuid(0), projectServerDataReader.GetGuid(1), DBUtils.GetGuid(projectServerDataReader, 2), DBUtils.GetString(projectServerDataReader, 3, fTrim: true), type, guid, projectServerDataReader.GetBoolean(6), projectServerDataReader.GetBoolean(7), projectServerDataReader.GetBoolean(8), projectServerDataReader.GetDateTime(17), projectServerDataReader.GetDateTime(18), flag, DBUtils.GetString(projectServerDataReader, 5, fTrim: true), DBUtils.GetString(projectServerDataReader, 10, fTrim: true), DBUtils.GetString(projectServerDataReader, 11, fTrim: true), DBUtils.GetString(projectServerDataReader, 12, fTrim: true), DBUtils.GetString(projectServerDataReader, 13, fTrim: true), DBUtils.GetString(projectServerDataReader, 14, fTrim: true), DBUtils.GetString(projectServerDataReader, 15, fTrim: true), DBUtils.GetString(projectServerDataReader, 16, fTrim: true), projectServerDataReader.GetBoolean(19)));
			}
		}
		foreach (CustomField item in list)
		{
			CustomField customField = item;
			GetCustomFieldRole(customField, olapDatabaseUid);
		}
		return list;
	}

	private void GetCustomFieldRole(CustomField customField, Guid olapDatabaseUid)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet = _dal.CubeAdmin.ReadOlapFieldsSettingsForAttribute(customField.m_customFieldTypeGuid, olapDatabaseUid);
		foreach (FieldsAssocSettingsDataSet.FieldsAssocSettingsRow fieldsAssocSetting in fieldsAssocSettingsDataSet.FieldsAssocSettings)
		{
			customField.AddOlapRole(new OlapRoleInfo(olapDatabaseUid, fieldsAssocSetting.OLAP_ENTITY_OWNER, (AttributeOlapRole)fieldsAssocSetting.OLAP_ROLE));
		}
	}

	public List<IIntrinsicAttribute> GetIntrinsicAttributes(Guid olapDatabaseUid, RdbTable rdbTable, IntrinsicAttributeOlapRole selectedOlapRole)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected I4, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected I4, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		List<IIntrinsicAttribute> list = new List<IIntrinsicAttribute>();
		IProjectServerDataReader projectServerDataReader = null;
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SelectedOlapRole", (int)selectedOlapRole, SqlDbType.Int, ParameterDirection.Input);
			if ((int)rdbTable == 0)
			{
				projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_Epm_GetAllIntrinsicAttributes", sqlParameter);
			}
			else
			{
				SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
				SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RdbTable", (int)rdbTable, SqlDbType.Int, ParameterDirection.Input);
				projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_Epm_GetActualIntrinsicAttributes", sqlParameter2, sqlParameter, sqlParameter3);
			}
			while (projectServerDataReader.Read())
			{
				PSDataType pSDataType = (PSDataType)projectServerDataReader.GetByte(4);
				PSGroupingTypeId @int = (PSGroupingTypeId)projectServerDataReader.GetInt32(16);
				IntrinsicAttributeOlapRole val = (IntrinsicAttributeOlapRole)projectServerDataReader.GetInt32(11);
				int int2 = projectServerDataReader.GetInt32(13);
				list.Add((IIntrinsicAttribute)new IntrinsicAttribute(projectServerDataReader.GetGuid(1), projectServerDataReader.GetGuid(0), DBUtils.GetString(projectServerDataReader, 2, fTrim: true), projectServerDataReader.GetBoolean(3), pSDataType, DBUtils.GetString(projectServerDataReader, 5, fTrim: true), DBUtils.GetGuid(projectServerDataReader, 6), DBUtils.GetString(projectServerDataReader, 7, fTrim: true), DBUtils.GetString(projectServerDataReader, 8, fTrim: true), DBUtils.GetString(projectServerDataReader, 9, fTrim: true), DBUtils.GetString(projectServerDataReader, 10, fTrim: true), val, projectServerDataReader.GetBoolean(12), int2, DBUtils.GetString(projectServerDataReader, 14, fTrim: true), projectServerDataReader.GetInt32(15), @int));
			}
			return list;
		}
		finally
		{
			projectServerDataReader?.Close();
		}
	}

	internal bool CustomFieldExists(Guid customFieldTypeUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsKnownCustomField", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_IsAKnownCustomField", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	internal Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus GetRefreshStatus(Guid adminItemUid, out DateTime startDate, out DateTime endDate)
	{
		startDate = DateTime.MaxValue;
		endDate = DateTime.MinValue;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AdminItemTypeUID", adminItemUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RefreshStatus", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@StartDate", SqlDbType.DateTime, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@EndDate", SqlDbType.DateTime, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_GetRefreshStatus", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus refreshJobStatus = (Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus)sqlParameter2.Value;
		if (refreshJobStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.NeverStarted)
		{
			startDate = (DateTime)sqlParameter3.Value;
		}
		if (refreshJobStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.NeverStarted && refreshJobStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.InProgress)
		{
			endDate = (DateTime)sqlParameter4.Value;
		}
		return refreshJobStatus;
	}

	internal Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus GetEpmRefreshStatus(out DateTime startDate, out DateTime endDate)
	{
		return GetRefreshStatus(Microsoft.Office.Project.Server.Library.Reporting.AdminItem.RefreshEpmUID, out startDate, out endDate);
	}

	internal Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus GetTimesheetRefreshStatus(out DateTime startDate, out DateTime endDate)
	{
		return GetRefreshStatus(Microsoft.Office.Project.Server.Library.Reporting.AdminItem.RefreshTimesheetUID, out startDate, out endDate);
	}

	internal Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus GetWssRefreshStatus(out DateTime startDate, out DateTime endDate)
	{
		return GetRefreshStatus(Microsoft.Office.Project.Server.Library.Reporting.AdminItem.RefreshWssUID, out startDate, out endDate);
	}

	internal void DeleteAllRDBData()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int num = ExecuteStoredProcedureReturnVal("MSP_RDB_DeleteAllData");
			if (num != 0)
			{
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Unable to delete RDB data. MSP_RDB_DeleteAllData failed with the result: {0}", new object[1] { num }));
			}
		}
		catch (Exception ex)
		{
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Unable to delete RDB data. MSP_RDB_DeleteAllData failed with the error: {0}", new object[1] { ex.Message }), ex);
		}
	}

	internal void DeleteAllEpmData()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_DeleteAllData");
			if (num != 0)
			{
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Unable to delete RDB-Epm data. MSP_Epm_DeleteAllData failed with the result: {0}", new object[1] { num }));
			}
		}
		catch (Exception ex)
		{
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Unable to delete RDB-Epm data. MSP_Epm_DeleteAllData failed with the error: {0}", new object[1] { ex.Message }), ex);
		}
	}

	internal void DeleteAllWssData()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int num = ExecuteStoredProcedureReturnVal("MSP_WSS_DeleteAllData");
			if (num != 0)
			{
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Unable to delete RDB-Wss data. MSP_WSS_DeleteAllData failed with the result: {0}", new object[1] { num }));
			}
		}
		catch (Exception ex)
		{
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Unable to delete RDB-Wss data. MSP_WSS_DeleteAllData failed with the error: {0}", new object[1] { ex.Message }), ex);
		}
	}

	internal void DeleteAllTimesheetData()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int num = ExecuteStoredProcedureReturnVal("MSP_TS_DeleteAllData");
			if (num != 0)
			{
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Unable to delete RDB-Timesheet data. MSP_TS_DeleteAllData failed with the result: {0}", new object[1] { num }));
			}
		}
		catch (Exception ex)
		{
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Unable to delete RDB-Timesheet data. MSP_TS_DeleteAllData failed with the error: {0}", new object[1] { ex.Message }), ex);
		}
	}

	internal void AddLookupTable(LookupTableDescription lookupTableDescription)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableDescription.m_lookupTableUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableName", lookupTableDescription.m_strLookupTableName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
			SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@HasNoHierarchy", lookupTableDescription.m_fHasNoHierarchy, SqlDbType.Bit, ParameterDirection.Input);
			SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MemberType", (int)lookupTableDescription.m_memberType, SqlDbType.Int, ParameterDirection.Input);
			SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@ViewName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_AddLookupTable", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
			switch (num)
			{
			case -1:
				throw new ReportException("Unable to create the lookup table '" + lookupTableDescription.m_strLookupTableName + "'. MSP_Epm_AddLookupTable was called with invalid arguments.");
			default:
				throw new ReportException("Unable to create the lookup table '" + lookupTableDescription.m_strLookupTableName + "'. MSP_Epm_AddLookupTable failed. Return code=" + num.ToString(CultureInfo.InvariantCulture));
			case 0:
				break;
			}
		}
		catch (Exception ex)
		{
			throw new ReportException("Unable to create the lookup table '" + lookupTableDescription.m_strLookupTableName + "'. MSP_Epm_AddLookupTable failed.", ex);
		}
	}

	internal void AlterLookupTable(LookupTableDescription lookupTableDescription)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableDescription.m_lookupTableUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableName", lookupTableDescription.m_strLookupTableName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
			SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@HasNoHierarchy", lookupTableDescription.m_fHasNoHierarchy, SqlDbType.Bit, ParameterDirection.Input);
			SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MemberType", (int)lookupTableDescription.m_memberType, SqlDbType.Int, ParameterDirection.Input);
			SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@ViewName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_AlterLookupTable", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
			switch (num)
			{
			case -1:
				throw new ReportException("Unable to alter the lookup table '" + lookupTableDescription.m_strLookupTableName + "'. MSP_Epm_AlterLookupTable was called with invalid arguments.");
			default:
				throw new ReportException("Unable to alter the lookup table '" + lookupTableDescription.m_strLookupTableName + "'. MSP_Epm_AlterLookupTable failed. Return code=" + num.ToString(CultureInfo.InvariantCulture));
			case 0:
				break;
			}
		}
		catch (Exception ex)
		{
			throw new ReportException("Unable to alter the lookup table '" + lookupTableDescription.m_strLookupTableName + "'. MSP_Epm_AlterLookupTable failed.", ex);
		}
	}

	internal void DeleteLookupTable(LookupTableDescription lookupTableDescription)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableDescription.m_lookupTableUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			int num = ExecuteStoredProcedureReturnVal("MSP_Epm_DeleteLookupTable", sqlParameter);
			if (num != 0)
			{
				throw new ReportException("Unable to delete the lookup table " + lookupTableDescription.m_strLookupTableName);
			}
			switch (num)
			{
			case -1:
				throw new ReportException("Unable to delete the lookup table '" + lookupTableDescription.m_strLookupTableName + "'. MSP_Epm_DeleteLookupTable was called with invalid arguments.");
			default:
				throw new ReportException("Unable to delete the lookup table '" + lookupTableDescription.m_strLookupTableName + "'. MSP_Epm_DeleteLookupTable failed. Return code=" + num.ToString(CultureInfo.InvariantCulture));
			case 0:
				break;
			}
		}
		catch (Exception ex)
		{
			throw new ReportException("Unable to delete the lookup table '" + lookupTableDescription.m_strLookupTableName + "'. MSP_Epm_DeleteLookupTable failed", ex);
		}
	}

	internal bool LookupTableExists(Guid lookupTableUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsKnownLookupTable", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_IsAKnownLookupTable", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	internal LookupTableDescription GetLookupTable(Guid lookupTableUid)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using (IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_Epm_GetLookupTable", sqlParameter))
		{
			if (projectServerDataReader.Read())
			{
				return new LookupTableDescription(lookupTableUid, DBUtils.GetString(projectServerDataReader, 0, fTrim: true), DBUtils.GetBool(projectServerDataReader, 1, defaultValue: true), (RDBLookupTableMemberType)projectServerDataReader.GetByte(3), DBUtils.GetString(projectServerDataReader, 2, fTrim: true));
			}
		}
		return null;
	}

	public void GetDateTimeRange(out DateTime dtStartRange, out DateTime dtEndRange)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		dtStartRange = DateTime.MinValue;
		dtEndRange = DateTime.MaxValue;
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@StartTimeRange", SqlDbType.DateTime, ParameterDirection.Output);
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@EndTimeRange", 0, SqlDbType.DateTime, ParameterDirection.Output);
			ExecuteStoredProcedureNoResult("MSP_CBS_GetRDBDateTimeRange", sqlParameter, sqlParameter2);
			dtStartRange = (DateTime)sqlParameter.Value;
			dtEndRange = (DateTime)sqlParameter2.Value;
		}
		catch (Exception ex)
		{
			throw new ReportException("Failed to determine the time range maintained on reporting database. MSP_Epm_GetRDBDateTimeRange failed", ex);
		}
	}

	public void GetAssignmentCustomFieldSuffix(out string assignmentTaskSuffix, out string assignmentResourceSuffix)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AssignmentTaskSuffix", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@AssignmentResourceSuffix", 0, SqlDbType.NVarChar, 255, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CBS_GetAssignmentCustomFieldSuffix", sqlParameter, sqlParameter2);
		assignmentTaskSuffix = (string)sqlParameter.Value;
		assignmentResourceSuffix = (string)sqlParameter2.Value;
	}

	public void GetTimesheetCustomFieldSuffix(out string taskSuffix, out string resourceSuffix, out string assignmentTaskSuffix, out string assignmentResourceSuffix)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TaskSuffix", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceSuffix", 0, SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@AssignmentTaskSuffix", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@AssignmentResourceSuffix", 0, SqlDbType.NVarChar, 255, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetTimesheetCustomFieldSuffix", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		taskSuffix = (string)sqlParameter.Value;
		resourceSuffix = (string)sqlParameter2.Value;
		assignmentTaskSuffix = (string)sqlParameter3.Value;
		assignmentResourceSuffix = (string)sqlParameter4.Value;
	}

	public bool IsTableEmpty(string tableName)
	{
		string sqlCommandString = string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM [{0}].[{1}]) SELECT 0 ELSE SELECT 1", new object[2]
		{
			_store.GetSchemaName(_dal),
			tableName
		});
		using SqlCommand sqlCommand = CreateSqlCommand(sqlCommandString);
		return (int)ExecuteCommandScalar(sqlCommand) == 1;
	}

	internal string RefreshEntityUserView(Guid entityTypeGuid, out bool viewWasTruncated)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUID", entityTypeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsTimephased", 0, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@UserViewName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		viewWasTruncated = false;
		int num = ExecuteStoredProcedureReturnVal("MSP_GenerateUserView", sqlParameter, sqlParameter2, sqlParameter3);
		switch (num)
		{
		case -1:
			throw new ReportException(string.Concat("Unable to regenerate the non time-phased user view for entity type '", entityTypeGuid, "'. MSP_GenerateUserView was called with invalid arguments."));
		case -2:
			viewWasTruncated = true;
			break;
		default:
			throw new ReportException(string.Concat("Unable to regenerate the non time-phased user view for entity type '", entityTypeGuid, "'. MSP_GenerateUserView failed. Return code=", num.ToString(CultureInfo.InvariantCulture)));
		case 0:
			break;
		}
		return sqlParameter3.Value.ToString();
	}

	internal static CustomField GetReportingCustomField(ReportingCustomFieldMetadataDataSet.CustomFieldMetadataRow customFieldMetadataRow)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		return new CustomField(customFieldMetadataRow.ParentEntityTypeGuid, customFieldMetadataRow.CustomFieldTypeUID, customFieldMetadataRow.IsSecondaryCustomFieldTypeUIDNull() ? Guid.Empty : customFieldMetadataRow.SecondaryCustomFieldTypeUID, customFieldMetadataRow.CustomFieldName, (CustomField.Type)customFieldMetadataRow.CustomFieldType, customFieldMetadataRow.IsLookupTableUIDNull() ? Guid.Empty : customFieldMetadataRow.LookupTableUID, customFieldMetadataRow.IsMultiValueEnabled, customFieldMetadataRow.HasWeights, customFieldMetadataRow.AssignmentRollDown, customFieldMetadataRow.CreatedDate, customFieldMetadataRow.ModificationDate, customFieldMetadataRow.IsLookupTableUIDNull());
	}

	internal static ReportingCustomFieldMetadataDataSet GetCustomFieldDataSet(CustomField customField)
	{
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		ReportingCustomFieldMetadataDataSet.CustomFieldMetadataRow customFieldMetadataRow = reportingCustomFieldMetadataDataSet.CustomFieldMetadata.NewCustomFieldMetadataRow();
		customFieldMetadataRow.CustomFieldTypeUID = customField.m_customFieldTypeGuid;
		customFieldMetadataRow.SecondaryCustomFieldTypeUID = customField.m_secondaryCustomFieldGuid;
		customFieldMetadataRow.ParentEntityTypeGuid = customField.m_parentEntityTypeGuid;
		customFieldMetadataRow.CustomFieldName = customField.CustomFieldName;
		customFieldMetadataRow.CustomFieldType = (byte)customField.m_customFieldDataType;
		customFieldMetadataRow.LookupTableUID = customField.m_lookupTableUID;
		customFieldMetadataRow.IsMultiValueEnabled = customField.m_fCustomFieldIsMultiValueEnabled;
		customFieldMetadataRow.HasWeights = customField.m_fCustomFieldHasWeights;
		customFieldMetadataRow.AssignmentRollDown = customField.m_fAssignmentRollDown;
		customFieldMetadataRow.CreatedDate = customField.m_createdDate;
		customFieldMetadataRow.ModificationDate = customField.m_modificationDate;
		reportingCustomFieldMetadataDataSet.CustomFieldMetadata.AddCustomFieldMetadataRow(customFieldMetadataRow);
		return reportingCustomFieldMetadataDataSet;
	}

	internal static void BuildCustomFieldListInvolvedInDataTransfer(DataSet customFieldValues, List<Guid> transferedCustomFieldList)
	{
		int count = customFieldValues.Tables[0].Rows.Count;
		Guid guid = Guid.Empty;
		for (int i = 0; i < count; i++)
		{
			Guid guid2 = (Guid)customFieldValues.Tables[0].Rows[i][2];
			if (guid2 != guid)
			{
				guid = guid2;
				if (!transferedCustomFieldList.Contains(guid2))
				{
					transferedCustomFieldList.Add(guid2);
				}
			}
		}
	}

	internal CBS_CFNames ValidateCustomFieldNameAsOlapMeasure(Guid customFieldTypeUid, Guid parentEntityTypeGuid, Guid primaryEntityTypeUID, string customFieldName)
	{
		CBS_CFNames cBS_CFNames = CBS_CFNames.None;
		bool flag = true;
		if (parentEntityTypeGuid == new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId))
		{
			flag = false;
		}
		string text = customFieldName;
		if (!flag)
		{
			text = GetSecondaryCustomFieldRdbName(primaryEntityTypeUID, customFieldName);
		}
		if (IntrinsicAttributeExists(parentEntityTypeGuid, isTimephased: false, text))
		{
			cBS_CFNames |= CBS_CFNames.IntrinsicAttributeCollision;
		}
		OlapCubeType cubeTypeForEntity = GetCubeTypeForEntity(parentEntityTypeGuid, isTimephased: false);
		if (_dal.Operational.CubeAdmin.CalculatedMeasureExists(cubeTypeForEntity, text))
		{
			cBS_CFNames |= CBS_CFNames.CustomMeasureCollision;
		}
		if (text.Length > 65)
		{
			cBS_CFNames |= CBS_CFNames.TooLong;
		}
		if (!CubeAdmin.IsValidOlapNameForMeasure(text))
		{
			cBS_CFNames |= CBS_CFNames.InvalidOlapName;
		}
		return cBS_CFNames;
	}

	internal static bool ValidateCustomFieldSettingsAsOlapMeasure(Guid customFieldTypeUid, Guid parentEntityTypeGuid, Guid primaryEntityTypeUID, CustomField.SummaryRollup cfRollup)
	{
		if (parentEntityTypeGuid == new Guid(EntityCollection.Entities.TaskEntity.UniqueId) && cfRollup != CustomField.SummaryRollup.Sum)
		{
			return false;
		}
		return true;
	}

	internal CBS_CFNames ValidateCustomFieldNameAsOlapDimension(Guid customFieldTypeUid, Guid parentEntityTypeGuid, Guid primaryEntityTypeUID, string customFieldName)
	{
		CBS_CFNames cBS_CFNames = CBS_CFNames.None;
		bool flag = true;
		if (parentEntityTypeGuid == new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId))
		{
			flag = false;
		}
		string text = customFieldName;
		if (!flag)
		{
			text = GetSecondaryCustomFieldRdbName(primaryEntityTypeUID, customFieldName);
		}
		string olapDimensionName = _dal.Operational.CubeAdmin.GetOlapDimensionName(parentEntityTypeGuid, text);
		if (IntrinsicAttributeExists(parentEntityTypeGuid, isTimephased: false, text))
		{
			cBS_CFNames |= CBS_CFNames.IntrinsicAttributeCollision;
		}
		if (OlapDatabaseDescription.IntrinsicDimensionExists(olapDimensionName))
		{
			cBS_CFNames |= CBS_CFNames.IntrinsicDimensionCollision;
		}
		if (olapDimensionName.Length > 65)
		{
			cBS_CFNames |= CBS_CFNames.TooLong;
		}
		if (!CubeAdmin.IsValidOlapNameForDimension(olapDimensionName))
		{
			cBS_CFNames |= CBS_CFNames.InvalidOlapName;
		}
		return cBS_CFNames;
	}

	internal static bool ValidateCustomFieldSettingsAsOlapDimension(Guid customFieldTypeUid, Guid parentEntityTypeGuid, Guid primaryEntityTypeUID, CustomField.SummaryRollup cfRollup, int cfMaxValues)
	{
		if (parentEntityTypeGuid == new Guid(EntityCollection.Entities.TaskEntity.UniqueId) && cfRollup != CustomField.SummaryRollup.None)
		{
			return false;
		}
		if (cfMaxValues > 1)
		{
			return false;
		}
		return true;
	}

	internal string GetSecondaryCustomFieldRdbName(Guid primaryEntityTypeUID, string customFieldName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PrimaryEntityTypeUID", primaryEntityTypeUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@OldCustomFieldName", customFieldName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@NewCustomFieldName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetSecondaryCustomFieldRdbName", sqlParameter, sqlParameter2, sqlParameter3);
		return (string)sqlParameter3.Value;
	}

	internal DataSet GetSecondaryCustomFieldRdbNameSuffixes(string primaryEntityTypeUidCsv)
	{
		return ExecuteStoredProcedureDataSet("MSP_Epm_GetSecondaryCustomFieldRdbNameSuffixes", DAL.SubDal.CreateStoredProcedureParameter("@PrimaryEntityTypeUidCsv", primaryEntityTypeUidCsv, SqlDbType.VarChar, -1, ParameterDirection.Input));
	}

	private bool IntrinsicAttributeExists(Guid parentEntityTypeGuid, bool isTimephased, string attributeName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ParentEntityTypeGuid", parentEntityTypeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsTimephased", isTimephased, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@AttributeName", attributeName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@IntrinsicAttributeExists", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_IntrinsicAttributeExists", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return (bool)sqlParameter4.Value;
	}

	private static OlapCubeType GetCubeTypeForEntity(Guid entityTypeUid, bool isTimephased)
	{
		string text = entityTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture);
		if (text.Equals(EntityCollection.Entities.ProjectEntity.UniqueId, StringComparison.OrdinalIgnoreCase) && !isTimephased)
		{
			return OlapCubeType.ProjectNonTimephasedCube;
		}
		if (text.Equals(EntityCollection.Entities.TaskEntity.UniqueId, StringComparison.OrdinalIgnoreCase) && !isTimephased)
		{
			return OlapCubeType.TaskNonTimephasedCube;
		}
		if (text.Equals(EntityCollection.Entities.AssignmentEntity.UniqueId, StringComparison.OrdinalIgnoreCase) && !isTimephased)
		{
			return OlapCubeType.AssignmentNonTimephasedCube;
		}
		if (text.Equals(EntityCollection.Entities.AssignmentEntity.UniqueId, StringComparison.OrdinalIgnoreCase) && isTimephased)
		{
			return OlapCubeType.AssignmentTimephasedCube;
		}
		if (text.Equals(EntityCollection.Entities.ResourceEntity.UniqueId, StringComparison.OrdinalIgnoreCase) && !isTimephased)
		{
			return OlapCubeType.ResourceNonTimephasedCube;
		}
		if (text.Equals(EntityCollection.Entities.ResourceEntity.UniqueId, StringComparison.OrdinalIgnoreCase) && isTimephased)
		{
			return OlapCubeType.ResourceTimephasedCube;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "GetEntityName called with illegal arguments. Entity type UID: '{0}'. Is timephased: {1}", new object[2]
		{
			entityTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture),
			isTimephased
		}));
	}

	public void DeleteDynamicOlapViews(Guid olapDatabaseGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_RemoveDynamicOlapViewsForDatabase", sqlParameter);
	}

	public void DeleteAssociationOlapSettings(Guid olapDatabaseGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_ClearAllAttributesCubeDepartments", sqlParameter);
	}

	public void DeleteOlapDatabaseSettings(Guid olapDatabaseGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUID", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_ClearAllOlapDatabaseSettings", sqlParameter);
	}

	internal void SetTimesheetCustomFieldMetadata(ReportingTimesheetCustomFieldMetadataDataSet.CustomFieldMetadataRow timesheetCustomFieldRow, out Guid timesheetCustomFieldTypeUid, out bool timesheetCustomFieldAlreadyExists)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PrimaryCustomFieldTypeUID", timesheetCustomFieldRow.CustomFieldTypeUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetCustomFieldTypeUID", PSUtility.NewSequentialUid(), SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetCustomFieldOrigin", timesheetCustomFieldRow.TimesheetCustomFieldOrigin, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@TSSnapshot_CustomFieldName", timesheetCustomFieldRow.CustomFieldName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@TSSnapshot_CustomFieldType", timesheetCustomFieldRow.CustomFieldType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@TSSnapshot_AttributeIsMultiValueEnabled", timesheetCustomFieldRow.IsMultiValueEnabled, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@TSSnapshot_LookupTableUID", timesheetCustomFieldRow.LookupTableUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@TSSnapshot_CreatedDate", timesheetCustomFieldRow.CreatedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@TSSnapshot_ModificationDate", timesheetCustomFieldRow.ModificationDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetCustomFieldAlreadyExists", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_SetTimesheetCustomFieldMetadata", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10);
		timesheetCustomFieldAlreadyExists = (bool)sqlParameter10.Value;
		timesheetCustomFieldTypeUid = (Guid)sqlParameter2.Value;
	}

	internal List<Guid> GetRelatedCustomFieldList(Guid customFieldTypeUid)
	{
		List<Guid> list = new List<Guid>();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_Epm_GetAllRelatedCustomFields", sqlParameter);
		while (projectServerDataReader.Read())
		{
			list.Add(projectServerDataReader.GetGuid(0));
		}
		return list;
	}

	internal Guid GetSecondaryCustomFieldUid(Guid customFieldTypeUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@SecondaryCustomFieldUID", null, SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetSecondaryCustomFieldUid", sqlParameter, sqlParameter2);
		if (sqlParameter2.Value == DBNull.Value)
		{
			return Guid.Empty;
		}
		return (Guid)sqlParameter2.Value;
	}

	internal List<string> GetAvailableColumnPoolTableList()
	{
		List<string> list = new List<string>();
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId), "STRING"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId), "UID"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId), "VAR"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.TaskEntity.UniqueId), "STRING"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.TaskEntity.UniqueId), "UID"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.TaskEntity.UniqueId), "VAR"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), "STRING"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), "UID"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), "VAR"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), "STRING"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), "UID"));
		list.Add(GetAvailableCPTable(new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), "VAR"));
		return list;
	}

	public Dictionary<Guid, string[]> GetCustomFieldColumnNames()
	{
		Dictionary<Guid, string[]> dictionary = new Dictionary<Guid, string[]>();
		using IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_Epm_GetCustomFieldNamesInViews");
		while (projectServerDataReader.Read())
		{
			Guid guid = projectServerDataReader.GetGuid(0);
			string text = projectServerDataReader.GetString(1);
			dictionary.Add(guid, new string[2] { text, text });
		}
		return dictionary;
	}
}
