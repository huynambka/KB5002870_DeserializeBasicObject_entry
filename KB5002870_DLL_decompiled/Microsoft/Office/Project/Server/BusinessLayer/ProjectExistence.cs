using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectExistence
{
	internal enum RowType
	{
		Project,
		Task,
		Assignment,
		Dependency,
		Resource,
		Calendar,
		Unknown
	}

	private ProjectMain _project;

	private bool _isNewData;

	private bool _fAllowAddEntRes;

	private Hashtable _taskHasCostResource;

	private Hashtable _assignmentHasCostResource;

	private static readonly PSErrorID[] ErrorAlreadyExists = new PSErrorID[6]
	{
		PSErrorID.ProjectAlreadyExists,
		PSErrorID.TaskAlreadyExists,
		PSErrorID.AssignmentAlreadyExists,
		PSErrorID.TaskLinkAlreadyExists,
		PSErrorID.ProjectResourceAlreadyExists,
		PSErrorID.CalendarAlreadyExists
	};

	private static readonly PSErrorID[] ErrorNotFound = new PSErrorID[6]
	{
		PSErrorID.ProjectNotFound,
		PSErrorID.TaskNotFound,
		PSErrorID.AssignmentNotFound,
		PSErrorID.TaskLinkNotFound,
		PSErrorID.ProjectResourceNotFound,
		PSErrorID.CalendarNotFound
	};

	public ProjectExistence(ProjectMain project)
	{
		_project = project;
	}

	public static int GetRowType(DataRow row)
	{
		return row.GetType().Name switch
		{
			"ProjectRow" => 0, 
			"TaskRow" => 1, 
			"AssignmentRow" => 2, 
			"ProjectResourceRow" => 4, 
			"DependencyRow" => 3, 
			"ProjectCustomFieldsRow" => 0, 
			"TaskCustomFieldsRow" => 1, 
			"ProjectResourceCustomFieldsRow" => 4, 
			"AssignmentCustomFieldsRow" => 2, 
			_ => throw new ArgumentException("Invalid row type", "row"), 
		};
	}

	private void AddError(DataRow row, PSErrorID error)
	{
		if (error != PSErrorID.NoError)
		{
			if (row != null)
			{
				_project.Context.Error.AddRowErrorTag(913060450u, ULSCat.msoulscat_PS_ProjectOperations, row, error);
			}
			else
			{
				_project.Context.Error.AddGeneralErrorTag(913060451u, ULSCat.msoulscat_PS_ProjectOperations, "Project", error);
			}
		}
	}

	private void CheckForValidProject(DataRow row, Guid projectUid)
	{
		if (projectUid == Guid.Empty)
		{
			_project.Context.Error.AddRowErrorTag(913060452u, ULSCat.msoulscat_PS_ProjectOperations, row, "PROJ_UID", PSErrorID.ProjectIDInvalid);
		}
		else if (_project.Existence.projectUid == Guid.Empty)
		{
			_project.Existence.projectUid = projectUid;
		}
		else if (_project.Existence.projectUid != projectUid)
		{
			_project.Context.Error.AddRowErrorTag(913060453u, ULSCat.msoulscat_PS_ProjectOperations, row, PSErrorID.ProjectMultipleProjectsInvalid);
		}
	}

	internal void ValidateAssignmentOwners(ProjectDataSet.AssignmentDataTable table)
	{
		if (table.Select("RES_UID_OWNER IS NOT NULL").Length == 0)
		{
			return;
		}
		Hashtable resourcesForAssignmentOwner = _project.Context.Dal.Working.Project.GetResourcesForAssignmentOwner();
		for (int i = 0; i < table.Rows.Count; i++)
		{
			if (!table[i].IsRES_UID_OWNERNull() && !table[i].RES_UID_OWNER.Equals(Guid.Empty) && (resourcesForAssignmentOwner.Count == 0 || !resourcesForAssignmentOwner.ContainsKey(table[i].RES_UID_OWNER)))
			{
				_project.Context.Error.AddRowErrorTag(947091570u, ULSCat.msoulscat_PS_ProjectOperations, table.Rows[i], "RES_UID_OWNER", PSErrorID.AssignmentInvalidOwner, table[i].RES_UID_OWNER);
			}
		}
	}

	internal void ValidateEnterpriseResources(ProjectDataSet.ProjectResourceDataTable resourceTable)
	{
		if (resourceTable.Rows.Count == 0)
		{
			return;
		}
		Hashtable hashtable = new Hashtable(resourceTable.Rows.Count);
		ArrayList arrayList = new ArrayList(resourceTable.Rows.Count);
		for (int i = 0; i < resourceTable.Rows.Count; i++)
		{
			hashtable[resourceTable[i].RES_UID] = resourceTable[i];
			arrayList.Add(resourceTable[i].RES_UID);
		}
		DataSet matchingResources = new Resource(_project.Context).GetMatchingResources(null, (Guid[])arrayList.ToArray(typeof(Guid)));
		if (matchingResources.Tables.Count <= 0)
		{
			return;
		}
		DataTable dataTable = matchingResources.Tables[0];
		foreach (DataRow row in dataTable.Rows)
		{
			if (row["RES_TYPE"] != DBNull.Value && ((_isNewData && !_fAllowAddEntRes) || (short)row["RES_TYPE"] >= 100 || (short)row["RES_TYPE"] == 1))
			{
				_project.Context.Error.AddRowErrorTag(929524850u, ULSCat.msoulscat_PS_ProjectOperations, (ProjectDataSet.ProjectResourceRow)hashtable[row["RES_UID"]], "RES_UID", PSErrorID.ResourceUIDInvalid);
			}
		}
	}

	internal void ValidateLocalAndEnterpriseResources(ProjectDataSet.ProjectResourceDataTable resourceTable)
	{
		if (resourceTable.Rows.Count == 0)
		{
			return;
		}
		Hashtable hashtable = new Hashtable(resourceTable.Rows.Count);
		ArrayList arrayList = new ArrayList(resourceTable.Rows.Count);
		for (int i = 0; i < resourceTable.Rows.Count; i++)
		{
			if (!resourceTable[i].IsRES_NAMENull())
			{
				hashtable[resourceTable[i].RES_NAME] = resourceTable[i];
				arrayList.Add(resourceTable[i].RES_NAME);
			}
		}
		if (arrayList.Count == 0)
		{
			return;
		}
		DataSet matchingResources = new Resource(_project.Context).GetMatchingResources((string[])arrayList.ToArray(typeof(string)), null);
		if (matchingResources.Tables.Count <= 0)
		{
			return;
		}
		DataTable dataTable = matchingResources.Tables[0];
		foreach (DataRow row in dataTable.Rows)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = (ProjectDataSet.ProjectResourceRow)hashtable[row["RES_NAME"]];
			if (row["RES_UID"] != DBNull.Value)
			{
				if ((Guid)row["RES_UID"] == projectResourceRow.RES_UID)
				{
					projectResourceRow["RES_IS_ENTERPRISE_RESOURCE"] = true;
					continue;
				}
				_project.Context.Error.AddRowErrorTag(913060454u, ULSCat.msoulscat_PS_ProjectOperations, projectResourceRow, "RES_UID", PSErrorID.rsResourceCannotAddLocalWithSameNameAsEnterprise, projectResourceRow.RES_NAME, row["RES_NAME"].ToString());
			}
		}
	}

	private void SaveIDForCheck(DataRow row, Guid entityUid, Guid projectUid, RowType rowType)
	{
		CheckForValidProject(row, projectUid);
		if (entityUid == Guid.Empty)
		{
			switch (rowType)
			{
			case RowType.Task:
				_project.Context.Error.AddRowErrorTag(913060455u, ULSCat.msoulscat_PS_ProjectOperations, row, "TASK_UID", PSErrorID.TaskIDInvalid);
				break;
			case RowType.Assignment:
				_project.Context.Error.AddRowErrorTag(913060456u, ULSCat.msoulscat_PS_ProjectOperations, row, "ASSN_UID", PSErrorID.AssignmentUidInvalid);
				break;
			case RowType.Dependency:
				_project.Context.Error.AddRowErrorTag(913060457u, ULSCat.msoulscat_PS_ProjectOperations, row, "LINK_UID", PSErrorID.GeneralDependencyUidInvalid);
				break;
			case RowType.Resource:
				_project.Context.Error.AddRowErrorTag(913060458u, ULSCat.msoulscat_PS_ProjectOperations, row, "RES_UID", PSErrorID.ResourceUIDInvalid);
				break;
			case RowType.Calendar:
				_project.Context.Error.AddRowErrorTag(913060459u, ULSCat.msoulscat_PS_ProjectOperations, row, "CAL_UID", PSErrorID.CalendarUidInvalid);
				break;
			}
		}
		if (_project.Existence.entityUids.Contains(entityUid))
		{
			_project.Context.Error.AddRowErrorTag(913060460u, ULSCat.msoulscat_PS_ProjectOperations, row, PSErrorID.GeneralDuplicateGUIDSpecified);
		}
		else
		{
			_project.Existence.entityUids[entityUid] = row;
		}
	}

	private static void SaveRefUidForCheck(DataRow row, Hashtable table, Guid entityUid)
	{
		if (!table.Contains(entityUid))
		{
			table[entityUid] = row;
		}
	}

	private static Hashtable GetExistenceResults(DataSet dataset)
	{
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < dataset.Tables[0].Rows.Count; i++)
		{
			hashtable[(Guid)dataset.Tables[0].Rows[i]["UID"]] = i;
		}
		return hashtable;
	}

	private bool HasMultipleProjects(DataSet dataset)
	{
		bool flag = false;
		int num = 0;
		foreach (DataRow row in dataset.Tables[0].Rows)
		{
			if ((int)row["Type"] == num)
			{
				if (flag)
				{
					return _project.Existence.projectUid != (Guid)row["PROJ_UID"];
				}
				flag = true;
				if (_project.Existence.projectUid != (Guid)row["PROJ_UID"])
				{
					return true;
				}
			}
		}
		return false;
	}

	private void CheckForUidsInResult(Hashtable ids, RowType rowType, Hashtable result, DataSet dataset)
	{
		PSErrorID pSErrorID = PSErrorID.NoError;
		int num = (int)rowType;
		foreach (Guid key in ids.Keys)
		{
			DataRow row = (DataRow)ids[key];
			if (rowType == RowType.Unknown)
			{
				num = GetRowType(row);
			}
			if (!result.ContainsKey(key))
			{
				pSErrorID = ErrorNotFound[num];
			}
			else
			{
				int num2 = (int)result[key];
				if (num2 == -1)
				{
					if (GetRowType((DataRow)_project.Existence.entityUids[key]) != num)
					{
						pSErrorID = ErrorNotFound[num];
					}
				}
				else if (_project.Existence.projectUid != (Guid)dataset.Tables[0].Rows[(int)result[key]]["PROJ_UID"] || num != (int)dataset.Tables[0].Rows[(int)result[key]]["Type"])
				{
					pSErrorID = ErrorNotFound[num];
				}
			}
			if (pSErrorID != PSErrorID.NoError)
			{
				AddError(row, pSErrorID);
				pSErrorID = PSErrorID.NoError;
			}
		}
	}

	private void CheckForUidsNotInResult(Hashtable ids, RowType rowType, Hashtable result, DataSet dataset)
	{
		int num = (int)rowType;
		foreach (Guid key in ids.Keys)
		{
			if (result.ContainsKey(key))
			{
				DataRow row = (DataRow)ids[key];
				if (rowType == RowType.Unknown)
				{
					num = GetRowType(row);
				}
				AddError(row, ErrorAlreadyExists[num]);
			}
		}
	}

	private DataSet GetEntityTypeInfoFromDatabase(Guid projectUid)
	{
		return _project.Context.Dal.Working.Project.CheckExistence(_project.Existence.projectName, projectUid);
	}

	private void CheckAssignments(ProjectDataSet.AssignmentDataTable table)
	{
		if (table.Rows.Count == 0)
		{
			return;
		}
		ProjectDataSet projectDataSet = _project.Context.Dal.Working.Project.ReadProject(_project.Existence.projectUid, 512);
		ProjectDataSet.AssignmentDataTable assignment = projectDataSet.Assignment;
		if (assignment == null || assignment.Rows.Count == 0)
		{
			return;
		}
		for (int i = 0; i < table.Rows.Count; i++)
		{
			DataRow[] array = assignment.Select(string.Concat("TASK_UID = '", table[i].TASK_UID, "'"));
			bool flag = false;
			for (int j = 0; j < array.Length; j++)
			{
				if ((Guid)array[j]["RES_UID"] == table[i].RES_UID)
				{
					flag = true;
					break;
				}
				if (!_isNewData && (Guid)array[j]["ASSN_UID"] == table[i].ASSN_UID)
				{
					flag = true;
					break;
				}
			}
			if (_isNewData)
			{
				if (flag)
				{
					AddError(table[i], ErrorAlreadyExists[2]);
				}
				if (!(table[i].RES_UID != ProjectMain.UnassignedGuid))
				{
					continue;
				}
				for (int k = 0; k < array.Length; k++)
				{
					if ((Guid)array[k]["RES_UID"] == ProjectMain.UnassignedGuid)
					{
						if (!_project.Existence.deletedEntityUids.ContainsKey(table[i].ASSN_UID))
						{
							_project.Existence.deletedEntityUids[(Guid)array[k]["ASSN_UID"]] = RowType.Assignment;
						}
						if (!_project.Existence.deletedAssignmentUids.ContainsKey(table[i].ASSN_UID))
						{
							_project.Existence.deletedAssignmentUids[(Guid)array[k]["ASSN_UID"]] = (Guid)array[k]["TASK_UID"];
						}
					}
				}
			}
			else if (!flag)
			{
				AddError(table[i], ErrorNotFound[2]);
			}
		}
	}

	private void CheckExistenceOfUids(Hashtable result, DataSet dataset)
	{
		if (HasMultipleProjects(dataset))
		{
			_project.Context.Error.AddGeneralErrorTag(913060462u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNameAlreadyExists, (_project.Existence.projectName != null) ? _project.Existence.projectName : "");
		}
		if (_project.Existence.entityUids.Count != 0)
		{
			if (_isNewData)
			{
				CheckForUidsNotInResult(_project.Existence.entityUids, RowType.Unknown, result, dataset);
			}
			else
			{
				CheckForUidsInResult(_project.Existence.entityUids, RowType.Unknown, result, dataset);
			}
		}
	}

	private void CheckExistenceOfRefUids(Hashtable result, DataSet dataset)
	{
		if (_project.Existence.taskRefUids.Count == 0 && _project.Existence.resourceRefUids.Count == 0 && _project.Existence.taskDepRefUids.Count == 0 && _project.Existence.calendarRefUids.Count == 0 && _project.Existence.customFieldsRefUids.Count == 0)
		{
			return;
		}
		if (_isNewData)
		{
			foreach (Guid key in _project.Existence.entityUids.Keys)
			{
				if (!result.ContainsKey(key))
				{
					result[key] = -1;
				}
			}
		}
		CheckForUidsInResult(_project.Existence.taskRefUids, RowType.Task, result, dataset);
		CheckForUidsInResult(_project.Existence.resourceRefUids, RowType.Resource, result, dataset);
		CheckForUidsInResult(_project.Existence.taskDepRefUids, RowType.Task, result, dataset);
		CheckForUidsInResult(_project.Existence.calendarRefUids, RowType.Calendar, result, dataset);
		CheckForUidsInResult(_project.Existence.customFieldsRefUids, RowType.Unknown, result, dataset);
	}

	private bool CheckExistenceOnDelete()
	{
		bool result = false;
		bool flag = false;
		DataSet entityTypeInfoFromDatabase = GetEntityTypeInfoFromDatabase(_project.Existence.projectUid);
		if (entityTypeInfoFromDatabase.Tables[0].Rows.Count == 0)
		{
			_project.Existence.deletedEntityUids.Clear();
			return result;
		}
		for (int i = 0; i < entityTypeInfoFromDatabase.Tables[0].Rows.Count; i++)
		{
			if ((Guid)entityTypeInfoFromDatabase.Tables[0].Rows[i]["PROJ_UID"] != _project.Existence.projectUid && !flag)
			{
				_project.Context.Error.AddGeneralErrorTag(913060463u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectMultipleProjectsInvalid);
				flag = true;
			}
			if ((RowType)entityTypeInfoFromDatabase.Tables[0].Rows[i]["Type"] == RowType.Project && _project.Existence.deletedEntityUids.ContainsKey((Guid)entityTypeInfoFromDatabase.Tables[0].Rows[i]["UID"]))
			{
				result = true;
			}
			if (_project.Existence.deletedEntityUids.ContainsKey((Guid)entityTypeInfoFromDatabase.Tables[0].Rows[i]["UID"]))
			{
				_project.Existence.deletedEntityUids.Remove((Guid)entityTypeInfoFromDatabase.Tables[0].Rows[i]["UID"]);
				_project.Existence.deletedEntityUids[(Guid)entityTypeInfoFromDatabase.Tables[0].Rows[i]["UID"]] = (RowType)entityTypeInfoFromDatabase.Tables[0].Rows[i]["Type"];
			}
		}
		foreach (Guid key in _project.Existence.deletedEntityUids.Keys)
		{
			if ((RowType)_project.Existence.deletedEntityUids[key] == RowType.Unknown)
			{
				_project.Context.Error.AddGeneralErrorTag(859205989u, ULSCat.msoulscat_PS_ProjectOperations, "Delete", PSErrorID.ProjectCannotDeleteItem, key.ToString(string.Empty, CultureInfo.InvariantCulture));
			}
		}
		return result;
	}

	private void DetermineIdsForNodeConsistency(DataSet taskIdsDataSet)
	{
		for (int i = 0; i < taskIdsDataSet.Tables[0].Rows.Count; i++)
		{
			if (!_project.Existence.entityUids.ContainsKey((Guid)taskIdsDataSet.Tables[0].Rows[i]["TASK_UID"]))
			{
				_project.Existence.entityUids[(Guid)taskIdsDataSet.Tables[0].Rows[i]["TASK_UID"]] = i;
			}
			if (!_project.Existence.deletedAssignmentUids.ContainsKey((Guid)taskIdsDataSet.Tables[0].Rows[i]["ASSN_UID"]))
			{
				_project.Existence.deletedAssignmentUids[(Guid)taskIdsDataSet.Tables[0].Rows[i]["ASSN_UID"]] = (Guid)taskIdsDataSet.Tables[0].Rows[i]["TASK_UID"];
			}
			if (!_project.Existence.deletedEntityUids.ContainsKey((Guid)taskIdsDataSet.Tables[0].Rows[i]["ASSN_UID"]))
			{
				_project.Existence.deletedEntityUids[(Guid)taskIdsDataSet.Tables[0].Rows[i]["ASSN_UID"]] = RowType.Assignment;
			}
		}
		foreach (Guid key in _project.Existence.deletedEntityUids.Keys)
		{
			if ((RowType)_project.Existence.deletedEntityUids[key] == RowType.Task && _project.Existence.entityUids.ContainsKey(key))
			{
				_project.Existence.entityUids.Remove(key);
			}
		}
	}

	private void DetermineLinksToBeDeleted(DataSet linksDeletedDataSet)
	{
		if (linksDeletedDataSet.Tables.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < linksDeletedDataSet.Tables[0].Rows.Count; i++)
		{
			if (!_project.Existence.deletedEntityUids.ContainsKey((Guid)linksDeletedDataSet.Tables[0].Rows[i]["LINK_UID"]))
			{
				_project.Existence.deletedEntityUids[(Guid)linksDeletedDataSet.Tables[0].Rows[i]["LINK_UID"]] = RowType.Dependency;
			}
		}
	}

	private BatchResultForQuery<DataSet>[] GetProjectSubTrees(ISqlBatchRequest batch)
	{
		Guid[] array = new Guid[_project.Existence.deletedEntityUids.Count];
		BatchResultForQuery<DataSet>[] array2 = new BatchResultForQuery<DataSet>[_project.Existence.deletedEntityUids.Count];
		_project.Existence.deletedEntityUids.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			Guid guid = array[i];
			if ((RowType)_project.Existence.deletedEntityUids[guid] == RowType.Task)
			{
				array2[i] = _project.Context.Dal.Working.Project.GetTaskSubTree(batch, _project.Existence.projectUid, guid);
			}
		}
		return array2;
	}

	private void CheckForDeletionOfSummaryTask(BatchResultForQuery<DataSet>[] subTreeData)
	{
		Guid[] array = new Guid[_project.Existence.deletedEntityUids.Count];
		_ = _project.Existence.deletedEntityUids.Count;
		_project.Existence.deletedEntityUids.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			if (subTreeData[i] == null)
			{
				continue;
			}
			DataSet dataSet = subTreeData[i].DataSet;
			if (dataSet.Tables.Count <= 0)
			{
				continue;
			}
			for (int j = 0; j < dataSet.Tables[0].Rows.Count; j++)
			{
				Guid guid = (Guid)dataSet.Tables[0].Rows[j]["TASK_UID"];
				if (!_project.Existence.deletedEntityUids.ContainsKey(guid))
				{
					_project.Existence.deletedEntityUids[guid] = RowType.Task;
				}
			}
		}
	}

	private void DetermineWhoHasCostResources(Guid projectUid)
	{
		DataSet costResourceInfo = _project.Context.Dal.Working.Project.GetCostResourceInfo(projectUid);
		if (costResourceInfo != null && costResourceInfo.Tables.Count == 2)
		{
			for (int i = 0; i < costResourceInfo.Tables[0].Rows.Count; i++)
			{
				_assignmentHasCostResource[costResourceInfo.Tables[0].Rows[i]["ASSN_UID"]] = string.Empty;
			}
			for (int j = 0; j < costResourceInfo.Tables[1].Rows.Count; j++)
			{
				_taskHasCostResource[costResourceInfo.Tables[1].Rows[j]["TASK_UID"]] = string.Empty;
			}
		}
	}

	internal bool CheckExistence(Guid projectUid, Guid[] entityGuids)
	{
		bool result = false;
		_project.Existence = new ProjectMain.ExistenceData();
		_project.Existence.projectUid = projectUid;
		if (entityGuids.Length == 0)
		{
			return result;
		}
		for (int i = 0; i < entityGuids.Length; i++)
		{
			if (!_project.Existence.deletedEntityUids.ContainsKey(entityGuids[i]))
			{
				_project.Existence.deletedEntityUids[entityGuids[i]] = RowType.Unknown;
			}
		}
		result = CheckExistenceOnDelete();
		if (result || _project.Context.Error.HasErrors)
		{
			switch (_project.Context.Dal.Working.Project.GetProjectType(_project.Existence.projectUid))
			{
			case -1:
				AddError(null, PSErrorID.ProjectNotFound);
				break;
			default:
				AddError(null, PSErrorID.ProjectCannotDelete);
				break;
			case 0:
			case 1:
				break;
			}
			return result;
		}
		if (_project.Existence.deletedEntityUids.Count != 0)
		{
			ISqlBatchRequest sqlBatchRequest = _project.Context.Dal.GetSqlBatchRequest("Check entity deletion");
			BatchResultForQuery<DataSet>[] projectSubTrees = GetProjectSubTrees(sqlBatchRequest);
			BatchResultForQuery<DataSet> taskIdsForNodeConsistency = _project.Context.Dal.Working.Project.GetTaskIdsForNodeConsistency(sqlBatchRequest, _project.Existence.projectUid, _project.Existence.deletedEntityUids.Keys.Cast<Guid>().ToSet());
			BatchResultForQuery<DataSet> deletedLinkList = _project.Context.Dal.Working.Project.GetDeletedLinkList(sqlBatchRequest, _project.Existence.projectUid, _project.Existence.deletedEntityUids.Keys.Cast<Guid>().ToSet());
			sqlBatchRequest.ProcessRequests();
			CheckForDeletionOfSummaryTask(projectSubTrees);
			DetermineIdsForNodeConsistency(taskIdsForNodeConsistency.DataSet);
			DetermineLinksToBeDeleted(deletedLinkList.DataSet);
		}
		else
		{
			AddError(null, PSErrorID.ProjectNotFound);
		}
		return result;
	}

	private void CheckExistenceCustomFields(ProjectDataSet dataset)
	{
		for (int i = 0; i < dataset.ProjectCustomFields.Count; i++)
		{
			CheckForValidProject(dataset.ProjectCustomFields[i], ProjectMain.SafeGetUid(dataset.ProjectCustomFields[i], "PROJ_UID"));
		}
		for (int j = 0; j < dataset.TaskCustomFields.Count; j++)
		{
			CheckForValidProject(dataset.TaskCustomFields[j], ProjectMain.SafeGetUid(dataset.TaskCustomFields[j], "PROJ_UID"));
			SaveRefUidForCheck(dataset.TaskCustomFields[j], _project.Existence.customFieldsRefUids, ProjectMain.SafeGetUid(dataset.TaskCustomFields[j], "TASK_UID"));
		}
		for (int k = 0; k < dataset.ProjectResourceCustomFields.Count; k++)
		{
			CheckForValidProject(dataset.ProjectResourceCustomFields[k], ProjectMain.SafeGetUid(dataset.ProjectResourceCustomFields[k], "PROJ_UID"));
			SaveRefUidForCheck(dataset.ProjectResourceCustomFields[k], _project.Existence.customFieldsRefUids, ProjectMain.SafeGetUid(dataset.ProjectResourceCustomFields[k], "RES_UID"));
		}
		for (int l = 0; l < dataset.AssignmentCustomFields.Count; l++)
		{
			CheckForValidProject(dataset.AssignmentCustomFields[l], ProjectMain.SafeGetUid(dataset.AssignmentCustomFields[l], "PROJ_UID"));
			SaveRefUidForCheck(dataset.AssignmentCustomFields[l], _project.Existence.customFieldsRefUids, ProjectMain.SafeGetUid(dataset.AssignmentCustomFields[l], "ASSN_UID"));
		}
	}

	internal void CheckExistence(ProjectDataSet dataset, bool isNew, bool fAllowAddEntRes)
	{
		Guid projectUid = ProjectMain.GetProjectUid(dataset);
		_project.Context.Error.SendTraceTag(947091572u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Entering CheckExistence.", projectUid);
		_isNewData = isNew;
		_fAllowAddEntRes = fAllowAddEntRes;
		_taskHasCostResource = new Hashtable();
		_assignmentHasCostResource = new Hashtable();
		DetermineWhoHasCostResources(projectUid);
		_project.Existence = new ProjectMain.ExistenceData();
		CheckExistence(dataset.Project);
		CheckExistence(dataset.Task);
		CheckExistence(dataset.ProjectResource);
		CheckExistence(dataset.Assignment);
		CheckExistence(dataset.Dependency);
		ValidateLocalAndEnterpriseResources(dataset.ProjectResource);
		ValidateEnterpriseResources(dataset.ProjectResource);
		ValidateAssignmentOwners(dataset.Assignment);
		CheckExistenceCustomFields(dataset);
		if (_project.Existence.projectUid == Guid.Empty)
		{
			_project.Context.Error.AddGeneralErrorTag(913060461u, ULSCat.msoulscat_PS_ProjectOperations, "Project", ErrorNotFound[0]);
		}
		else
		{
			DataSet entityTypeInfoFromDatabase = GetEntityTypeInfoFromDatabase(_project.Existence.projectUid);
			Hashtable existenceResults = GetExistenceResults(entityTypeInfoFromDatabase);
			CheckExistenceOfUids(existenceResults, entityTypeInfoFromDatabase);
			CheckExistenceOfRefUids(existenceResults, entityTypeInfoFromDatabase);
			existenceResults = null;
			entityTypeInfoFromDatabase = null;
		}
		CheckAssignments(dataset.Assignment);
		_project.Context.Error.SendTraceTag(947091573u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Exiting CheckExistence.", projectUid);
	}

	internal void CheckExistence(ProjectDataSet.ProjectDataTable table)
	{
		if (table.Rows.Count > 1)
		{
			_project.Context.Error.AddGeneralErrorTag(913060466u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectMultipleProjectsInvalid);
		}
		for (int i = 0; i < table.Rows.Count; i++)
		{
			SaveIDForCheck(table[i], table[i].PROJ_UID, table[i].PROJ_UID, RowType.Project);
			if (!table[i].IsPROJ_NAMENull())
			{
				_project.Existence.projectName = table[i].PROJ_NAME;
			}
			if (!table[i].IsCAL_UIDNull())
			{
				SaveRefUidForCheck(table[i], _project.Existence.calendarRefUids, table[i].CAL_UID);
			}
		}
	}

	internal void CheckExistence(ProjectDataSet.TaskDataTable table)
	{
		for (int i = 0; i < table.Rows.Count; i++)
		{
			if (_taskHasCostResource.ContainsKey(table[i].TASK_UID))
			{
				foreach (DataColumn column in table.Columns)
				{
					if (table[i][column] != DBNull.Value && column.ColumnName != "PROJ_UID" && column.ColumnName != "TASK_UID" && column.ColumnName != "TASK_LOCKDOWN_BY_MANAGER")
					{
						AddError(table[i], PSErrorID.ProjectCannotEditCostResource);
						break;
					}
				}
			}
			SaveIDForCheck(table[i], table[i].TASK_UID, table[i].PROJ_UID, RowType.Task);
			if (!table[i].IsAddAfterTaskUIDNull())
			{
				SaveRefUidForCheck(table[i], _project.Existence.taskRefUids, table[i].AddAfterTaskUID);
			}
			SaveRefUidForCheck(table[i], _project.Existence.taskRefUids, table[i].TASK_UID);
			if (!table[i].IsTASK_CAL_UIDNull())
			{
				SaveRefUidForCheck(table[i], _project.Existence.calendarRefUids, table[i].TASK_CAL_UID);
			}
		}
	}

	internal void CheckExistence(ProjectDataSet.AssignmentDataTable table)
	{
		Hashtable hashtable = new Hashtable(table.Rows.Count);
		for (int i = 0; i < table.Rows.Count; i++)
		{
			if (_assignmentHasCostResource.ContainsKey(table[i].ASSN_UID))
			{
				AddError(table[i], PSErrorID.ProjectCannotEditCostResource);
			}
			SaveIDForCheck(table[i], table[i].ASSN_UID, table[i].PROJ_UID, RowType.Assignment);
			SaveRefUidForCheck(table[i], _project.Existence.taskRefUids, table[i].TASK_UID);
			if (table[i].RES_UID != ProjectMain.UnassignedGuid)
			{
				SaveRefUidForCheck(table[i], _project.Existence.resourceRefUids, table[i].RES_UID);
				string key = table[i].TASK_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + table[i].RES_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
				if (hashtable.ContainsKey(key))
				{
					AddError(table[i], PSErrorID.AssignmentDuplicateSpecified);
				}
				else
				{
					hashtable[key] = string.Empty;
				}
			}
		}
	}

	internal void CheckExistence(ProjectDataSet.ProjectResourceDataTable table)
	{
		for (int i = 0; i < table.Rows.Count; i++)
		{
			SaveIDForCheck(table[i], table[i].RES_UID, table[i].PROJ_UID, RowType.Resource);
		}
	}

	internal void CheckExistence(ProjectDataSet.DependencyDataTable table)
	{
		for (int i = 0; i < table.Rows.Count; i++)
		{
			SaveIDForCheck(table[i], table[i].LINK_UID, table[i].PROJ_UID, RowType.Dependency);
			SaveRefUidForCheck(table[i], _project.Existence.taskDepRefUids, table[i].LINK_PRED_UID);
			SaveRefUidForCheck(table[i], _project.Existence.taskDepRefUids, table[i].LINK_SUCC_UID);
		}
	}
}
