using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class ProjectRestorer : ProjectOperationsManager<EntityRestorer>
{
	private Guid _versionUid;

	private int _revisionNextSeed;

	private int _revisionNextRank;

	private IPlatformContext _context;

	private EntityRestorer frontEndRestorer => new EntityRestorer(ProjectDatabaseEntity.FrontEnd, _projectDal.RestoreProjectFrontEnd);

	private EntityRestorer localCustomFieldsRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectCustomField, _projectDal.RestoreProjectCustomFields);

	private EntityRestorer cfValuesRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectCustomFieldValue, _projectDal.RestoreProjectCustomFieldValues);

	private EntityRestorer calendarRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectCalendar, _projectDal.RestoreProjectCalendars);

	private EntityRestorer linksRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectLinks, _projectDal.RestoreProjectLinks);

	private EntityRestorer projResRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectResource, _projectDal.RestoreProjectResources);

	private EntityRestorer projResCfValuesRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectResourceCustomFieldValues, _projectDal.RestoreProjectResourceCustomFieldValues);

	private EntityRestorer projResBaselinesRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectResourceBaseline, _projectDal.RestoreProjectResourceBaselines);

	private EntityRestorer tasksRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectTask, _projectDal.RestoreProjectTasks);

	private EntityRestorer taskCfValuesRestorer => new EntityRestorer(ProjectDatabaseEntity.TaskCustomFieldValues, _projectDal.RestoreProjectTaskCustomFieldValues);

	private EntityRestorer taskBaselinesRestorer => new EntityRestorer(ProjectDatabaseEntity.TaskBaseline, _projectDal.RestoreProjectTaskBaselines);

	private EntityRestorer assignmentsRestorer => new EntityRestorer(ProjectDatabaseEntity.Assignment, _projectDal.RestoreProjectAssignments);

	private EntityRestorer assignmentCfValuesRestorer => new EntityRestorer(ProjectDatabaseEntity.AssignmentCustomFieldValues, _projectDal.RestoreProjectAssignmentCustomFieldValues);

	private EntityRestorer assignmentBaselineRestorer => new EntityRestorer(ProjectDatabaseEntity.AssignmentBaseline, _projectDal.RestoreProjectAssignmentBaselines);

	private EntityRestorer lookupTablesRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectLookupTable, _projectDal.RestoreProjectLookupTables);

	private EntityRestorer lookupTableMasksRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectLookupTableMask, _projectDal.RestoreProjectLookupTableMasks);

	private EntityRestorer lookupTableStructuresRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectLookupTableStructure, _projectDal.RestoreProjectLookupTableStructures);

	private EntityRestorer impactValueRestorer => new EntityRestorer(ProjectDatabaseEntity.ProjectImpactValues, _projectDal.RestoreProjectImpactValues);

	private EntityRestorer backendContainerRestorer
	{
		get
		{
			if (BackendContainersArchiveRestoreDatabaseUpgrade.IsInstalled(_context.Dal) && !KillSwitch.BackendContainersArchiveRestore_IsActivated)
			{
				return new EntityRestorer(ProjectDatabaseEntity.BackendContainers, _projectDal.RestoreProjectBackendContainers);
			}
			return new EntityRestorer(ProjectDatabaseEntity.BackendContainers, null);
		}
	}

	protected override IEnumerable<EntityRestorer> _entityOperations
	{
		get
		{
			HashSet<EntityRestorer> hashSet = new HashSet<EntityRestorer>();
			hashSet.Add(frontEndRestorer);
			hashSet.Add(localCustomFieldsRestorer);
			hashSet.Add(cfValuesRestorer);
			hashSet.Add(calendarRestorer);
			hashSet.Add(linksRestorer);
			hashSet.Add(projResRestorer);
			hashSet.Add(projResCfValuesRestorer);
			hashSet.Add(projResBaselinesRestorer);
			hashSet.Add(tasksRestorer);
			hashSet.Add(taskCfValuesRestorer);
			hashSet.Add(taskBaselinesRestorer);
			hashSet.Add(assignmentsRestorer);
			hashSet.Add(assignmentCfValuesRestorer);
			hashSet.Add(assignmentBaselineRestorer);
			hashSet.Add(impactValueRestorer);
			hashSet.Add(lookupTablesRestorer);
			hashSet.Add(lookupTableStructuresRestorer);
			hashSet.Add(lookupTableMasksRestorer);
			HashSet<EntityRestorer> hashSet2 = hashSet;
			if (WinProj.TaskBoardSupportEnabled(_context))
			{
				hashSet2.Add(backendContainerRestorer);
			}
			return hashSet2;
		}
	}

	private ProjectRestorer(IPlatformContext context, Guid projUid, Guid versionUid, int revisionNextSeed, int revisionNextRank)
		: base(context, DataStoreEnum.WorkingStore, projUid)
	{
		if (versionUid == Guid.Empty)
		{
			throw new ArgumentException("Invalid version", "versionUid");
		}
		_versionUid = versionUid;
		_revisionNextSeed = revisionNextSeed;
		_revisionNextRank = revisionNextRank;
		_context = context;
	}

	public static ProjectRestorer GetInstance(IPlatformContext context, Guid projUid, Guid versionUid, int revisionNextSeed, int revisionNextRank)
	{
		return new ProjectRestorer(context, projUid, versionUid, revisionNextSeed, revisionNextRank);
	}

	protected override void AddOperationMethodsToBatch()
	{
		_projectDal.RestoreProject(_batchRequest, _projectUid, _versionUid, _revisionNextSeed, _revisionNextRank);
		List<EntityRestorer> source = _entityOperations.OrderBy((EntityRestorer po) => po.TopologicalOrder).ToList();
		source.Where((EntityRestorer pso) => pso.RestoreMethod != null).Apply(delegate(EntityRestorer pso)
		{
			pso.RestoreMethod(_batchRequest, _projectUid, _versionUid);
		});
	}
}
