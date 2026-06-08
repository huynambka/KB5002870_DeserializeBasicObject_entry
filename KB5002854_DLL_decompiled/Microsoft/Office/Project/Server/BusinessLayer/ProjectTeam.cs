using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectTeam : IDisposable
{
	public class TaskAssignmentInfo
	{
		public IDictionary<Guid, Guid> Assignments { get; set; }

		public bool AnyActuals { get; set; }
	}

	private ProjectMain _project;

	private Guid _projectID;

	private ProjectDataSet _assignmentChangesDataset;

	private ProjectDataSet _assignmentResourcesDataset;

	private Hashtable _addedResources;

	private Hashtable _currentResources;

	private Hashtable _replacedResources;

	private Hashtable _deletedResources;

	private static int InvalidBookingType = -1;

	private bool _disposed;

	public ProjectTeam(ProjectMain project)
	{
		_project = project;
		_projectID = Guid.Empty;
		_addedResources = new Hashtable();
		_deletedResources = new Hashtable();
		_currentResources = new Hashtable();
		_replacedResources = new Hashtable();
	}

	private static int GetBookingType(ProjectTeamDataSet.ProjectTeamRow teamRow)
	{
		if (!teamRow.IsRES_BOOKING_TYPENull())
		{
			return teamRow.RES_BOOKING_TYPE;
		}
		return InvalidBookingType;
	}

	private void AddResource(ProjectTeamDataSet.ProjectTeamRow teamRow)
	{
		_addedResources[teamRow.NEW_RES_UID] = teamRow;
	}

	private void DeleteResource(Guid resourceID)
	{
		if (!_addedResources.ContainsKey(resourceID))
		{
			_deletedResources[resourceID] = null;
		}
	}

	private void RemoveInvalidResource(Guid resourceID)
	{
		if (_addedResources.ContainsKey(resourceID))
		{
			_addedResources.Remove(resourceID);
		}
		Guid[] array = new Guid[_replacedResources.Count];
		_replacedResources.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			if ((Guid)_replacedResources[array[i]] == resourceID)
			{
				_replacedResources.Remove(array[i]);
			}
		}
		Guid[] array2 = new Guid[_currentResources.Count];
		_currentResources.Keys.CopyTo(array2, 0);
		for (int j = 0; j < array2.Length; j++)
		{
			if (((ProjectTeamDataSet.ProjectTeamRow)_currentResources[array2[j]]).RES_UID == resourceID)
			{
				_currentResources.Remove(array2[j]);
			}
		}
	}

	private void ValidateAssignPermissions()
	{
		if (_addedResources == null || _addedResources.Count == 0)
		{
			return;
		}
		Guid[] array = _addedResources.Keys.OfType<Guid>().ToArray();
		Guid[] second = _project.GetSecurityWorkerObject().FilterUserObjectListPermission(PSSecurityCategoryPermission.AssignResource, PSSecurityObjectType.Resource, array);
		foreach (Guid item in array.Except(second))
		{
			_project.Context.Error.AddRowErrorTag(913060977u, ULSCat.msoulscat_PS_ProjectOperations, (DataRow)_addedResources[item], PSErrorID.GeneralSecurityAccessDenied, PSSecurityCategoryPermission.AssignResource);
			_project.Context.Error.AddArrayItemErrorTag(1052945u, ULSCat.msoulscat_PS_ProjectSecurity, item, "Project", PSErrorID.GeneralSecurityAccessDenied);
			RemoveInvalidResource(item);
		}
	}

	private void Validate(ProjectTeamDataSet dataset)
	{
		if (dataset.ProjectTeam.Count == 0)
		{
			return;
		}
		for (int i = 0; i < dataset.ProjectTeam.Count; i++)
		{
			if ((dataset.ProjectTeam[i].RowState & DataRowState.Deleted) == 0)
			{
				if (!dataset.ProjectTeam[i].IsRES_BOOKING_TYPENull() && !Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Resource.BookingType), dataset.ProjectTeam[i].RES_BOOKING_TYPE))
				{
					_project.Context.Error.AddRowErrorTag(913060978u, ULSCat.msoulscat_PS_ProjectOperations, dataset.ProjectTeam[i], "RES_BOOKING_TYPE", PSErrorID.ResourceBookingTypeInvalid);
				}
				if ((dataset.ProjectTeam[i].RowState & DataRowState.Modified) != 0 && !dataset.ProjectTeam[i].IsNEW_RES_UIDNull() && dataset.ProjectTeam[i].NEW_RES_UID == dataset.ProjectTeam[i].RES_UID)
				{
					_project.Context.Error.AddRowErrorTag(913060979u, ULSCat.msoulscat_PS_ProjectOperations, dataset.ProjectTeam[i], "RES_UID", PSErrorID.ProjectCannotReplaceResourceWithSelf);
				}
				if ((dataset.ProjectTeam[i].RowState & DataRowState.Added) != 0 && dataset.ProjectTeam[i].IsNEW_RES_UIDNull())
				{
					_project.Context.Error.AddRowErrorTag(913060980u, ULSCat.msoulscat_PS_ProjectOperations, dataset.ProjectTeam[i], "RES_UID", PSErrorID.ProjectResourceNotFound);
				}
				if (dataset.ProjectTeam[i].PROJ_UID != _projectID)
				{
					_project.Context.Error.AddRowErrorTag(913060981u, ULSCat.msoulscat_PS_ProjectOperations, dataset.ProjectTeam[i], PSErrorID.ProjectMultipleProjectsInvalid);
				}
			}
		}
	}

	private ProjectDataSet.ProjectResourceRow CreateResourceRow(ProjectDataSet dataset, Guid resourceID, int bookingType)
	{
		ProjectDataSet.ProjectResourceRow projectResourceRow = dataset.ProjectResource.FindByRES_UIDPROJ_UID(resourceID, _projectID);
		if (projectResourceRow == null)
		{
			projectResourceRow = dataset.ProjectResource.NewProjectResourceRow();
			projectResourceRow.PROJ_UID = _projectID;
			projectResourceRow.RES_UID = resourceID;
			dataset.ProjectResource.AddProjectResourceRow(projectResourceRow);
		}
		projectResourceRow.AcceptChanges();
		if (bookingType != InvalidBookingType)
		{
			projectResourceRow.RES_BOOKING_TYPE = bookingType;
		}
		return projectResourceRow;
	}

	private void SaveResourceBookingType(int revisionCounter)
	{
		double num = 1.0;
		ProjectDataSet dataset = new ProjectDataSet();
		Hashtable hashtable = (Hashtable)_addedResources.Clone();
		Hashtable localResources = GetLocalResources(hashtable);
		Guid[] array = new Guid[hashtable.Count];
		hashtable.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			if (!localResources.ContainsKey(array[i]) && hashtable.ContainsKey(array[i]))
			{
				hashtable.Remove(array[i]);
			}
		}
		if (hashtable.Count > 0)
		{
			ProjectMain.AddProjectColumns(dataset);
			num = _project.Context.Dal.Working.Project.GetLastResourceInsertInfo(_projectID);
		}
		foreach (Guid key in hashtable.Keys)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = CreateResourceRow(dataset, key, GetBookingType((ProjectTeamDataSet.ProjectTeamRow)hashtable[key]));
			num += 1.0;
			projectResourceRow["RES_OPTINDX"] = num;
		}
		foreach (Guid key2 in _currentResources.Keys)
		{
			CreateResourceRow(dataset, key2, GetBookingType((ProjectTeamDataSet.ProjectTeamRow)_currentResources[key2]));
		}
		_project.Context.Dal.Working.Project.SaveBookingType(dataset, revisionCounter);
	}

	private Hashtable GetLocalResources(Hashtable resources)
	{
		DataSet dataSet = _project.Context.Dal.Working.Project.CheckExistence("", _projectID);
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
		{
			if ((ProjectExistence.RowType)dataSet.Tables[0].Rows[i]["Type"] == ProjectExistence.RowType.Resource && resources.ContainsKey((Guid)dataSet.Tables[0].Rows[i]["UID"]))
			{
				Guid guid = (Guid)dataSet.Tables[0].Rows[i]["UID"];
				if (!hashtable.ContainsKey(guid))
				{
					hashtable[guid] = null;
				}
			}
		}
		return hashtable;
	}

	private void ValidateLocalResourcesExist()
	{
		Hashtable localResources = GetLocalResources(_currentResources);
		Guid[] array = new Guid[_currentResources.Count];
		_currentResources.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			if (!localResources.ContainsKey(array[i]))
			{
				_project.Context.Error.AddRowErrorTag(913060982u, ULSCat.msoulscat_PS_ProjectOperations, (DataRow)_currentResources[array[i]], "RES_UID", PSErrorID.ProjectResourceNotFound);
				_currentResources.Remove(array[i]);
			}
		}
	}

	private void ValidateEnterpriseResourcesExist()
	{
		string resUids = PSDBUtility.GuidArrayToCommaDelimitedString(_addedResources);
		ResourceDataSet resourceDataSet = _project.Context.Dal.Resource.ReadMinimalDataByUIDList(resUids);
		Hashtable hashtable = new Hashtable(resourceDataSet.Resources.Rows.Count);
		foreach (ResourceDataSet.ResourcesRow resource in resourceDataSet.Resources)
		{
			hashtable[resource.RES_UID] = resource;
		}
		Guid[] array = new Guid[_addedResources.Count];
		_addedResources.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			if (!hashtable.ContainsKey(array[i]))
			{
				_project.Context.Error.AddRowErrorTag(913060983u, ULSCat.msoulscat_PS_ProjectOperations, (DataRow)_addedResources[array[i]], "RES_UID", PSErrorID.ResourceNotFound);
				RemoveInvalidResource(array[i]);
				continue;
			}
			ResourceDataSet.ResourcesRow resourcesRow2 = (ResourceDataSet.ResourcesRow)hashtable[array[i]];
			if (resourcesRow2.RES_TYPE >= 100 || resourcesRow2.RES_TYPE == 1)
			{
				_project.Context.Error.AddRowErrorTag(929525106u, ULSCat.msoulscat_PS_ProjectOperations, resourcesRow2, "RES_UID", PSErrorID.ResourceUIDInvalid);
			}
		}
	}

	private static bool CanReplaceResource(int replacedType, int replacingType)
	{
		if (replacedType == replacingType || (replacedType == 20 && replacingType == 2) || (replacedType == 26 && replacingType == 25) || (replacedType == 22 && replacingType == 21) || (replacedType == 53 && replacingType == 50) || (replacedType == 54 && replacingType == 51) || (replacedType == 55 && replacingType == 52))
		{
			return true;
		}
		return false;
	}

	private void ValidateProperReplacement()
	{
		if (_replacedResources == null || _replacedResources.Count == 0)
		{
			return;
		}
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		foreach (Guid value in _replacedResources.Values)
		{
			hashtable[value] = null;
		}
		foreach (Guid key in _replacedResources.Keys)
		{
			hashtable2[key] = null;
		}
		string resUids = PSDBUtility.GuidArrayToCommaDelimitedString(hashtable);
		ResourceDataSet resourceDataSet = _project.Context.Dal.Resource.ReadMinimalDataByUIDList(resUids);
		DataSet resourceInfo = _project.Context.Dal.Working.Project.GetResourceInfo(_projectID, hashtable2.Keys.Cast<Guid>().ToSet());
		Hashtable hashtable3 = new Hashtable();
		if (resourceInfo != null && resourceInfo.Tables[0].Rows.Count > 0)
		{
			DataTable dataTable = resourceInfo.Tables[0];
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				hashtable3[dataTable.Rows[i]["RES_UID"]] = dataTable.Rows[i]["RES_TYPE"];
			}
		}
		Hashtable hashtable4 = new Hashtable();
		if (resourceDataSet != null && resourceDataSet.Tables[0].Rows.Count > 0)
		{
			DataTable dataTable2 = resourceDataSet.Tables[0];
			for (int j = 0; j < dataTable2.Rows.Count; j++)
			{
				hashtable4[dataTable2.Rows[j]["RES_UID"]] = dataTable2.Rows[j]["RES_TYPE"];
			}
		}
		Hashtable hashtable5 = (Hashtable)_replacedResources.Clone();
		foreach (Guid key2 in hashtable5.Keys)
		{
			if (hashtable4.Contains(_replacedResources[key2]) && hashtable3[key2] != null && hashtable4[_replacedResources[key2]] != null && !CanReplaceResource((short)hashtable3[key2], (int)hashtable4[_replacedResources[key2]]))
			{
				_project.Context.Error.AddRowErrorTag(896825961u, ULSCat.msoulscat_PS_ProjectOperations, (DataRow)_currentResources[key2], "RES_UID", PSErrorID.ResourceCannotChangeExistingResourceType);
				_replacedResources.Remove(key2);
			}
		}
	}

	private static bool AssignmentHasWork(ProjectDataSet.AssignmentRow assignmentRow)
	{
		if (!assignmentRow.IsASSN_ACT_WORKNull())
		{
			return assignmentRow.ASSN_ACT_WORK != 0.0;
		}
		return false;
	}

	public ProjectDataSet DetermineResourcesWithActuals(Guid projectUid, Hashtable resourceIDs, Hashtable actualIDs)
	{
		ProjectDataSet projectDataSet = new ProjectDataSet();
		if (resourceIDs.Count > 0)
		{
			projectDataSet = _project.Context.Dal.Working.Project.ReadAssignments(projectUid, resourceIDs.Keys.Cast<Guid>().ToSet());
		}
		ProjectDataSet.AssignmentDataTable assignment = projectDataSet.Assignment;
		for (int i = 0; i < assignment.Rows.Count; i++)
		{
			if (AssignmentHasWork(assignment[i]) && !actualIDs.ContainsKey(assignment[i].RES_UID))
			{
				actualIDs[assignment[i].RES_UID] = resourceIDs[assignment[i].RES_UID];
			}
		}
		return projectDataSet;
	}

	public IDictionary<Guid, TaskAssignmentInfo> GetAssignmentInfo(Guid projectUid)
	{
		ProjectDataSet projectDataSet = _project.Context.Dal.Working.Project.ReadAssignments(projectUid, null);
		return (from assnRow in projectDataSet.Assignment.Rows.OfType<ProjectDataSet.AssignmentRow>()
			group assnRow by assnRow.TASK_UID).ToDictionary((IGrouping<Guid, ProjectDataSet.AssignmentRow> grouping) => grouping.Key, (IGrouping<Guid, ProjectDataSet.AssignmentRow> grouping) => new TaskAssignmentInfo
		{
			Assignments = grouping.ToDictionary((ProjectDataSet.AssignmentRow assnRow) => assnRow.ASSN_UID, (ProjectDataSet.AssignmentRow assnRow) => assnRow.RES_UID),
			AnyActuals = grouping.Any(AssignmentHasWork)
		});
	}

	public void HandleAssignmentChanges()
	{
		Hashtable hashtable = new Hashtable(_replacedResources.Values.Count);
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		foreach (Guid key in _replacedResources.Keys)
		{
			hashtable[key] = null;
			if (!hashtable2.ContainsKey(_replacedResources[key]))
			{
				hashtable2[_replacedResources[key]] = null;
			}
		}
		if (hashtable2.Count > 0)
		{
			Guid[] array = new Guid[hashtable2.Count];
			hashtable2.Keys.CopyTo(array, 0);
			DataSet dataSet = _project.Context.Dal.Operational.Statusing.ReadEnterpriseResourcesForApprovalGrid(array.ToSet());
			if (dataSet != null && dataSet.Tables != null && 0 < dataSet.Tables.Count && dataSet.Tables[0] != null && dataSet.Tables[0].Rows != null)
			{
				for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
				{
					DataRow dataRow = dataSet.Tables[0].Rows[i];
					hashtable3[(Guid)dataRow["RES_UID"]] = ((dataRow["RES_DEF_ASSN_OWNER"] == DBNull.Value) ? _project.Context.ResId : ((Guid)dataRow["RES_DEF_ASSN_OWNER"]));
				}
			}
		}
		Hashtable hashtable4 = new Hashtable();
		ProjectDataSet projectDataSet = DetermineResourcesWithActuals(_projectID, hashtable, hashtable4);
		ProjectMain.AddProjectColumns(projectDataSet);
		ProjectDataSet.ProjectResourceDataTable projectResource = projectDataSet.ProjectResource;
		ProjectDataSet.AssignmentDataTable assignment = projectDataSet.Assignment;
		ProjectDataSet dataSet2 = new ProjectDataSet();
		_assignmentResourcesDataset = new ProjectDataSet();
		bool flag = false;
		for (int j = 0; j < assignment.Rows.Count; j++)
		{
			ProjectDataSet.AssignmentRow assignmentRow = assignment[j];
			if (hashtable4.ContainsKey(assignmentRow.RES_UID) && AssignmentHasWork(assignmentRow))
			{
				string rES_NAME = projectResource.FindByRES_UIDPROJ_UID(assignmentRow.RES_UID, assignmentRow.PROJ_UID).RES_NAME;
				_project.Context.Error.AddRowErrorTag(913060984u, ULSCat.msoulscat_PS_ProjectOperations, (DataRow)_currentResources[assignmentRow.RES_UID], "RES_UID", PSErrorID.ResourceHasActuals, rES_NAME);
				continue;
			}
			if (!flag)
			{
				ProjectMain.AddProjectColumns(_assignmentResourcesDataset);
				flag = true;
			}
			ProjectDataSet.AssignmentRow assignmentRow2 = _assignmentResourcesDataset.Assignment.NewAssignmentRow();
			assignmentRow2.PROJ_UID = assignmentRow.PROJ_UID;
			assignmentRow2.ASSN_UID = assignmentRow.ASSN_UID;
			assignmentRow2.TASK_UID = assignmentRow.TASK_UID;
			assignmentRow2.RES_UID = assignmentRow.RES_UID;
			_assignmentResourcesDataset.Assignment.AddAssignmentRow(assignmentRow2);
			assignmentRow2.AcceptChanges();
			assignmentRow2.RES_UID = (Guid)_replacedResources[assignmentRow.RES_UID];
			if (hashtable3.ContainsKey(assignmentRow2.RES_UID))
			{
				assignmentRow2.RES_UID_OWNER = (Guid)hashtable3[assignmentRow2.RES_UID];
			}
			ProjectDataSet.ProjectResourceRow projectResourceRow = CreateResourceRow(_assignmentResourcesDataset, assignmentRow.RES_UID, InvalidBookingType);
			projectResourceRow["CAL_UID"] = assignmentRow.RES_UID;
		}
		projectDataSet.Merge(dataSet2);
		if (Flighting.IsFlightEnabled(_project.Context, ExpFeatureId.ProjectServer_ScheduleWithPCS))
		{
			_assignmentChangesDataset = ProjectMain.GetDeltaFromDataset(projectDataSet, _project.Context, nullOutReadonly: false);
		}
		else
		{
			_assignmentChangesDataset = ProjectMain.GetDeltaFromDataset(projectDataSet, _project.Context, nullOutReadonly: true);
		}
		ArrayList arrayList = new ArrayList();
		foreach (Guid key2 in _deletedResources.Keys)
		{
			if (hashtable4.ContainsKey(key2))
			{
				arrayList.Add(key2);
			}
		}
		for (int k = 0; k < arrayList.Count; k++)
		{
			_deletedResources.Remove(arrayList[k]);
		}
	}

	private void DetermineAddedResources(ProjectTeamDataSet dataset)
	{
		for (int i = 0; i < dataset.ProjectTeam.Count; i++)
		{
			if ((dataset.ProjectTeam[i].RowState & DataRowState.Added) != 0)
			{
				AddResource(dataset.ProjectTeam[i]);
			}
			else if ((dataset.ProjectTeam[i].RowState & DataRowState.Modified) != 0)
			{
				_currentResources[dataset.ProjectTeam[i].RES_UID] = dataset.ProjectTeam[i];
				if (!dataset.ProjectTeam[i].IsNEW_RES_UIDNull())
				{
					_replacedResources[dataset.ProjectTeam[i].RES_UID] = dataset.ProjectTeam[i].NEW_RES_UID;
					AddResource(dataset.ProjectTeam[i]);
				}
			}
		}
	}

	private void DetermineDeletedResources(ProjectTeamDataSet dataset)
	{
		for (int i = 0; i < dataset.ProjectTeam.Count; i++)
		{
			if ((dataset.ProjectTeam[i].RowState & DataRowState.Deleted) != 0)
			{
				DeleteResource((Guid)dataset.ProjectTeam[i]["RES_UID", DataRowVersion.Original]);
			}
			else if ((dataset.ProjectTeam[i].RowState & DataRowState.Modified) != 0 && !dataset.ProjectTeam[i].IsNEW_RES_UIDNull())
			{
				PSErrorInfo[] rowErrors = _project.Context.Error.GetRowErrors(dataset.ProjectTeam[i]);
				if (rowErrors == null || rowErrors.Length == 0)
				{
					DeleteResource(dataset.ProjectTeam[i].RES_UID);
				}
			}
		}
	}

	private void SaveTeamChanges()
	{
		Project.AcquireNextRevisionCounter(_project.Context, _projectID, out var revRank, out var revCount);
		_project.Context.Dal.BeginTransaction();
		try
		{
			if (_addedResources.Count > 0)
			{
				_project.Context.Dal.Working.Project.AddEnterpriseResources(_projectID, _addedResources.Keys.Cast<Guid>().ToSet(), revCount);
			}
			SaveResourceBookingType(revCount);
			_project.Context.Dal.Working.Project.SaveAssignmentResource(_assignmentResourcesDataset, revCount);
		}
		catch (Exception)
		{
			_project.Context.Dal.RollbackTransaction();
			throw;
		}
		_project.Context.Dal.CommitTransaction();
		Project.SetCurrentProjectRevisionCounter(_project.Context, _projectID, revRank, revCount);
	}

	private void SaveSchedulingChanges(Guid projectUid, Guid sessionUid)
	{
		if (_deletedResources != null && _deletedResources.Count > 0)
		{
			int num = 0;
			Guid[] array = new Guid[_deletedResources.Count];
			foreach (Guid key in _deletedResources.Keys)
			{
				array[num++] = key;
			}
			_project.HandleDeleteFromProject(_projectID, array);
		}
		ProjectDataSet projectDataSet = (ProjectDataSet)_assignmentChangesDataset.GetChanges(DataRowState.Modified);
		if (projectDataSet != null)
		{
			_project.HandleProject(projectDataSet, projectUid, sessionUid, ProjectMain.SSPCalcMode.FullCalc, _project.Context.ResId, _project.Context.UserName, isNew: false, addColumns: false, ProjectMain.ProjectLocks.None);
		}
	}

	private void SaveChanges(Guid projectUid, Guid sessionUid)
	{
		SaveTeamChanges();
		SaveSchedulingChanges(projectUid, sessionUid);
	}

	internal void HandleUpdateProjectTeam(Guid projectUid, Guid sessionUid, ProjectTeamDataSet dataset)
	{
		ProjectMain.VerifyProjectCheckedOut(_project.Context, _project.Context.ResId, projectUid, DataStoreEnum.WorkingStore);
		if (!_project.Context.Error.HasErrors)
		{
			_projectID = projectUid;
			DetermineAddedResources(dataset);
			ValidateEnterpriseResourcesExist();
			ValidateLocalResourcesExist();
			ValidateProperReplacement();
			if (!_project.Context.Error.HasErrors)
			{
				DetermineDeletedResources(dataset);
				ValidateAssignPermissions();
				HandleAssignmentChanges();
				SaveChanges(projectUid, sessionUid);
			}
		}
	}

	public void UpdateProjectTeam(Guid projectUid, ProjectTeamDataSet dataset, Guid jobUID, Guid sessionUid)
	{
		_projectID = projectUid;
		Validate(dataset);
		if (!_project.Context.Error.HasErrors)
		{
			ProjectUpdateTeamMessage projectUpdateTeamMessage = null;
			ProjectQueueSender.ProcessMessage(message: (!Flighting.IsFlightEnabled(_project.Context, ExpFeatureId.ProjectServer_ScheduleWithPCS)) ? new ProjectUpdateTeamMessage(projectUid, dataset) : new ProjectUpdateTeamWithPCSMessage(projectUid, sessionUid, dataset), context: _project.Context, projectUid: projectUid, msgType: QueueConstants.QueueMsgType.ProjectUpdateTeam, jobTicket: new JobTicket(jobUID, _project.Context.TrackingId, projectUid));
		}
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_assignmentChangesDataset != null)
			{
				_assignmentChangesDataset.Dispose();
				_assignmentChangesDataset = null;
			}
			if (_assignmentResourcesDataset != null)
			{
				_assignmentResourcesDataset.Dispose();
				_assignmentResourcesDataset = null;
			}
		}
		_disposed = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
