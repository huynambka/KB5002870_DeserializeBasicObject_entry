using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectValidate : ValidationBase
{
	private int? _serverTrackingMode;

	private Dictionary<Guid, bool> _statusManagers;

	public ProjectValidate(IPlatformContext context)
		: this(context, null, null)
	{
	}

	public ProjectValidate(IPlatformContext context, int? serverTrackingMode, Dictionary<Guid, bool> statusManagers)
		: base(context)
	{
		_serverTrackingMode = serverTrackingMode;
		_statusManagers = ((statusManagers != null) ? statusManagers : new Dictionary<Guid, bool>());
	}

	internal bool CheckForEnterpriseResourceCustomFieldChanges(ProjectDataSet.ProjectResourceCustomFieldsDataTable customFieldsTable, ResourceDataSet resourceDataset)
	{
		if (resourceDataset != null && resourceDataset.Tables[0].Rows.Count > 0)
		{
			HashSet<Guid> enterpriseResourceUids = (from r in resourceDataset.Resources.OfType<ResourceDataSet.ResourcesRow>()
				select r.RES_UID).ToSet();
			IEnumerable<ProjectDataSet.ProjectResourceCustomFieldsRow> enumerable = from r in customFieldsTable.Rows.OfType<ProjectDataSet.ProjectResourceCustomFieldsRow>()
				where enterpriseResourceUids.Contains(r.Field<Guid>("RES_UID"))
				select r;
			foreach (ProjectDataSet.ProjectResourceCustomFieldsRow item in enumerable)
			{
				base.Context.Error.AddRowErrorTag(913061168u, ULSCat.msoulscat_PS_ProjectOperations, item, "RES_UID", PSErrorID.ResourceCannotUpdateEnterpriseResource);
			}
			return enumerable.Any();
		}
		return false;
	}

	private bool CheckAndClearCustomFieldErrors(IEnumerable<Guid> objectUids)
	{
		PSErrorInfo[] allGeneralErrors = base.Context.Error.GetAllGeneralErrors();
		if (allGeneralErrors != null && allGeneralErrors.Length > 0)
		{
			foreach (Guid objectUid in objectUids)
			{
				PSErrorInfo[] generalErrors = base.Context.Error.GetGeneralErrors(objectUid.ToString());
				if (generalErrors != null)
				{
					if (generalErrors.Length > 0)
					{
						return false;
					}
					base.Context.Error.ClearGeneralErrors(objectUid.ToString());
				}
			}
		}
		return true;
	}

	private void ValidateCustomFields(ProjectDataSet dataset, Guid projectUid, bool validateRequiredFields)
	{
		CustomFields customFields = new CustomFields(base.Context, useWorkingStore: true);
		customFields.ValidateRequiredFields = validateRequiredFields;
		ISqlBatchRequest sqlBatchRequest = base.Context.Dal.GetSqlBatchRequest("Read Custom Field information");
		Guid[] entityPKs = null;
		Guid[] entityPKs2 = null;
		Guid[] entityPKs3 = null;
		Guid[] entityPKs4 = null;
		ModifiedDeptEntities modifiedDeptEntities = DepartmentHelper.GetModifiedDeptEntities(dataset.ProjectCustomFields, "PROJ_UID", new Guid(EntityCollection.Entities.ProjectEntity.UniqueId));
		BatchResultForQuery<CustomFieldDataSet> customFieldDefinitionsForTable = customFields.GetCustomFieldDefinitionsForTable(sqlBatchRequest, dataset.ProjectCustomFields, "PROJ_UID", new Guid(EntityCollection.Entities.ProjectEntity.UniqueId), projectUid, out entityPKs);
		BatchResultForQuery<CustomFieldDataSet> customFieldDefinitionsForTable2 = customFields.GetCustomFieldDefinitionsForTable(sqlBatchRequest, dataset.TaskCustomFields, "TASK_UID", new Guid(EntityCollection.Entities.TaskEntity.UniqueId), projectUid, out entityPKs2);
		BatchResultForQuery<CustomFieldDataSet> customFieldDefinitionsForTable3 = customFields.GetCustomFieldDefinitionsForTable(sqlBatchRequest, dataset.ProjectResourceCustomFields, "RES_UID", new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), projectUid, out entityPKs3);
		BatchResultForQuery<CustomFieldDataSet> customFieldDefinitionsForTable4 = customFields.GetCustomFieldDefinitionsForTable(sqlBatchRequest, dataset.AssignmentCustomFields, "ASSN_UID", new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), projectUid, out entityPKs4);
		BatchResultForQuery<ResourceDataSet> batchResultForQuery = base.Context.Dal.Operational.Resource.ReadAssignableResources(sqlBatchRequest);
		sqlBatchRequest.ProcessRequests();
		CustomFieldDataSet customFieldDataSet = ((customFieldDefinitionsForTable != null) ? customFieldDefinitionsForTable.DataSet : new CustomFieldDataSet());
		CustomFieldDataSet customFieldDataSet2 = ((customFieldDefinitionsForTable2 != null) ? customFieldDefinitionsForTable2.DataSet : new CustomFieldDataSet());
		CustomFieldDataSet customFieldDataSet3 = ((customFieldDefinitionsForTable3 != null) ? customFieldDefinitionsForTable3.DataSet : new CustomFieldDataSet());
		CustomFieldDataSet customFieldDataSet4 = ((customFieldDefinitionsForTable4 != null) ? customFieldDefinitionsForTable4.DataSet : new CustomFieldDataSet());
		HashSet<Guid> hashSet = customFields.GetValidUidFieldValues(customFieldDataSet.CustomFields, "MD_LOOKUP_TABLE_UID").Concat(customFields.GetValidUidFieldValues(customFieldDataSet2.CustomFields, "MD_LOOKUP_TABLE_UID")).Concat(customFields.GetValidUidFieldValues(customFieldDataSet3.CustomFields, "MD_LOOKUP_TABLE_UID"))
			.Concat(customFields.GetValidUidFieldValues(customFieldDataSet4.CustomFields, "MD_LOOKUP_TABLE_UID"))
			.ToSet();
		IEnumerable<Guid> first = customFields.GetValidUidFieldValues(dataset.ProjectCustomFields, "CODE_VALUE").Concat(customFields.GetValidUidFieldValues(dataset.TaskCustomFields, "CODE_VALUE")).Concat(customFields.GetValidUidFieldValues(dataset.ProjectResourceCustomFields, "CODE_VALUE"))
			.Concat(customFields.GetValidUidFieldValues(dataset.AssignmentCustomFields, "CODE_VALUE"));
		IEnumerable<Guid> second = customFields.GetValidUidFieldValues(customFieldDataSet.CustomFields, "MD_PROP_DEFAULT_VALUE").Concat(customFields.GetValidUidFieldValues(customFieldDataSet2.CustomFields, "MD_PROP_DEFAULT_VALUE")).Concat(customFields.GetValidUidFieldValues(customFieldDataSet3.CustomFields, "MD_PROP_DEFAULT_VALUE"))
			.Concat(customFields.GetValidUidFieldValues(customFieldDataSet4.CustomFields, "MD_PROP_DEFAULT_VALUE"));
		HashSet<Guid> hashSet2 = first.Concat(second).ToSet();
		LookupTableMultiLangDataSet ltData = null;
		if (hashSet.Count() > 0 || hashSet2.Count() > 0)
		{
			ltData = base.Context.Dal.LookupTable.ReadLocalAndEnterpriseLookupTableInfoByUIDs(hashSet, hashSet2, projectUid);
		}
		if (CheckForEnterpriseResourceCustomFieldChanges(dataset.ProjectResourceCustomFields, batchResultForQuery.DataSet))
		{
			return;
		}
		customFields.ValidateInternal(dataset.ProjectCustomFields, "PROJ_UID", dataset.Project, new Guid(EntityCollection.Entities.ProjectEntity.UniqueId), projectUid, deleteCFValuesOnModify: false, fromWinProj: false, null, customFieldDataSet, entityPKs, ltData);
		IEnumerable<Guid> objectUids = from r in dataset.Project.OfType<ProjectDataSet.ProjectRow>()
			select r.PROJ_UID;
		if (!CheckAndClearCustomFieldErrors(objectUids))
		{
			return;
		}
		customFields.ValidateInternal(dataset.TaskCustomFields, "TASK_UID", dataset.Task, new Guid(EntityCollection.Entities.TaskEntity.UniqueId), projectUid, deleteCFValuesOnModify: false, fromWinProj: false, modifiedDeptEntities, customFieldDataSet2, entityPKs2, ltData);
		IEnumerable<Guid> objectUids2 = from r in dataset.Task.OfType<ProjectDataSet.TaskRow>()
			select r.TASK_UID;
		if (!CheckAndClearCustomFieldErrors(objectUids2))
		{
			return;
		}
		customFields.ValidateInternal(dataset.ProjectResourceCustomFields, "RES_UID", dataset.ProjectResource, new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), projectUid, deleteCFValuesOnModify: false, fromWinProj: true, null, customFieldDataSet3, entityPKs3, ltData);
		IEnumerable<Guid> objectUids3 = from r in dataset.ProjectResource.OfType<ProjectDataSet.ProjectResourceRow>()
			select r.RES_UID;
		if (CheckAndClearCustomFieldErrors(objectUids3))
		{
			customFields.ValidateInternal(dataset.AssignmentCustomFields, "ASSN_UID", dataset.Assignment, new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), projectUid, deleteCFValuesOnModify: false, fromWinProj: true, null, customFieldDataSet4, entityPKs4, ltData);
			IEnumerable<Guid> objectUids4 = from r in dataset.Assignment.OfType<ProjectDataSet.AssignmentRow>()
				select r.ASSN_UID;
			CheckAndClearCustomFieldErrors(objectUids4);
		}
	}

	internal void ValidateData(Guid projectUid, ProjectDataSet dataset, bool isNew, bool validateCustomFields, bool validateRequiredFields)
	{
		if (projectUid == Guid.Empty)
		{
			base.Context.Error.AddGeneralErrorTag(913061169u, ULSCat.msoulscat_PS_ProjectOperations, "PROJ_UID", PSErrorID.ProjectIDInvalid);
		}
		ProjectDataSet.ProjectRow projectRow = null;
		if (dataset != null && dataset.Project != null && dataset.Project.Rows.Count > 0)
		{
			projectRow = dataset.Project[0];
		}
		ValidateTable(dataset.Project, isNew);
		ValidateTable(dataset.Task, projectRow);
		ValidateTable(dataset.Assignment, projectUid, projectRow);
		ValidateTable(dataset.ProjectResource, isNew);
		ValidateTable(dataset.Dependency);
		if (validateCustomFields)
		{
			ValidateCustomFields(dataset, projectUid, validateRequiredFields);
		}
	}

	internal void ValidateTable(ProjectDataSet.ProjectDataTable table, bool isNewProject)
	{
		if (table.Rows.Count > 1)
		{
			base.Context.Error.AddGeneralErrorTag(913061170u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectMultipleProjectsInvalid);
			return;
		}
		Validation validation = new Validation(base.Context, EntityData.Project.TableInfo, table);
		validation.ValidateChanges();
		for (int i = 0; i < table.Rows.Count; i++)
		{
			ValidateRow(table[i], isNewProject);
		}
	}

	internal void ValidateTable(ProjectDataSet.TaskDataTable table, ProjectDataSet.ProjectRow projectRow)
	{
		Validation validation = new Validation(base.Context, EntityData.Task.TableInfo, table);
		validation.ValidateChanges();
		Guid[] managers = (from r in table.AsEnumerable().OfType<ProjectDataSet.TaskRow>()
			where !r.IsStatusManagerNull()
			select r.StatusManager).ToSet().ToArray();
		CacheStatusManagers(managers);
		for (int num = 0; num < table.Rows.Count; num++)
		{
			ValidateRow(table[num], projectRow);
		}
	}

	internal void ValidateTable(ProjectDataSet.AssignmentDataTable table, Guid projectUid, ProjectDataSet.ProjectRow projectRow)
	{
		Validation validation = new Validation(base.Context, EntityData.Assignment.TableInfo, table);
		validation.ValidateChanges();
		for (int i = 0; i < table.Rows.Count; i++)
		{
			ValidateRow(table[i], projectUid, projectRow);
		}
	}

	internal void ValidateTable(ProjectDataSet.ProjectResourceDataTable table, bool isNewProject)
	{
		Validation validation = new Validation(base.Context, EntityData.Resource.TableInfo, table);
		validation.ValidateChanges();
		for (int i = 0; i < table.Rows.Count; i++)
		{
			ValidateRow(table[i], isNewProject);
		}
	}

	internal void ValidateTable(ProjectDataSet.DependencyDataTable table)
	{
		Validation validation = new Validation(base.Context, EntityData.DependencyTableInfo, table);
		validation.ValidateChanges();
	}

	internal void ValidateRow(ProjectDataSet.ProjectRow row, bool isNewProject)
	{
		if (row.RowState == DataRowState.Deleted)
		{
			return;
		}
		Init(row);
		if (isNewProject && row.IsPROJ_NAMENull())
		{
			AddRowErrorTag(913061171u, ULSCat.msoulscat_PS_ProjectOperations, "PROJ_NAME", PSErrorID.ProjectNameMissing);
		}
		if (!row.IsWPROJ_TRACKING_METHODNull() && PSUtility.IsColumnChanged(row, row.Table.Columns["WPROJ_TRACKING_METHOD"]))
		{
			if (!_serverTrackingMode.HasValue)
			{
				_serverTrackingMode = ProjectMain.GetServerTrackingMethodInfo(base.Context);
			}
			int? num = _serverTrackingMode / 10;
			if (num == 1 && num.HasValue && row.WPROJ_TRACKING_METHOD != _serverTrackingMode % 10 && row.WPROJ_TRACKING_METHOD != 0)
			{
				AddRowErrorTag(913061172u, ULSCat.msoulscat_PS_ProjectOperations, "WPROJ_TRACKING_METHOD", PSErrorID.ProjectCannotChangeLockedTrackingMethod);
			}
		}
	}

	internal void ValidateRow(ProjectDataSet.TaskRow row, ProjectDataSet.ProjectRow projectRow)
	{
		if (row.RowState == DataRowState.Deleted)
		{
			return;
		}
		Init(row);
		if (!row.IsTASK_CONSTRAINT_TYPENull() && PSUtility.IsColumnChanged(row, row.Table.Columns["TASK_CONSTRAINT_TYPE"]))
		{
			PSErrorInfo[] array = (array = base.Context.Error.GetRowErrors(row));
			if (array == null)
			{
				bool flag = !row.IsTASK_CONSTRAINT_DATENull();
				if (row.TASK_CONSTRAINT_TYPE == 0 || row.TASK_CONSTRAINT_TYPE == 1)
				{
					if (flag)
					{
						AddRowErrorTag(913061173u, ULSCat.msoulscat_PS_ProjectOperations, "TASK_CONSTRAINT_DATE", PSErrorID.TaskConstraintTypeCannotHaveConstraintDate);
					}
				}
				else if (!flag)
				{
					AddRowErrorTag(913061174u, ULSCat.msoulscat_PS_ProjectOperations, "TASK_CONSTRAINT_DATE", PSErrorID.TaskConstraintTypeRequiresConstraint);
				}
			}
		}
		if (!row.IsTASK_ACT_COSTNull() && projectRow != null && !projectRow.IsPROJ_OPT_CALC_ACT_COSTSNull() && projectRow.PROJ_OPT_CALC_ACT_COSTS)
		{
			AddRowErrorTag(913061175u, ULSCat.msoulscat_PS_ProjectOperations, "PROJ_OPT_CALC_ACT_COSTS", PSErrorID.TaskCannotSetActualCost);
		}
		bool flag2 = false;
		if (!row.IsTASK_IS_SUMMARYNull())
		{
			flag2 = row.TASK_IS_SUMMARY;
		}
		if (!flag2 && !row.IsTASK_DUR_FMTNull())
		{
			CheckEnum(row.TASK_DUR_FMT, typeof(Microsoft.Office.Project.Server.Library.Task.DurationFormat), PSErrorID.TaskDurationFormatInvalid);
		}
		if (!flag2 && row.Table.Columns.Contains("TASK_SCHED_DUR_FMT") && !row.IsTASK_SCHED_DUR_FMTNull())
		{
			CheckEnum(row.TASK_SCHED_DUR_FMT, typeof(Microsoft.Office.Project.Server.Library.Task.DurationFormat), PSErrorID.TaskDurationFormatInvalid);
		}
		if (!row.IsAddPositionNull())
		{
			CheckRange(row.AddPosition, 0, 2, PSErrorID.TaskAddPositionInvalid);
			if (row.AddPosition == 1 && row.IsAddAfterTaskUIDNull())
			{
				AddRowErrorTag(913061176u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.TaskCannotAddWhereSpecified);
			}
		}
		if (!row.IsTASK_IS_MILESTONENull() && !row.IsTASK_IS_SUMMARYNull() && row.TASK_IS_MILESTONE && row.TASK_IS_SUMMARY)
		{
			AddRowErrorTag(913061177u, ULSCat.msoulscat_PS_ProjectOperations, "TASK_IS_MILESTONE", PSErrorID.TaskSummaryTaskCannotBeMilestone);
		}
		int num = 34689600;
		if (!row.IsTASK_LEVELING_DELAYNull() && (row.TASK_LEVELING_DELAY > num || row.TASK_LEVELING_DELAY < -num))
		{
			AddRowErrorTag(926364005u, ULSCat.msoulscat_PS_ProjectOperations, "TASK_LEVELING_DELAY", PSErrorID.TaskLevelingDelayInvalid);
			return;
		}
		if (!row.IsTASK_LEVELING_DELAYNull() && row.TASK_LEVELING_DELAY != 0 && projectRow != null && !projectRow.IsPROJ_INFO_SCHED_FROMNull() && ((projectRow.PROJ_INFO_SCHED_FROM && row.TASK_LEVELING_DELAY < 0) || (!projectRow.PROJ_INFO_SCHED_FROM && row.TASK_LEVELING_DELAY > 0)))
		{
			AddRowErrorTag(913061217u, ULSCat.msoulscat_PS_ProjectOperations, "TASK_LEVELING_DELAY", PSErrorID.TaskLevelingDelayInvalid);
		}
		if (row.Table.Columns.Contains("StatusManager") && !row.IsStatusManagerNull() && !_statusManagers[row.StatusManager])
		{
			AddRowErrorTag(942958698u, ULSCat.msoulscat_PS_ProjectOperations, "StatusManager", PSErrorID.TaskStatusManagerInvalid);
		}
		if (row.IsTASK_IS_NULLNull() || !row.TASK_IS_NULL)
		{
			return;
		}
		foreach (DataColumn column in row.Table.Columns)
		{
			string columnName = column.ColumnName;
			if (!row.IsNull(column) && columnName != "TASK_UID" && columnName != "PROJ_UID" && columnName != "TASK_IS_NULL")
			{
				AddRowErrorTag(1630693221u, ULSCat.msoulscat_PS_ProjectOperations, columnName, PSErrorID.TaskCannotModifyNullTask);
				break;
			}
		}
	}

	internal void ValidateRow(ProjectDataSet.AssignmentRow row, Guid projectUid, ProjectDataSet.ProjectRow projectRow)
	{
		if (row.RowState == DataRowState.Deleted)
		{
			return;
		}
		Init(row);
		if (projectUid != row.PROJ_UID)
		{
			AddRowErrorTag(926364006u, ULSCat.msoulscat_PS_ProjectOperations, "PROJ_UID", PSErrorID.AssignmentUidInvalid);
		}
		int num = 34689600;
		if (!row.IsASSN_LEVELING_DELAYNull() && (row.ASSN_LEVELING_DELAY > num || row.ASSN_LEVELING_DELAY < -num))
		{
			AddRowErrorTag(926364007u, ULSCat.msoulscat_PS_ProjectOperations, "ASSN_LEVELING_DELAY", PSErrorID.AssignmentDelayInvalid);
			return;
		}
		if (!row.IsASSN_LEVELING_DELAYNull() && row.ASSN_LEVELING_DELAY != 0 && projectRow != null && !projectRow.IsPROJ_INFO_SCHED_FROMNull() && ((projectRow.PROJ_INFO_SCHED_FROM && row.ASSN_LEVELING_DELAY < 0) || (!projectRow.PROJ_INFO_SCHED_FROM && row.ASSN_LEVELING_DELAY > 0)))
		{
			AddRowErrorTag(913061218u, ULSCat.msoulscat_PS_ProjectOperations, "ASSN_LEVELING_DELAY", PSErrorID.AssignmentDelayInvalid);
		}
		if (!row.IsASSN_DELAYNull() && row.ASSN_DELAY != 0 && projectRow != null && !projectRow.IsPROJ_INFO_SCHED_FROMNull() && ((projectRow.PROJ_INFO_SCHED_FROM && row.ASSN_DELAY < 0) || (!projectRow.PROJ_INFO_SCHED_FROM && row.ASSN_DELAY > 0)))
		{
			AddRowErrorTag(913061219u, ULSCat.msoulscat_PS_ProjectOperations, "ASSN_DELAY", PSErrorID.AssignmentDelayInvalid);
		}
	}

	internal void ValidateRow(ProjectDataSet.ProjectResourceRow row, bool isNewProject)
	{
		if (row.RowState == DataRowState.Deleted)
		{
			return;
		}
		Init(row);
		if (isNewProject && row.IsRES_NAMENull())
		{
			AddRowErrorTag(913061220u, ULSCat.msoulscat_PS_ProjectOperations, "RES_NAME", PSErrorID.ResourceNameInvalid);
		}
		int resType = (row.IsRES_TYPENull() ? 2 : row.RES_TYPE);
		if (!Resource.IsMaterialResource(resType) && ProjectMain.FieldHasNewValue(row, "RES_MATERIAL_LABEL"))
		{
			AddRowErrorTag(913733680u, ULSCat.msoulscat_PS_ProjectOperations, "RES_MATERIAL_LABEL", PSErrorID.ResourceNonMaterialResourceCannotHaveMaterialLabel);
			return;
		}
		if (Resource.IsBudgetResource(resType))
		{
			foreach (DataColumn column in row.Table.Columns)
			{
				string columnName = column.ColumnName;
				if (ProjectMain.FieldHasNewValue(row, columnName) && !FieldLists.BudgetResourceApplicable.ContainsField(columnName))
				{
					AddRowErrorTag(913733681u, ULSCat.msoulscat_PS_ProjectOperations, columnName, PSErrorID.ResourceFieldsInvalidForBudget);
					break;
				}
			}
			return;
		}
		if (!Resource.IsWorkResource(resType))
		{
			if (ProjectMain.FieldHasNewValue(row, "RES_CAN_LEVEL"))
			{
				AddRowErrorTag(913061224u, ULSCat.msoulscat_PS_ProjectOperations, "RES_CAN_LEVEL", PSErrorID.ResourceCannotSetCanLevelOnNonWorkResource);
			}
			if (ProjectMain.FieldHasNewValue(row, "WRES_EMAIL"))
			{
				AddRowErrorTag(913061225u, ULSCat.msoulscat_PS_ProjectOperations, "WRES_EMAIL", PSErrorID.ResourceNonWorkResourceWithEMailInvalid);
			}
		}
		if (Resource.IsCostResource(resType) && isNewProject)
		{
			AddRowErrorTag(913061221u, ULSCat.msoulscat_PS_ProjectOperations, "RES_TYPE", PSErrorID.ResourceCannotCreateCostResource);
		}
		if (Resource.IsMaterialResource(resType) && ProjectMain.FieldHasNewValue(row, "RES_OVT_RATE"))
		{
			AddRowErrorTag(913061223u, ULSCat.msoulscat_PS_ProjectOperations, "RES_OVT_RATE", PSErrorID.ResourceCannotSetRateOnMaterialResource);
		}
	}

	private void CacheStatusManagers(Guid[] managers)
	{
		Guid[] array = managers.Where((Guid m) => !_statusManagers.ContainsKey(m)).ToSet().ToArray();
		if (array.Length <= 0)
		{
			return;
		}
		DataSet dataSet = base.Context.Dal.Resource.ReadSpecifiedUserSummaries(PSDBUtility.GuidArrayToCommaDelimitedString(array));
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			Guid key = row.Field<Guid>("RES_UID");
			bool value = row["WRES_ACCOUNT"] != DBNull.Value;
			_statusManagers[key] = value;
		}
		array.Where((Guid m) => !_statusManagers.ContainsKey(m)).Apply(delegate(Guid m)
		{
			_statusManagers[m] = false;
		});
	}
}
