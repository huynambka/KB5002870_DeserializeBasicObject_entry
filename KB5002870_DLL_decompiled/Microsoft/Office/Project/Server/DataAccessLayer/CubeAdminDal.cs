using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Project.PI.CBSCommon;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class CubeAdminDal : CubeAdminDalBase
{
	private static readonly TableInfo _CalculatedMembersTableInfo = new TableInfo("MSP_WEB_ADMIN_CUBE_CALCULATEDMEMBERS", new string[5] { "MD_CalMember_UID", "MD_CubeID", "MemberName", "MemberDefinition", "IsEnabled" }, new string[1] { "MD_CalMember_UID" });

	private CBSResource m_cbsResource;

	internal CubeAdminDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		m_cbsResource = new CBSResource(dal.Context.DefaultLCID);
	}

	public void WriteCalculatedMembers(Guid olapDatabaseGuid, CubeSettingsDataSet calculatedMembersDataset)
	{
		DataTable dataTable = calculatedMembersDataset.Tables["CalculatedMembers"];
		int num = -1;
		foreach (DataColumn column in dataTable.Columns)
		{
			switch (num)
			{
			case -1:
				column.ColumnName = _CalculatedMembersTableInfo.KeyColumnNames[0];
				num++;
				continue;
			case 0:
				column.ColumnName = _CalculatedMembersTableInfo.ColumnNames[0];
				num++;
				continue;
			}
			break;
		}
		foreach (DataRow row in calculatedMembersDataset.Tables["CalculatedMembers"].Rows)
		{
			switch (row.RowState)
			{
			case DataRowState.Added:
			{
				int num3 = 0;
				Guid guid = (Guid)row[0];
				if (guid == default(Guid))
				{
					throw new Exception("You need to use non-0 guid for measureUID when updating calculated members");
				}
				if (ExecuteStoredProcedureReturnVal("MSP_WEB_SP_QRY_CUBEADMIN_InsertCalculatedMember", DAL.SubDal.CreateStoredProcedureParameter("@DatabaseUID", olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture), DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MeasureUID", ((Guid)row[0]).ToString(string.Empty, CultureInfo.InvariantCulture), DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CubeID", (int)row[1], DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MemberName", (string)row[2], DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MemberDefinition", (string)row[3], DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@InCube", (bool)row[4], DbType.Boolean, ParameterDirection.Input)) != 0)
				{
					throw new Exception("MSP_WEB_SP_QRY_CUBEADMIN_InsertCalculatedMember failed");
				}
				break;
			}
			case DataRowState.Deleted:
			{
				int num4 = 0;
				Guid guid2 = (Guid)row[0, DataRowVersion.Original];
				if (ExecuteStoredProcedureReturnVal("MSP_WEB_SP_QRY_CUBEADMIN_DeleteCalculatedMember", DAL.SubDal.CreateStoredProcedureParameter("@MeasureUID", guid2.ToString(string.Empty, CultureInfo.InvariantCulture), DbType.String, ParameterDirection.Input)) != 0)
				{
					throw new Exception("MSP_WEB_SP_QRY_CUBEADMIN_DeleteCalculatedMember failed");
				}
				break;
			}
			case DataRowState.Modified:
			{
				int num2 = 0;
				if (ExecuteStoredProcedureReturnVal("MSP_WEB_SP_QRY_CUBEADMIN_UpdateCalculatedMember", DAL.SubDal.CreateStoredProcedureParameter("@DatabaseUID", olapDatabaseGuid.ToString(string.Empty, CultureInfo.InvariantCulture), DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MeasureUID", ((Guid)row[0]).ToString(string.Empty, CultureInfo.InvariantCulture), DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CubeID", (int)row[1], DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MemberName", (string)row[2], DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MemberDefinition", (string)row[3], DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@InCube", (bool)row[4], DbType.Boolean, ParameterDirection.Input)) != 0)
				{
					throw new Exception("MSP_WEB_SP_QRY_CUBEADMIN_UpdateCalculatedMember failed");
				}
				break;
			}
			}
		}
	}

	public CubeSettingsDataSet SetCubeFieldsSettingsFromListForDimension(Guid olapDatabaseUid, Guid[] Dimension_Project_PropUID_Add, Guid[] Dimension_Project_PropUID_Del, Guid[] Dimension_Resource_PropUID_Add, Guid[] Dimension_Resource_PropUID_Del, Guid[] Dimension_Task_PropUID_Add, Guid[] Dimension_Task_PropUID_Del, Guid[] Dimension_Assignment_PropUID_Add, Guid[] Dimension_Assignment_PropUID_Del, CubeSettingsDataSet cubeSettingsTable)
	{
		CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
		try
		{
			if (Dimension_Project_PropUID_Del != null)
			{
				foreach (Guid guid in Dimension_Project_PropUID_Del)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row.PROP_UID == guid && row.OlapRole == 1 && row.EntityType == 0)
						{
							row.InCube = false;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row);
						}
					}
				}
			}
			if (Dimension_Resource_PropUID_Del != null)
			{
				foreach (Guid guid2 in Dimension_Resource_PropUID_Del)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row2 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row2.PROP_UID == guid2 && row2.OlapRole == 1 && row2.EntityType == 1)
						{
							row2.InCube = false;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row2);
						}
					}
				}
			}
			if (Dimension_Task_PropUID_Del != null)
			{
				foreach (Guid guid3 in Dimension_Task_PropUID_Del)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row3 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row3.PROP_UID == guid3 && row3.OlapRole == 1 && row3.EntityType == 2)
						{
							row3.InCube = false;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row3);
						}
					}
				}
			}
			if (Dimension_Assignment_PropUID_Del != null)
			{
				foreach (Guid guid4 in Dimension_Assignment_PropUID_Del)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row4 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row4.PROP_UID == guid4 && row4.OlapRole == 1 && row4.EntityType == 3)
						{
							row4.InCube = false;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row4);
						}
					}
				}
			}
			if (Dimension_Project_PropUID_Add != null)
			{
				foreach (Guid guid5 in Dimension_Project_PropUID_Add)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row5 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row5.PROP_UID == guid5 && row5.OlapRole == 1 && row5.EntityType == 0)
						{
							row5.InCube = true;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row5);
						}
					}
				}
			}
			if (Dimension_Resource_PropUID_Add != null)
			{
				foreach (Guid guid6 in Dimension_Resource_PropUID_Add)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row6 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row6.PROP_UID == guid6 && row6.OlapRole == 1 && row6.EntityType == 1)
						{
							row6.InCube = true;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row6);
						}
					}
				}
			}
			if (Dimension_Task_PropUID_Add != null)
			{
				foreach (Guid guid7 in Dimension_Task_PropUID_Add)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row7 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row7.PROP_UID == guid7 && row7.OlapRole == 1 && row7.EntityType == 2)
						{
							row7.InCube = true;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row7);
						}
					}
				}
			}
			if (Dimension_Assignment_PropUID_Add != null)
			{
				foreach (Guid guid8 in Dimension_Assignment_PropUID_Add)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row8 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row8.PROP_UID == guid8 && row8.OlapRole == 1 && row8.EntityType == 3)
						{
							row8.InCube = true;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row8);
						}
					}
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
		return cubeSettingsDataSet;
	}

	public CubeSettingsDataSet SetCubeFieldsSettingsFromListForMeasure(Guid olapDatabaseUid, Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del, CubeSettingsDataSet cubeSettingsTable)
	{
		CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
		try
		{
			if (Measure_Project_PropUID_Del != null)
			{
				foreach (Guid guid in Measure_Project_PropUID_Del)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row.PROP_UID == guid && row.OlapRole == 2 && row.EntityType == 0)
						{
							row.InCube = false;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row);
						}
					}
				}
			}
			if (Measure_Resource_PropUID_Del != null)
			{
				foreach (Guid guid2 in Measure_Resource_PropUID_Del)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row2 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row2.PROP_UID == guid2 && row2.OlapRole == 2 && row2.EntityType == 1)
						{
							row2.InCube = false;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row2);
						}
					}
				}
			}
			if (Measure_Task_PropUID_Del != null)
			{
				foreach (Guid guid3 in Measure_Task_PropUID_Del)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row3 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row3.PROP_UID == guid3 && row3.OlapRole == 2 && row3.EntityType == 2)
						{
							row3.InCube = false;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row3);
						}
					}
				}
			}
			if (Measure_Assignment_PropUID_Del != null)
			{
				foreach (Guid guid4 in Measure_Assignment_PropUID_Del)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row4 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row4.PROP_UID == guid4 && row4.OlapRole == 2 && row4.EntityType == 3)
						{
							row4.InCube = false;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row4);
						}
					}
				}
			}
			if (Measure_Project_PropUID_Add != null)
			{
				foreach (Guid guid5 in Measure_Project_PropUID_Add)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row5 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row5.PROP_UID == guid5 && row5.OlapRole == 2 && row5.EntityType == 0)
						{
							row5.InCube = true;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row5);
						}
					}
				}
			}
			if (Measure_Resource_PropUID_Add != null)
			{
				foreach (Guid guid6 in Measure_Resource_PropUID_Add)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row6 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row6.PROP_UID == guid6 && row6.OlapRole == 2 && row6.EntityType == 1)
						{
							row6.InCube = true;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row6);
						}
					}
				}
			}
			if (Measure_Task_PropUID_Add != null)
			{
				foreach (Guid guid7 in Measure_Task_PropUID_Add)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row7 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row7.PROP_UID == guid7 && row7.OlapRole == 2 && row7.EntityType == 2)
						{
							row7.InCube = true;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row7);
						}
					}
				}
			}
			if (Measure_Assignment_PropUID_Add != null)
			{
				foreach (Guid guid8 in Measure_Assignment_PropUID_Add)
				{
					foreach (CubeSettingsDataSet.CubeFieldSettingsRow row8 in cubeSettingsTable.CubeFieldSettings.Rows)
					{
						if (row8.PROP_UID == guid8 && row8.OlapRole == 2 && row8.EntityType == 3)
						{
							row8.InCube = true;
							cubeSettingsDataSet.CubeFieldSettings.ImportRow(row8);
						}
					}
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
		return cubeSettingsDataSet;
	}

	public void UpdateCubeFieldSettingForMeasure(Guid olapDatabaseUid, CubeSettingsDataSet cubeSettingsDataSet, DateTime updateTime)
	{
		bool flag = true;
		if (olapDatabaseUid == Guid.Empty)
		{
			throw new ArgumentNullException("olapDatabaseUid");
		}
		Hashtable hashtable = new Hashtable();
		DataSet dataSet = _dal.CustomField.AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(hashtable));
		DataTable dataTable = dataSet.Tables[0];
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		_dal.BeginTransaction();
		try
		{
			List<AttributeOwnerPair> list = new List<AttributeOwnerPair>();
			List<AttributeOwnerPair> list2 = new List<AttributeOwnerPair>();
			FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet = new FieldsAssocSettingsDataSet();
			FieldsAssocSettingsDataSet.FieldsAssocSettingsDataTable fieldsAssocSettings = fieldsAssocSettingsDataSet.FieldsAssocSettings;
			List<Guid> list3 = new List<Guid>();
			string filterExpression = "IsIntrinsic = 0 AND OlapRole = " + (byte)2;
			DataRow[] array = cubeSettingsDataSet.CubeFieldSettings.Select(filterExpression);
			for (int i = 0; i < array.Length; i++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow = (CubeSettingsDataSet.CubeFieldSettingsRow)array[i];
				Guid pROP_UID = cubeFieldSettingsRow.PROP_UID;
				list3.Add(pROP_UID);
				if (cubeFieldSettingsRow.InCube)
				{
					_dal.Operational.CustomField.GetOlapValidationInfo(pROP_UID, out var parentEntityTypeGuid, out var primaryEntityTypeUID, out var customFieldName);
					CBS_CFNames cBS_CFNames = _dal.Reporting.ReportingMetadata.ValidateCustomFieldNameAsOlapDimension(pROP_UID, parentEntityTypeGuid, primaryEntityTypeUID, customFieldName);
					if (cBS_CFNames != CBS_CFNames.None)
					{
						flag = false;
						string entityName = Utils.GetEntityName(parentEntityTypeGuid);
						string entityName2 = Utils.GetEntityName(primaryEntityTypeUID);
						_dal.Context.Error.SendTraceTag(1634088561u, ULSCat.msoulscat_PS_ProjectCubeBuilding, ULSTraceLevel.Medium, "[CBS] Custom field name validation for Olap measure failed. Custom field UID: '{0}', Pub DB name: '{1}'. Parent entity: {2}. Primary entity: {3}. Result: '{4}'", pROP_UID, PIIUtility.FormatForPIIScrub(customFieldName), entityName, entityName2, cBS_CFNames.ToString());
						_dal.Context.Error.AddArrayItemErrorTag(1634088562u, ULSCat.msoulscat_PS_ProjectCubeBuilding, pROP_UID, "rgPropUID", PSErrorID.CBSCustomFieldCannotBeAddedAsMeasure, pROP_UID);
						break;
					}
					switch (cubeFieldSettingsRow.EntityType)
					{
					case 0:
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeProjectNonTimephased));
						break;
					case 1:
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeResourceNonTimephased));
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeResourceTimephased));
						break;
					case 2:
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeTaskNonTimephased));
						break;
					case 3:
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeAssignmentNonTimephased));
						list.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeAssignmentTimephased));
						break;
					}
				}
				else
				{
					switch (cubeFieldSettingsRow.EntityType)
					{
					case 0:
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeProjectNonTimephased));
						break;
					case 1:
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeResourceNonTimephased));
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeResourceTimephased));
						break;
					case 2:
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeTaskNonTimephased));
						break;
					case 3:
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeAssignmentNonTimephased));
						list2.Add(new AttributeOwnerPair(pROP_UID, CubeBuildingService.CubeAssignmentTimephased));
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet2 = ReadOlapDatabaseAssocFieldsSettings(olapDatabaseUid);
			foreach (AttributeOwnerPair item in list2)
			{
				if (fieldsAssocSettingsDataSet2.FieldsAssocSettings.FindByOLAP_DATABASE_UIDFIELD_PROP_UIDOLAP_ROLEOLAP_ENTITY_OWNER(olapDatabaseUid, item.AttributeUid, 2, item.OlapEntityOwner) != null)
				{
					DeleteOlapDatabaseAssocFieldsSetting(olapDatabaseUid, item.AttributeUid, item.OlapEntityOwner, AttributeOlapRole.Measure);
				}
			}
			foreach (AttributeOwnerPair item2 in list)
			{
				if (fieldsAssocSettingsDataSet2.FieldsAssocSettings.FindByOLAP_DATABASE_UIDFIELD_PROP_UIDOLAP_ROLEOLAP_ENTITY_OWNER(olapDatabaseUid, item2.AttributeUid, 2, item2.OlapEntityOwner) == null)
				{
					fieldsAssocSettings.AddFieldsAssocSettingsRow(olapDatabaseUid, item2.AttributeUid, IS_INTRINSIC: false, 2, item2.OlapEntityOwner, updateTime, updateTime);
				}
			}
			InsertOlapDatabaseAssocFields(olapDatabaseUid, fieldsAssocSettingsDataSet);
			RevisionCounters.AddGuidsToHashTable(hashtable, list3.ToArray());
			Microsoft.Office.Project.Server.BusinessLayer.Reporting reporting = new Microsoft.Office.Project.Server.BusinessLayer.Reporting(_dal.Context);
			reporting.AttributeReportingSettingsChanged(olapDatabaseUid, hashtable);
			if (_dal.Context.Error.HasErrors)
			{
				_dal.RollbackTransaction();
			}
			else
			{
				_dal.CommitTransaction();
			}
		}
		catch (Exception)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	public void UpdateCubeFieldSettingForGroupMeasure(Guid olapDatabaseUid, CubeSettingsDataSet cubeSettingsDataSet, DateTime updateTime)
	{
		if (olapDatabaseUid == Guid.Empty)
		{
			throw new Exception("UpdateCubeFieldSettingForGroupMeasure failed: Invalid OlapDatabaseUID");
		}
		Hashtable hashtable = new Hashtable();
		DataSet dataSet = _dal.CustomField.AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(hashtable));
		DataTable dataTable = dataSet.Tables[0];
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		_dal.BeginTransaction();
		try
		{
			List<Guid> list = new List<Guid>();
			List<Guid> list2 = new List<Guid>();
			FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet = new FieldsAssocSettingsDataSet();
			FieldsAssocSettingsDataSet.FieldsAssocSettingsDataTable fieldsAssocSettings = fieldsAssocSettingsDataSet.FieldsAssocSettings;
			List<Guid> list3 = new List<Guid>();
			string filterExpression = "IsIntrinsic = 1 AND OlapRole = " + (byte)2;
			DataRow[] array = cubeSettingsDataSet.CubeFieldSettings.Select(filterExpression);
			for (int i = 0; i < array.Length; i++)
			{
				CubeSettingsDataSet.CubeFieldSettingsRow cubeFieldSettingsRow = (CubeSettingsDataSet.CubeFieldSettingsRow)array[i];
				Guid pROP_UID = cubeFieldSettingsRow.PROP_UID;
				list3.Add(pROP_UID);
				if (cubeFieldSettingsRow.InCube)
				{
					list.Add(pROP_UID);
				}
				else
				{
					list2.Add(pROP_UID);
				}
			}
			FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet2 = ReadOlapDatabaseAssocFieldsSettings(olapDatabaseUid);
			foreach (Guid item in list2)
			{
				if (fieldsAssocSettingsDataSet2.FieldsAssocSettings.FindByOLAP_DATABASE_UIDFIELD_PROP_UIDOLAP_ROLEOLAP_ENTITY_OWNER(olapDatabaseUid, item, 2, Guid.Empty) != null)
				{
					DeleteOlapDatabaseAssocFieldsSetting(olapDatabaseUid, item, Guid.Empty, AttributeOlapRole.Measure);
				}
			}
			foreach (Guid item2 in list)
			{
				if (fieldsAssocSettingsDataSet2.FieldsAssocSettings.FindByOLAP_DATABASE_UIDFIELD_PROP_UIDOLAP_ROLEOLAP_ENTITY_OWNER(olapDatabaseUid, item2, 2, Guid.Empty) == null)
				{
					fieldsAssocSettings.AddFieldsAssocSettingsRow(olapDatabaseUid, item2, IS_INTRINSIC: true, 2, Guid.Empty, updateTime, updateTime);
				}
			}
			InsertOlapDatabaseAssocFields(olapDatabaseUid, fieldsAssocSettingsDataSet);
			if (_dal.Context.Error.HasErrors)
			{
				_dal.RollbackTransaction();
				return;
			}
			_dal.CommitTransaction();
			RevisionCounters.AddGuidsToHashTable(hashtable, list3.ToArray());
			Microsoft.Office.Project.Server.BusinessLayer.Reporting reporting = new Microsoft.Office.Project.Server.BusinessLayer.Reporting(_dal.Context);
			reporting.AttributeReportingSettingsChanged(olapDatabaseUid, hashtable);
		}
		catch (Exception)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	public void UpdateCubeDepartmentsAssocationList(Guid olapDatabaseUid, CubeSettingsDataSet cubeSettingsDataSet, DateTime updateTime)
	{
		_dal.BeginTransaction();
		try
		{
			List<Guid> list = new List<Guid>();
			List<Guid> list2 = new List<Guid>();
			CubeDepartmentsAssocDataSet cubeDepartmentsAssocDataSet = new CubeDepartmentsAssocDataSet();
			foreach (CubeSettingsDataSet.DepartmentsRow row in cubeSettingsDataSet.Departments.Rows)
			{
				if (row.IsSelected)
				{
					cubeDepartmentsAssocDataSet.DepartmentsAssocSettings.AddDepartmentsAssocSettingsRow(olapDatabaseUid, row.CUSTOM_FIELD_PROP_UID, row.DEPARTMENT_CF_UID, updateTime, updateTime);
				}
				else
				{
					DeleteOlapDatabaseAssocDepartments(olapDatabaseUid, row.CUSTOM_FIELD_PROP_UID, row.DEPARTMENT_CF_UID);
				}
				if (row.CUSTOM_FIELD_PROP_UID.CompareTo(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID) == 0)
				{
					list.Add(row.DEPARTMENT_CF_UID);
				}
				if (row.CUSTOM_FIELD_PROP_UID.CompareTo(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID) == 0)
				{
					list2.Add(row.DEPARTMENT_CF_UID);
				}
			}
			if (cubeDepartmentsAssocDataSet.DepartmentsAssocSettings.Count > 0)
			{
				InsertOlapDatabaseAssocDepartments(olapDatabaseUid, cubeDepartmentsAssocDataSet);
			}
			if (_dal.Context.Error.HasErrors)
			{
				_dal.RollbackTransaction();
				return;
			}
			_dal.CommitTransaction();
			Microsoft.Office.Project.Server.BusinessLayer.Reporting reporting = new Microsoft.Office.Project.Server.BusinessLayer.Reporting(_dal.Context);
			if (list.Count > 0)
			{
				reporting.AttributeReportingDepartmentsChanged(olapDatabaseUid, CustomField.PROJECT_DEPARTMENT_MD_PROP_UID, list);
			}
			if (list2.Count > 0)
			{
				reporting.AttributeReportingDepartmentsChanged(olapDatabaseUid, CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID, list2);
			}
		}
		catch (Exception)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	public Guid GetDefaultOlapDatabase()
	{
		Guid result = Guid.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@DefaultOlapDatabaseUID", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_GetDefaultOlapDatabase", sqlParameter);
		if (sqlParameter.Value != DBNull.Value)
		{
			result = (Guid)sqlParameter.Value;
		}
		return result;
	}

	public void UpdateCubeCalculatedMemberDefinition(Guid olapDatabaseGuid, CubeSettingsDataSet calculatedMembersDataset)
	{
		_dal.BeginTransaction();
		try
		{
			WriteCalculatedMembers(olapDatabaseGuid, calculatedMembersDataset);
		}
		catch (Exception)
		{
			_dal.RollbackTransaction();
			throw;
		}
		_dal.CommitTransaction();
	}

	internal bool CalculatedMeasureExists(OlapCubeType cubeType, string measureName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CubeType", (int)cubeType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@MeasureName", measureName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@CalculatedMeasureExists", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_CalculatedMeasureExists", sqlParameter, sqlParameter2, sqlParameter3);
		return (bool)sqlParameter3.Value;
	}

	internal string GetOlapDimensionName(Guid parentEntityTypeGuid, string customFieldName)
	{
		string entityName = Utils.GetEntityName(parentEntityTypeGuid);
		return m_cbsResource.GetLocalizedCustomFieldDimensionName(entityName, customFieldName);
	}

	public void DeleteOlapDatabaseAssocFieldsSetting(Guid olapDatabaseGuid, Guid fieldPropGuid, Guid olapEntityOwner, AttributeOlapRole olapRole)
	{
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_DeleteOlapDatabaseAssocFieldsSettings", DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@FieldPropGuid", fieldPropGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@OlapEntityOwner", olapEntityOwner, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@OlapRole", olapRole, DbType.Byte, ParameterDirection.Input));
	}

	public void InsertOlapDatabaseAssocFieldsSettings(Guid olapDatabaseGuid, FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet)
	{
		foreach (FieldsAssocSettingsDataSet.FieldsAssocSettingsRow row in fieldsAssocSettingsDataSet.Tables["FieldsAssocSettings"].Rows)
		{
			ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_InsertOlapDatabaseAssocFieldsSettings", DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@OlapEntityOwner", row.OLAP_ENTITY_OWNER, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@OlapRole", row.OLAP_ROLE, DbType.Byte, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@IsIntrinsic", row.IS_INTRINSIC, DbType.Boolean, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@FieldPropGuid", row.FIELD_PROP_UID, DbType.Guid, ParameterDirection.Input));
		}
	}

	public FieldsAssocSettingsDataSet ReadOlapDatabaseAssocFieldsSettings(Guid olapDatabaseGuid)
	{
		FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet = null;
		fieldsAssocSettingsDataSet = new FieldsAssocSettingsDataSet();
		FillTypedDataSet(fieldsAssocSettingsDataSet, new string[1] { "FieldsAssocSettings" }, "MSP_WEB_SP_QRY_CUBEADMIN_ReadOlapDatabaseAssocFieldsSettings", DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, DbType.Guid, ParameterDirection.Input));
		return fieldsAssocSettingsDataSet;
	}

	public FieldsAssocSettingsDataSet ReadOlapFieldsSettingsForAttribute(Guid attributeUid, Guid olapDatabaseUid)
	{
		FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet = null;
		fieldsAssocSettingsDataSet = new FieldsAssocSettingsDataSet();
		FillTypedDataSet(fieldsAssocSettingsDataSet, new string[1] { "FieldsAssocSettings" }, "MSP_REPORTING_GET_ATTRIBUTE_OLAP_SETTINGS", DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@AttributeUID", attributeUid, DbType.Guid, ParameterDirection.Input));
		return fieldsAssocSettingsDataSet;
	}

	public void InsertOlapDatabaseAssocFields(Guid OlapDatabaseGuid, FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet)
	{
		_dal.BeginTransaction();
		try
		{
			InsertOlapDatabaseAssocFieldsSettings(OlapDatabaseGuid, fieldsAssocSettingsDataSet);
			if (_dal.Context.Error.HasErrors)
			{
				_dal.RollbackTransaction();
			}
			else
			{
				_dal.CommitTransaction();
			}
		}
		catch (SqlException ex)
		{
			_dal.RollbackTransaction();
			_dal.Context.Error.AddArrayItemErrorTag(1987733352u, ULSCat.msoulscat_PS_ProjectCubeBuilding, OlapDatabaseGuid, "rgPropUID", PSErrorID.CBSCustomFieldFailedToBeAddedAsDimensionOrMeasure, OlapDatabaseGuid, ex.GetMessageForULS());
			throw;
		}
	}

	public CubeDepartmentsAssocDataSet ReadOlapDatabaseAssocDepartments(Guid olapDatabaseGuid)
	{
		CubeDepartmentsAssocDataSet cubeDepartmentsAssocDataSet = null;
		cubeDepartmentsAssocDataSet = new CubeDepartmentsAssocDataSet();
		FillTypedDataSet(cubeDepartmentsAssocDataSet, new string[1] { "DepartmentsAssocSettings" }, "MSP_WEB_SP_QRY_CUBEADMIN_ReadOlapDatabaseAssocDepartments", DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, DbType.Guid, ParameterDirection.Input));
		return cubeDepartmentsAssocDataSet;
	}

	public CubeDepartmentsAssocDataSet ReadOlapFieldDepartmentForAttribute(Guid attributeUid, Guid olapDatabaseGuid, Guid customFieldPropGuid)
	{
		CubeDepartmentsAssocDataSet cubeDepartmentsAssocDataSet = null;
		cubeDepartmentsAssocDataSet = new CubeDepartmentsAssocDataSet();
		FillTypedDataSet(cubeDepartmentsAssocDataSet, new string[1] { "DepartmentsAssocSettings" }, "MSP_WEB_SP_QRY_CUBEADMIN_ReadOlapFieldsDepartmentsForAttribute", DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldPropGuid", customFieldPropGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@DepartmentGuid", attributeUid, DbType.Guid, ParameterDirection.Input));
		return cubeDepartmentsAssocDataSet;
	}

	public void DeleteOlapDatabaseAssocDepartments(Guid olapDatabaseGuid, Guid customFieldPropGuid, Guid departmentGuid)
	{
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_DeleteOlapDatabaseAssocDepartments", DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldPropGuid", customFieldPropGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@DepartmentGuid", departmentGuid, DbType.Guid, ParameterDirection.Input));
	}

	public void InsertOlapDatabaseAssocDepartments(Guid olapDatabaseGuid, CubeDepartmentsAssocDataSet cubeDepartmentsAssocDataSet)
	{
		foreach (CubeDepartmentsAssocDataSet.DepartmentsAssocSettingsRow row in cubeDepartmentsAssocDataSet.DepartmentsAssocSettings.Rows)
		{
			ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_InsertOlapDatabaseAssocDepartments", DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldPropGuid", row.CUSTOM_FIELD_PROP_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@DepartmentGuid", row.DEPARTMENT_CF_UID, DbType.Guid, ParameterDirection.Input));
		}
	}

	public int ReadOlapDatabasesCount()
	{
		int num = -1;
		return ExecuteStoredProcedureReturnVal("MSP_WEB_SP_QRY_CUBEADMIN_ReadOlapDatabasesCount");
	}
}
