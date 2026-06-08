using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TaskPlanLinks : BusinessObject
{
	internal const int MAX_PLAN_ID_LENGTH = 255;

	internal virtual bool IsTaskPlanLinksFlightEnabled => Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_TaskLinkingToPlanApiSupport);

	internal virtual bool IsDbUpgraderPresent => TaskLinkingToPlanDatabaseUpgrade.IsInstalled(_context.Dal);

	public TaskPlanLinks(IPlatformContext context)
		: base(context)
	{
	}

	internal void ThrowIfTaskPlanLinksNotSupported()
	{
		bool isTaskPlanLinksFlightEnabled = IsTaskPlanLinksFlightEnabled;
		bool isDbUpgraderPresent = IsDbUpgraderPresent;
		if (!isTaskPlanLinksFlightEnabled || !isDbUpgraderPresent)
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(23597898u, ULSCat.msoulscat_PS_ProjectServerGeneral, ProjectUsageLogging.Action.Enter, ProjectUsageLogging.Entity.Project, "CSOM", string.Format("Attempt to access TaskPlanLinks with flight {0} and DB Upgrade {1}present", isTaskPlanLinksFlightEnabled ? "enabled" : "disabled", isDbUpgraderPresent ? string.Empty : "not "));
			throw new NotImplementedException();
		}
	}

	public TaskPlanLinksDataSet ReadTaskPlanLinksByTaskUids(Guid[] taskUids)
	{
		ThrowIfTaskPlanLinksNotSupported();
		if (taskUids == null)
		{
			throw new ArgumentNullException("taskUids");
		}
		ISet<Guid> set = taskUids.ToSet();
		if (set.Count != 0)
		{
			return _context.Dal.TaskPlanLink.ReadTaskPlanLinksByTaskUids(set);
		}
		return new TaskPlanLinksDataSet();
	}

	public TaskPlanLinksDataSet ReadTaskPlanLinksByProjectUids(Guid[] projUids)
	{
		ThrowIfTaskPlanLinksNotSupported();
		if (projUids == null)
		{
			throw new ArgumentNullException("projUids");
		}
		ISet<Guid> set = projUids.ToSet();
		if (set.Count != 0)
		{
			return _context.Dal.TaskPlanLink.ReadTaskPlanLinksByProjectUids(set);
		}
		return new TaskPlanLinksDataSet();
	}

	public void AddTaskPlanLink(TaskPlanLinksDataSet dataset)
	{
		ThrowIfTaskPlanLinksNotSupported();
		if (!ValidateInputDataSetAndGetAdds(dataset, out var adds))
		{
			throw new InvalidOperationException("Null or malformed dataset");
		}
		if (ValidateLinkPlanId(adds))
		{
			List<Guid> projUids = adds.Select((TaskPlanLinksDataSet.TaskPlanLinksRow linkRow) => (linkRow.RowState != DataRowState.Deleted) ? linkRow.PROJ_UID : ((Guid)linkRow["PROJ_UID", DataRowVersion.Original])).ToList();
			if (!CanManageTaskPlanLinks(_context, projUids))
			{
				_context.Error.AddGeneralErrorTag(23597899u, ULSCat.msoulscat_PS_ProjectSecurity, "Insufficient permissions to manage TaskPlanlinks on the requested Task", PSErrorID.GeneralSecurityAccessDenied);
			}
			else
			{
				CreateEntityLinks(adds);
			}
		}
	}

	public void DeleteTaskPlanLink(Guid projUid, Guid taskUid)
	{
		ThrowIfTaskPlanLinksNotSupported();
		if (!CanManageTaskPlanLinks(_context, new Guid[1] { projUid }))
		{
			_context.Error.AddGeneralErrorTag(23597900u, ULSCat.msoulscat_PS_ProjectSecurity, "Insufficient permissions to manage TaskPlanlinks on the requested Task", PSErrorID.GeneralSecurityAccessDenied);
			return;
		}
		DeleteEntityLinks(new Guid[1] { taskUid });
	}

	internal static bool ValidateInputDataSetAndGetAdds(TaskPlanLinksDataSet taskPlanLinksDS, out IEnumerable<TaskPlanLinksDataSet.TaskPlanLinksRow> adds)
	{
		adds = null;
		if (taskPlanLinksDS == null || taskPlanLinksDS.TaskPlanLinks == null)
		{
			return false;
		}
		TaskPlanLinksDataSet taskPlanLinksDataSet = (taskPlanLinksDS.GetChanges() as TaskPlanLinksDataSet) ?? new TaskPlanLinksDataSet();
		Dictionary<DataRowState, IEnumerable<TaskPlanLinksDataSet.TaskPlanLinksRow>> dictionary = (from row in taskPlanLinksDataSet.TaskPlanLinks.Rows.OfType<TaskPlanLinksDataSet.TaskPlanLinksRow>()
			group row by row.RowState).ToDictionary((IGrouping<DataRowState, TaskPlanLinksDataSet.TaskPlanLinksRow> grp) => grp.Key, (IGrouping<DataRowState, TaskPlanLinksDataSet.TaskPlanLinksRow> grp) => grp.AsEnumerable());
		if (dictionary.ContainsKey(DataRowState.Modified))
		{
			throw new NotSupportedException("Can only add TaskPlan links");
		}
		adds = (dictionary.TryGetValue(DataRowState.Added, out adds) ? adds.ToArray() : new TaskPlanLinksDataSet.TaskPlanLinksRow[0]);
		return true;
	}

	internal static bool CanManageTaskPlanLinks(IPlatformContext context, IEnumerable<Guid> projUids)
	{
		IDictionary<Guid, PermissionBitmask> projectPermissions = context.Security.GetProjectPermissions(projUids.ToSet());
		foreach (Guid projUid in projUids)
		{
			if (!projectPermissions.TryGetValue(projUid, out var value))
			{
				context.Error.AddGeneralErrorTag(23597901u, ULSCat.msoulscat_PS_ProjectSecurity, "Current user does not have rights to tasks in the project or the project itself, ProjectId:" + projUid, PSErrorID.GeneralSecurityAccessDenied);
				return false;
			}
			if (!value[PSSecurityCategoryPermission.CreateObjectLinks] && !value[PSSecurityCategoryPermission.SaveProject])
			{
				context.Error.AddGeneralErrorTag(23597902u, ULSCat.msoulscat_PS_ProjectSecurity, "Current user does not have rights to associate Plans to the tasks in the project: " + projUid, PSErrorID.GeneralSecurityAccessDenied);
				return false;
			}
		}
		return true;
	}

	private void CreateEntityLinks(IEnumerable<TaskPlanLinksDataSet.TaskPlanLinksRow> addRows)
	{
		_context.Dal.Transact(delegate
		{
			if (addRows != null && addRows.Any())
			{
				_context.Dal.TaskPlanLink.CreateTaskPlanLinks(addRows.Select((TaskPlanLinksDataSet.TaskPlanLinksRow row) => row.ToTaskPlanLinkInfoUdt()), out var status);
				if (!status)
				{
					throw new InvalidOperationException("Linking Plans to tasks failed since some Plans are already linked to other tasks");
				}
			}
		}, delegate
		{
			string name = $"Linking Plans to tasks failed since some Plans are already linked to other tasks";
			_context.Error.AddGeneralErrorTag(23597903u, ULSCat.msoulscat_PS_ProjectServerGeneral, name, PSErrorID.TaskPlanMultipleLinksNotPermitted);
		});
	}

	private void DeleteEntityLinks(Guid[] taskListUids)
	{
		if (taskListUids != null && taskListUids.Any())
		{
			_context.Dal.Transact(delegate
			{
				_context.Dal.TaskPlanLink.DeleteTaskPlanLinks(taskListUids.ToSet());
			}, delegate
			{
				string name = $"An error occured while deleting TaskPlanLink";
				_context.Error.AddGeneralErrorTag(23597904u, ULSCat.msoulscat_PS_ProjectServerGeneral, name, PSErrorID.DatabaseUndefinedError);
			});
		}
	}

	private bool ValidateLinkPlanId(IEnumerable<TaskPlanLinksDataSet.TaskPlanLinksRow> adds)
	{
		if (adds.Any((TaskPlanLinksDataSet.TaskPlanLinksRow row) => row.PLAN_UID.Length > 255))
		{
			string name = string.Format(CultureInfo.InvariantCulture, "PlanId exceeds max length of {0} characters", new object[1] { 255 });
			_context.AddGeneralErrorTag(23597905u, ULSCat.msoulscat_PS_ProjectServerGeneral, name, PSErrorID.TaskPlanLinkPlanIdExceedsMaxLength);
			return false;
		}
		if (adds.Any((TaskPlanLinksDataSet.TaskPlanLinksRow row) => string.Compare(row.PLAN_UID, HttpUtility.UrlEncode(row.PLAN_UID), StringComparison.Ordinal) != 0))
		{
			_context.AddGeneralErrorTag(23597906u, ULSCat.msoulscat_PS_ProjectServerGeneral, "PlanId cannot have URL unsafe characters", PSErrorID.GeneralInvalidCharacters);
			return false;
		}
		return true;
	}
}
