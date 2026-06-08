using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ProjectArchiver : ProjectOperationsManager<EntityArchiver>
{
	private Guid _versionUid;

	private IPlatformContext _context;

	private EntityArchiver projectArchiver => new EntityArchiver(ProjectDatabaseEntity.Project, _projectDal.ArchiveProject, _projectDal.ArchiveRetentionDeleteProjects);

	private EntityArchiver frontEndArchiver => new EntityArchiver(ProjectDatabaseEntity.FrontEnd, _projectDal.ArchiveProjectFrontEnd, _projectDal.ArchiveRetentionDeleteProjectFrontEnd);

	private EntityArchiver localCustomFieldsArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectCustomField, _projectDal.ArchiveProjectCustomFields, _projectDal.ArchiveRetentionDeleteProjectCustomFields);

	private EntityArchiver cfValuesArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectCustomFieldValue, _projectDal.ArchiveProjectCustomFieldValues, _projectDal.ArchiveRetentionDeleteProjectCustomFieldValues);

	private EntityArchiver calendarArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectCalendar, _projectDal.ArchiveProjectCalendars, _projectDal.ArchiveRetentionDeleteProjectCalendars);

	private EntityArchiver linksArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectLinks, _projectDal.ArchiveProjectLinks, _projectDal.ArchiveRetentionDeleteProjectLinks);

	private EntityArchiver projResArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectResource, _projectDal.ArchiveProjectResources, _projectDal.ArchiveRetentionDeleteProjectResources);

	private EntityArchiver projResCfValuesArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectResourceCustomFieldValues, _projectDal.ArchiveProjectResourceCustomFieldValues, _projectDal.ArchiveRetentionDeleteProjectResourceCustomFieldValues);

	private EntityArchiver projResBaselinesArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectResourceBaseline, _projectDal.ArchiveProjectResourceBaselines, _projectDal.ArchiveRetentionDeleteProjectResourceBaselines);

	private EntityArchiver tasksArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectTask, _projectDal.ArchiveProjectTasks, _projectDal.ArchiveRetentionDeleteProjectTasks);

	private EntityArchiver taskCfValuesArchiver => new EntityArchiver(ProjectDatabaseEntity.TaskCustomFieldValues, _projectDal.ArchiveProjectTaskCustomFieldValues, _projectDal.ArchiveRetentionDeleteProjectTaskCustomFieldValues);

	private EntityArchiver taskBaselinesArchiver => new EntityArchiver(ProjectDatabaseEntity.TaskBaseline, _projectDal.ArchiveProjectTaskBaselines, _projectDal.ArchiveRetentionDeleteProjectTaskBaselines);

	private EntityArchiver assignmentsArchiver => new EntityArchiver(ProjectDatabaseEntity.Assignment, _projectDal.ArchiveProjectAssignments, _projectDal.ArchiveRetentionDeleteProjectAssignments);

	private EntityArchiver assignmentCfValuesArchiver => new EntityArchiver(ProjectDatabaseEntity.AssignmentCustomFieldValues, _projectDal.ArchiveProjectAssignmentCustomFieldValues, _projectDal.ArchiveRetentionDeleteProjectAssignmentCustomFieldValues);

	private EntityArchiver assignmentBaselineArchiver => new EntityArchiver(ProjectDatabaseEntity.AssignmentBaseline, _projectDal.ArchiveProjectAssignmentBaselines, _projectDal.ArchiveRetentionDeleteProjectAssignmentBaselines);

	private EntityArchiver lookupTablesArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectLookupTable, _projectDal.ArchiveProjectLookupTables, _projectDal.ArchiveRetentionDeleteProjectLookupTables);

	private EntityArchiver lookupTableMasksArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectLookupTableMask, _projectDal.ArchiveProjectLookupTableMasks, _projectDal.ArchiveRetentionDeleteProjectLookupTableMasks);

	private EntityArchiver lookupTableStructuresArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectLookupTableStructure, _projectDal.ArchiveProjectLookupTableStructures, _projectDal.ArchiveRetentionDeleteProjectLookupTableStructures);

	private EntityArchiver impactValueArchiver => new EntityArchiver(ProjectDatabaseEntity.ProjectImpactValues, _projectDal.ArchiveProjectImpactValues, _projectDal.ArchiveRetentionDeleteProjectImpactValues);

	private EntityArchiver backendContainerArchiver
	{
		get
		{
			if (BackendContainersArchiveRestoreDatabaseUpgrade.IsInstalled(_context.Dal) && !KillSwitch.BackendContainersArchiveRestore_IsActivated)
			{
				return new EntityArchiver(ProjectDatabaseEntity.BackendContainers, _projectDal.ArchiveProjectBackendContainers, _projectDal.ArchiveRetentionDeleteProjectBackendContainers);
			}
			return new EntityArchiver(ProjectDatabaseEntity.BackendContainers, null, null);
		}
	}

	protected override IEnumerable<EntityArchiver> _entityOperations
	{
		get
		{
			HashSet<EntityArchiver> hashSet = new HashSet<EntityArchiver>();
			hashSet.Add(projectArchiver);
			hashSet.Add(frontEndArchiver);
			hashSet.Add(localCustomFieldsArchiver);
			hashSet.Add(cfValuesArchiver);
			hashSet.Add(calendarArchiver);
			hashSet.Add(linksArchiver);
			hashSet.Add(projResArchiver);
			hashSet.Add(projResCfValuesArchiver);
			hashSet.Add(projResBaselinesArchiver);
			hashSet.Add(tasksArchiver);
			hashSet.Add(taskCfValuesArchiver);
			hashSet.Add(taskBaselinesArchiver);
			hashSet.Add(assignmentsArchiver);
			hashSet.Add(assignmentCfValuesArchiver);
			hashSet.Add(assignmentBaselineArchiver);
			hashSet.Add(impactValueArchiver);
			hashSet.Add(lookupTablesArchiver);
			hashSet.Add(lookupTableStructuresArchiver);
			hashSet.Add(lookupTableMasksArchiver);
			HashSet<EntityArchiver> hashSet2 = hashSet;
			if (WinProj.TaskBoardSupportEnabled(_context))
			{
				hashSet2.Add(backendContainerArchiver);
			}
			return hashSet2;
		}
	}

	protected ProjectArchiver(IPlatformContext context, Guid projUid, Guid versionUid)
		: base(context, DataStoreEnum.VersionsStore, projUid)
	{
		if (versionUid == Guid.Empty)
		{
			throw new ArgumentException("Invalid version", "versionUid");
		}
		_versionUid = versionUid;
		_context = context;
	}

	public static ProjectArchiver GetInstance(IPlatformContext context, Guid projUid, Guid versionUid)
	{
		return new ProjectArchiver(context, projUid, versionUid);
	}

	protected override void AddOperationMethodsToBatch()
	{
		List<EntityArchiver> source = _entityOperations.OrderBy((EntityArchiver po) => po.TopologicalOrder).ToList();
		source.Where((EntityArchiver pso) => pso.ArchiveMethod != null).Apply(delegate(EntityArchiver pso)
		{
			pso.ArchiveMethod(_batchRequest, _projectUid, _versionUid);
		});
	}
}
