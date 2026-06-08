using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectTemplate
{
	internal const string taskMappingTable = "TASK_MAPPING";

	internal const string originalCol = "original";

	internal const string mappedCol = "mapped";

	private ProjectMain _project;

	private Guid _projectID;

	private Hashtable _taskIDs;

	private Hashtable _resourceIDs;

	private HashSet<Guid> _entResourceIDs;

	private Hashtable _assignmentIDs;

	private ProjectDataSet _dataset;

	public ProjectTemplate(ProjectMain project)
	{
		_project = project;
	}

	public ProjectDataSet CreateProjectFromTemplate(Guid templateID, string projectName, bool checkPermissions)
	{
		_dataset = new Project(_project.Context).ReadProjectInternal(templateID, DataStoreEnum.WorkingStore, checkPermissions);
		if (_project.Context.Error.HasErrors)
		{
			return null;
		}
		if (_dataset == null || _dataset.Project.Rows.Count == 0 || _dataset.Project[0].PROJ_TYPE != 1)
		{
			_project.Context.Error.AddGeneralErrorTag(913060985u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectTemplateNotFound);
			return null;
		}
		_dataset.Project.Columns["PROJ_TYPE"].ReadOnly = false;
		ValidationBase validationBase = new ValidationBase(_project.Context);
		bool flag = validationBase.IsNameProperLength(projectName.Length, 255) || validationBase.IsNameValidChars(projectName, Microsoft.Office.Project.Server.Library.Project.InvalidCharacters(), checkForListSeparator: false);
		if (projectName == null && !flag)
		{
			_project.Context.Error.AddGeneralErrorTag(913060986u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNameInvalid, projectName);
			return null;
		}
		if (_dataset.Task.Rows.Count > 0)
		{
			_dataset.Task.Rows[0]["TASK_NAME"] = projectName;
		}
		CopyLocalCustomFieldDefinitions(templateID);
		for (int i = 0; i < _dataset.Tables.Count; i++)
		{
			Type type = _dataset.Tables[i].GetType();
			bool flag2 = type == typeof(ProjectDataSet.AssignmentDataTable);
			for (int j = 0; j < _dataset.Tables[i].Rows.Count; j++)
			{
				DataRow dataRow = _dataset.Tables[i].Rows[j];
				dataRow.AcceptChanges();
				dataRow.SetAdded();
				if (flag2)
				{
					_dataset.Tables[i].Columns["ASSN_START_DATE"].ReadOnly = false;
					_dataset.Tables[i].Columns["ASSN_FINISH_DATE"].ReadOnly = false;
					dataRow["ASSN_START_DATE"] = DBNull.Value;
					dataRow["ASSN_FINISH_DATE"] = DBNull.Value;
					_dataset.Tables[i].Columns["ASSN_START_DATE"].ReadOnly = true;
					_dataset.Tables[i].Columns["ASSN_FINISH_DATE"].ReadOnly = true;
					dataRow["ASSN_ACT_START"] = DBNull.Value;
					dataRow["ASSN_ACT_FINISH"] = DBNull.Value;
				}
			}
		}
		_dataset.Project[0].PROJ_NAME = projectName;
		_dataset.Project[0].PROJ_PROP_TITLE = projectName;
		_dataset.Project[0].SetProjectOwnerIDNull();
		CloneProject();
		return _dataset;
	}

	private void CopyLocalCustomFieldDefinitions(Guid templateID)
	{
		DataTable table = _project.Context.Dal.Project.ReadProjectsLocalCustomFieldDefinitionsTyped(templateID);
		_dataset.Tables.Add(table);
		DataSet dataSet = _project.Context.Dal.Project.ReadProjectLookupTablesSimpleByUidsTyped(null, templateID.ToString(string.Empty, CultureInfo.InvariantCulture));
		_dataset.Merge(dataSet);
	}

	private void ConvertProject()
	{
		ProjectDataSet.ProjectRow projectRow = _dataset.Project[0];
		projectRow.PROJ_UID = _projectID;
		if (!projectRow.IsCAL_UIDNull())
		{
			DataSet projectData = _project.Context.Dal.Operational.Project.GetProjectData(Guid.Empty, projectRow.CAL_UID, ProjectDataType.EnterpriseCalendar);
			if (projectData == null || projectData.Tables[0].Rows.Count != 1)
			{
				_dataset.Project.Columns["CAL_UID"].ReadOnly = false;
				projectRow.SetCAL_UIDNull();
			}
		}
		projectRow.PROJ_TYPE = 0;
	}

	private void ConvertTasks()
	{
		_taskIDs = new Hashtable(_dataset.Task.Rows.Count);
		DataTableCollection tables = _dataset.Tables;
		DataTable dataTable = tables.Add("TASK_MAPPING");
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(Guid);
		dataColumn.ColumnName = "original";
		dataTable.Columns.Add(dataColumn);
		dataColumn = new DataColumn();
		dataColumn.DataType = typeof(Guid);
		dataColumn.ColumnName = "mapped";
		dataTable.Columns.Add(dataColumn);
		for (int i = 0; i < _dataset.Task.Rows.Count; i++)
		{
			_taskIDs[_dataset.Task[i].TASK_UID] = PSUtility.NewSequentialUid();
			DataRow dataRow = dataTable.NewRow();
			dataRow["original"] = _dataset.Task[i].TASK_UID;
			dataRow["mapped"] = _taskIDs[_dataset.Task[i].TASK_UID];
			dataTable.Rows.Add(dataRow);
		}
		bool flag = _dataset.Task.Columns.Contains("TASK_IS_MANUAL") && _dataset.Task.Columns.Contains("TASK_SCHED_DUR");
		bool readOnly = _dataset.Task.Columns["TASK_PARENT_UID"].ReadOnly;
		_dataset.Task.Columns["TASK_PARENT_UID"].ReadOnly = false;
		bool readOnly2 = _dataset.Task.Columns["TASK_CAL_UID"].ReadOnly;
		_dataset.Task.Columns["TASK_CAL_UID"].ReadOnly = false;
		for (int j = 0; j < _dataset.Task.Rows.Count; j++)
		{
			ProjectDataSet.TaskRow taskRow = _dataset.Task[j];
			taskRow.PROJ_UID = _projectID;
			taskRow.TASK_UID = (Guid)_taskIDs[taskRow.TASK_UID];
			if (!taskRow.IsTASK_PARENT_UIDNull() && _taskIDs.ContainsKey(taskRow.TASK_PARENT_UID))
			{
				taskRow.TASK_PARENT_UID = (Guid)_taskIDs[taskRow.TASK_PARENT_UID];
			}
			if (!taskRow.IsTASK_IS_SUMMARYNull() && taskRow.TASK_IS_SUMMARY && !taskRow.IsTASK_DURNull() && (!flag || taskRow.IsTASK_IS_MANUALNull() || !taskRow.TASK_IS_MANUAL))
			{
				taskRow.SetTASK_DURNull();
				if (flag)
				{
					taskRow.SetTASK_SCHED_DURNull();
				}
			}
		}
		_dataset.Task.Columns["TASK_PARENT_UID"].ReadOnly = readOnly;
		_dataset.Task.Columns["TASK_CAL_UID"].ReadOnly = readOnly2;
	}

	private void ConvertResources()
	{
		_resourceIDs = new Hashtable(_dataset.ProjectResource.Rows.Count);
		_entResourceIDs = new HashSet<Guid>();
		for (int i = 0; i < _dataset.ProjectResource.Rows.Count; i++)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = _dataset.ProjectResource[i];
			projectResourceRow.PROJ_UID = _projectID;
			if (projectResourceRow.RES_IS_ENTERPRISE_RESOURCE)
			{
				_resourceIDs[projectResourceRow.RES_UID] = projectResourceRow.RES_UID;
				_entResourceIDs.Add(projectResourceRow.RES_UID);
			}
			else
			{
				Guid guid = PSUtility.NewSequentialUid();
				_resourceIDs[projectResourceRow.RES_UID] = guid;
				projectResourceRow.RES_UID = guid;
			}
		}
	}

	private void ConvertAssignments()
	{
		_assignmentIDs = new Hashtable(_dataset.Assignment.Rows.Count);
		for (int i = 0; i < _dataset.Assignment.Rows.Count; i++)
		{
			_assignmentIDs[_dataset.Assignment[i].ASSN_UID] = PSUtility.NewSequentialUid();
		}
		for (int j = 0; j < _dataset.Assignment.Rows.Count; j++)
		{
			ProjectDataSet.AssignmentRow assignmentRow = _dataset.Assignment[j];
			assignmentRow.PROJ_UID = _projectID;
			assignmentRow.ASSN_UID = (Guid)_assignmentIDs[assignmentRow.ASSN_UID];
			if (_taskIDs.ContainsKey(assignmentRow.TASK_UID))
			{
				assignmentRow.TASK_UID = (Guid)_taskIDs[assignmentRow.TASK_UID];
			}
			if (_resourceIDs.ContainsKey(assignmentRow.RES_UID))
			{
				assignmentRow.RES_UID = (Guid)_resourceIDs[assignmentRow.RES_UID];
			}
			if (!assignmentRow.IsRES_UID_OWNERNull() && !_entResourceIDs.Contains(assignmentRow.RES_UID))
			{
				assignmentRow["RES_UID_OWNER"] = DBNull.Value;
			}
		}
	}

	private void ConvertDependencies()
	{
		for (int i = 0; i < _dataset.Dependency.Rows.Count; i++)
		{
			ProjectDataSet.DependencyRow dependencyRow = _dataset.Dependency[i];
			dependencyRow.PROJ_UID = _projectID;
			dependencyRow.LINK_UID = PSUtility.NewSequentialUid();
			if (_taskIDs.ContainsKey(dependencyRow.LINK_PRED_UID))
			{
				dependencyRow.LINK_PRED_UID = (Guid)_taskIDs[dependencyRow.LINK_PRED_UID];
			}
			if (_taskIDs.ContainsKey(dependencyRow.LINK_SUCC_UID))
			{
				dependencyRow.LINK_SUCC_UID = (Guid)_taskIDs[dependencyRow.LINK_SUCC_UID];
			}
		}
	}

	private void ConvertProjectCustomFieldValues()
	{
		for (int i = 0; i < _dataset.ProjectCustomFields.Rows.Count; i++)
		{
			ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = _dataset.ProjectCustomFields[i];
			projectCustomFieldsRow.PROJ_UID = _projectID;
			projectCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
		}
	}

	private void ConvertLocalCustomFieldDefinitions()
	{
		DataTable dataTable = _dataset.Tables["LocalCustomFieldDefinitions"];
		if (dataTable != null)
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				DataRow dataRow = dataTable.Rows[i];
				dataRow["PROJ_UID"] = _projectID;
			}
		}
	}

	private void ConvertLocalLookUpTableDefinitions()
	{
		string[] array = new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" };
		string[] array2 = array;
		foreach (string name in array2)
		{
			DataTable dataTable = _dataset.Tables[name];
			if (dataTable == null)
			{
				continue;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				row["PROJ_UID"] = _projectID;
			}
		}
	}

	private void ConvertTaskCustomFields()
	{
		for (int i = 0; i < _dataset.TaskCustomFields.Rows.Count; i++)
		{
			ProjectDataSet.TaskCustomFieldsRow taskCustomFieldsRow = _dataset.TaskCustomFields[i];
			taskCustomFieldsRow.PROJ_UID = _projectID;
			taskCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			if (_taskIDs.ContainsKey(taskCustomFieldsRow.TASK_UID))
			{
				taskCustomFieldsRow.TASK_UID = (Guid)_taskIDs[taskCustomFieldsRow.TASK_UID];
			}
		}
	}

	private void ConvertResourceCustomFields()
	{
		int count = _dataset.ProjectResourceCustomFields.Rows.Count;
		if (count <= 0)
		{
			return;
		}
		bool flag = false;
		for (int num = count - 1; num >= 0; num--)
		{
			ProjectDataSet.ProjectResourceCustomFieldsRow projectResourceCustomFieldsRow = _dataset.ProjectResourceCustomFields[num];
			projectResourceCustomFieldsRow.PROJ_UID = _projectID;
			projectResourceCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			if (_resourceIDs.ContainsKey(projectResourceCustomFieldsRow.RES_UID))
			{
				projectResourceCustomFieldsRow.RES_UID = (Guid)_resourceIDs[projectResourceCustomFieldsRow.RES_UID];
			}
			else
			{
				projectResourceCustomFieldsRow.Delete();
				flag = true;
			}
		}
		if (flag)
		{
			_dataset.ProjectResourceCustomFields.AcceptChanges();
			count = _dataset.ProjectResourceCustomFields.Rows.Count;
			for (int i = 0; i < count; i++)
			{
				ProjectDataSet.ProjectResourceCustomFieldsRow projectResourceCustomFieldsRow2 = _dataset.ProjectResourceCustomFields[i];
				projectResourceCustomFieldsRow2.SetAdded();
			}
		}
	}

	private void ConvertAssignmentCustomFields()
	{
		int count = _dataset.AssignmentCustomFields.Rows.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			ProjectDataSet.AssignmentCustomFieldsRow assignmentCustomFieldsRow = _dataset.AssignmentCustomFields[num];
			assignmentCustomFieldsRow.PROJ_UID = _projectID;
			assignmentCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
			if (_assignmentIDs.ContainsKey(assignmentCustomFieldsRow.ASSN_UID))
			{
				assignmentCustomFieldsRow.ASSN_UID = (Guid)_assignmentIDs[assignmentCustomFieldsRow.ASSN_UID];
			}
			else
			{
				assignmentCustomFieldsRow.Delete();
			}
		}
	}

	private void CloneProject()
	{
		_projectID = PSUtility.NewSequentialUid();
		ConvertProject();
		ConvertTasks();
		ConvertResources();
		ConvertAssignments();
		ConvertDependencies();
		ConvertProjectCustomFieldValues();
		ConvertLocalCustomFieldDefinitions();
		ConvertLocalLookUpTableDefinitions();
		ConvertTaskCustomFields();
		ConvertResourceCustomFields();
		ConvertAssignmentCustomFields();
	}
}
