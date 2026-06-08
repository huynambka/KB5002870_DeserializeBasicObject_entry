using System;
using System.Collections;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectSchedule
{
	private ProjectMain _project;

	public ProjectSchedule(ProjectMain project)
	{
		_project = project;
	}

	public static void PostDependencyDeleteFromSchedule(SchedulingEngineData _engineData, Hashtable _assignmentsPer, Hashtable deletedDependencyTasks)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (deletedDependencyTasks == null || deletedDependencyTasks.Count == 0)
		{
			return;
		}
		foreach (Guid key in deletedDependencyTasks.Keys)
		{
			if (!((IQueryGuid)_engineData.Tasks).Contains(key))
			{
				continue;
			}
			ITask val = _engineData.Tasks[key];
			val.Resume = val.Stop;
			if (_assignmentsPer == null || !_assignmentsPer.ContainsKey(key))
			{
				continue;
			}
			Guid[] array = (Guid[])((ArrayList)_assignmentsPer[key]).ToArray(typeof(Guid));
			Guid[] array2 = array;
			foreach (Guid guid2 in array2)
			{
				if (((IQueryGuid)_engineData.Assignments).Contains(guid2))
				{
					IAssignment val2 = _engineData.Assignments[guid2];
					val2.Resume = val2.Stop;
				}
			}
		}
	}

	public static void DeleteFromSchedule(SchedulingEngineData _engineData, Hashtable deletedEntities, Hashtable deletedDependencyTasks)
	{
		if (deletedEntities == null)
		{
			return;
		}
		deletedDependencyTasks?.Clear();
		foreach (Guid key in deletedEntities.Keys)
		{
			switch ((ProjectExistence.RowType)deletedEntities[key])
			{
			case ProjectExistence.RowType.Assignment:
				if (((IQueryGuid)_engineData.Assignments).Contains(key))
				{
					_engineData.Assignments.Delete(key);
				}
				break;
			case ProjectExistence.RowType.Dependency:
				if (!((IQueryGuid)_engineData.Dependencies).Contains(key))
				{
					break;
				}
				if (deletedDependencyTasks != null)
				{
					IDependency val = _engineData.Dependencies[key];
					if (((IQueryGuid)_engineData.Tasks).Contains(val.TaskGuid) && !deletedDependencyTasks.Contains(val.TaskGuid))
					{
						deletedDependencyTasks[val.TaskGuid] = null;
					}
				}
				_engineData.Dependencies.Delete(key);
				break;
			case ProjectExistence.RowType.Resource:
				if (((IQueryGuid)_engineData.Resources).Contains(key))
				{
					_engineData.Resources.Delete(key);
				}
				break;
			case ProjectExistence.RowType.Task:
				if (((IQueryGuid)_engineData.Tasks).Contains(key))
				{
					_engineData.Tasks.Delete(key);
				}
				break;
			}
		}
	}

	public ModificationData Schedule()
	{
		//IL_01a3: Expected O, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		Guid projectUid = _project.Existence.projectUid;
		_project.Context.Error.SendTraceTag(947092016u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Scheduling data.", projectUid);
		try
		{
			DeleteFromSchedule(_project.SchedulingData.EngineData, _project.Existence.deletedEntityUids, null);
			ISchedulingOptions val = (ISchedulingOptions)new SchedulingOptions();
			val.ResourceSubstitutionOptions.SubstituteResources = false;
			val.LevelingOptions.ClearLeveling = false;
			if (Project.IsProjectInVisibilityMode(_project.Context, projectUid))
			{
				val.CalculationOptions.FixedDates = true;
				val.CalculationOptions.CheckCycles = false;
				foreach (ITask item in (IEnumerable)_project.SchedulingData.EngineData.Tasks)
				{
					ITask val2 = item;
					if (!val2.IsFreeform)
					{
						val2.FreeformDuration = val2.Duration;
						val2.FreeformStart = val2.Start;
						val2.FreeformFinish = val2.Finish;
					}
				}
			}
			_project.SchedulingData.EngineData.SchedulingMethod = (SchedulingMethod)0;
			_project.Context.Error.SendTraceTag(947092017u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Data scheduled.", projectUid);
			return _project.SchedulingData.EngineData.ScheduleApply(val);
		}
		catch (InvalidReferenceException ex)
		{
			InvalidReferenceException e = ex;
			PSErrorID errorNum = SchedulingError(e);
			_project.Context.Error.AddGeneralErrorTag(913060972u, ULSCat.msoulscat_PS_ProjectOperations, "Project", errorNum);
			_project.Context.Error.SendTraceTag(947092018u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Data scheduled.", projectUid);
			return new ModificationData();
		}
		catch (Exception exception)
		{
			_project.Context.Error.SendTraceTag(947092019u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "SSP: Scheduling failed.", projectUid);
			_project.Context.Error.SendExceptionTag(913060976u, ULSCat.msoulscat_PS_ProjectOperations, exception);
			throw;
		}
	}

	private static PSErrorID SchedulingError(InvalidReferenceException e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I8
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I8
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I8
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I8
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I8
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I8
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SchedulingDataTypes type = e.Type;
		if ((long)type <= 8L)
		{
			if ((long)type <= 4L)
			{
				if ((long)type < 1L)
				{
					goto IL_0066;
				}
				switch (type - 1)
				{
				case 0:
					return PSErrorID.ProjectNotFound;
				case 1:
					return PSErrorID.TaskNotFound;
				case 3:
					return PSErrorID.ProjectResourceNotFound;
				case 2:
					goto IL_0066;
				}
			}
			if ((long)type == 8)
			{
				return PSErrorID.AssignmentNotFound;
			}
		}
		else
		{
			if ((long)type == 16)
			{
				return PSErrorID.CalendarNotFound;
			}
			if ((long)type == 32)
			{
				return PSErrorID.TaskLinkNotFound;
			}
		}
		goto IL_0066;
		IL_0066:
		return PSErrorID.GeneralInvalidValue;
	}
}
