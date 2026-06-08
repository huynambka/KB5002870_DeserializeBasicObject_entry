using System;
using System.Collections;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class SchedulingDal : SchedulingDalBase
{
	private class HowToAssignInfo
	{
		public bool IsAdminProject;

		public bool ProtectActuals;

		public HowToAssignInfo(bool isAdminProject, bool protectActuals)
		{
			IsAdminProject = isAdminProject;
			ProtectActuals = protectActuals;
		}
	}

	private interface IReadSchedulingData
	{
		void ReadDirect();
	}

	private class Projects : IReadSchedulingData
	{
		private ProjectExternalData _extData;

		private SchedulingDal _dal;

		private int _isAdminProjectOrdinal;

		private int _protectActualsOrdinal;

		public Projects(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_extData = new ProjectExternalData();
			_extData.SubstituteResources = true;
			_extData.LevelEntireProject = true;
			_extData.LevelStart = AbsDateTime.BadDate;
			_extData.LevelEnd = AbsDateTime.BadDate;
			_extData.OptimizeForConstraint = false;
			_extData.Cost = 0L;
			_extData.Work = 0L;
		}

		private void GetOrdinals()
		{
			_isAdminProjectOrdinal = _dal.Reader.GetOrdinal("PROJ_ADMINPROJECT");
			_protectActualsOrdinal = _dal.Reader.GetOrdinal("PROJ_PROTECTED_ACTUALS_SYNCH");
		}

		private void Process()
		{
			bool isAdminProject = false;
			bool protectActuals = false;
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_isAdminProjectOrdinal))
			{
				isAdminProject = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(_isAdminProjectOrdinal);
			}
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_protectActualsOrdinal))
			{
				protectActuals = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(_protectActualsOrdinal);
			}
			_dal.HowToAssignInfoTable[_extData.Guid] = new HowToAssignInfo(isAdminProject, protectActuals);
			_dal.SchedulingData.Projects.Insert((IProject)(object)_extData);
		}

		public void ReadDirect()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Expected O, but got Unknown
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals((SchedulingDataTypes)1, 23);
			GetOrdinals();
			while (_dal.Reader.Read())
			{
				NewData();
				_extData.Guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_extData.CalendarGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[1]);
				_extData.Start = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[2]);
				_extData.Finish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[3]);
				_extData.Status = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[4]);
				_extData.TasksHonorConstraints = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[7]);
				_extData.MultipleCriticalPaths = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[8]);
				_extData.EditableActualCosts = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[17]);
				_extData.CriticalSlackLimit = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[9]);
				_extData.ScheduledFromStart = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[14]);
				_extData.DefaultCalendar = new BasicCalendar("", ((WebProjDataReader)_dal.Reader).GetStandardWeek(array[19]));
				if (_extData.DefaultCalendar.GetStandardWeekDayInfo(0) == null)
				{
					_extData.DefaultCalendar = (BasicCalendar)(object)CalendarBuilder.StandardCalendar();
				}
				Process();
			}
		}
	}

	private class Tasks : IReadSchedulingData
	{
		private TaskExternalData _extData;

		private SchedulingDal _dal;

		private int _taskLevelingCanSplitOrdinal;

		private int _taskDurationFormatOrdinal;

		private int _taskConstraintTypeOrdinal;

		private int _taskConstraintDateOrdinal;

		public Tasks(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			_extData = new TaskExternalData();
			_extData.Status = (TaskStatus)4;
			_extData.StartSlack = RelTime.Zero;
			_extData.FinishSlack = RelTime.Zero;
			_extData.GhostType = (GhostType)0;
			_extData.GhostProjectGuid = Guid.Empty;
			_extData.GhostTaskGuid = Guid.Empty;
		}

		private void GetOrdinals()
		{
			_taskLevelingCanSplitOrdinal = _dal.Reader.GetOrdinal("TASK_LEVELING_CAN_SPLIT");
			_taskDurationFormatOrdinal = _dal.Reader.GetOrdinal("TASK_SCHED_DUR_FMT");
			_taskConstraintTypeOrdinal = _dal.Reader.GetOrdinal("TASK_CONSTRAINT_TYPE");
			_taskConstraintDateOrdinal = _dal.Reader.GetOrdinal("TASK_CONSTRAINT_DATE");
		}

		private void Process()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_taskLevelingCanSplitOrdinal))
			{
				_extData.MaxTaskSplits = (((WebProjGenericDataReader)_dal.Reader).GetBoolean(_taskLevelingCanSplitOrdinal) ? 127 : 0);
			}
			else
			{
				_extData.MaxTaskSplits = 0;
			}
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_taskDurationFormatOrdinal))
			{
				_extData.IsDurationElapsed = Microsoft.Office.Project.Conversion.Utilities.DurationIsElapsed(((WebProjGenericDataReader)_dal.Reader).GetInt16(_taskDurationFormatOrdinal));
			}
			else
			{
				_extData.IsDurationElapsed = false;
			}
			if (_extData.IsDurationElapsed)
			{
				_extData.BasisType = (TaskBasis)2;
			}
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_taskConstraintTypeOrdinal))
			{
				_extData.Constraints = (TaskConstraint[])(object)new TaskConstraint[1] { ((WebProjDataReader)_dal.Reader).GetTaskConstraint(_taskConstraintTypeOrdinal, _taskConstraintDateOrdinal) };
			}
			_dal.SchedulingData.Tasks.Insert((ITask)(object)_extData);
		}

		public void ReadDirect()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_040e: Unknown result type (might be due to invalid IL or missing references)
			//IL_042d: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_046b: Unknown result type (might be due to invalid IL or missing references)
			//IL_048a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0506: Unknown result type (might be due to invalid IL or missing references)
			//IL_0525: Unknown result type (might be due to invalid IL or missing references)
			//IL_0544: Unknown result type (might be due to invalid IL or missing references)
			//IL_0715: Unknown result type (might be due to invalid IL or missing references)
			//IL_0734: Unknown result type (might be due to invalid IL or missing references)
			//IL_0753: Unknown result type (might be due to invalid IL or missing references)
			//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals((SchedulingDataTypes)2, 73);
			GetOrdinals();
			while (_dal.Reader.Read())
			{
				NewData();
				_extData.Guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_extData.ProjectGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[3]);
				_extData.CalendarGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[4]);
				_extData.Id = ((WebProjGenericDataReader)_dal.Reader).GetDouble(array[49]);
				_extData.Deadline = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[5]);
				_extData.Priority = ((WebProjGenericDataReader)_dal.Reader).GetInt16(array[6]);
				_extData.OutlineLevel = ((WebProjGenericDataReader)_dal.Reader).GetInt16(array[7]);
				_extData.ParentOutlineGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[8]);
				_extData.LevelingAdjustsAssignment = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[65]);
				_extData.Estimated = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[11]);
				_extData.IsOverallocated = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[12]);
				_extData.TaskType = ((WebProjDataReader)_dal.Reader).GetTaskType(array[47]);
				_extData.IgnoreResourceCalendar = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[14]);
				_extData.Duration = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[15]);
				_extData.ActualDuration = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[45]);
				_extData.RemainingDuration = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[59]);
				_extData.LevelingDelay = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[16]);
				_extData.ActualCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[18]);
				_extData.FixedCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[19]);
				_extData.Cost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[20]);
				_extData.ActualOvertimeCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[52]);
				_extData.OvertimeCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[55]);
				_extData.RemainingOvertimeCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[56]);
				_extData.RemainingCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[58]);
				_extData.FixedCostAccrual = ((WebProjDataReader)_dal.Reader).GetAccrual(array[21]);
				_extData.PercentComplete = ((WebProjGenericDataReader)_dal.Reader).GetInt16(array[22]);
				_extData.PercentWorkComplete = ((WebProjGenericDataReader)_dal.Reader).GetInt16(array[41]);
				_extData.Start = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[1]);
				_extData.Finish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[2]);
				_extData.EarlyStart = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[23]);
				_extData.EarlyFinish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[24]);
				_extData.LateStart = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[25]);
				_extData.LateFinish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[26]);
				_extData.PreleveledStart = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[27]);
				_extData.PreleveledFinish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[28]);
				_extData.ActualStart = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[29]);
				_extData.ActualFinish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[30]);
				_extData.Resume = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[31]);
				_extData.Stop = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[32]);
				_extData.CompleteThrough = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[50]);
				_extData.FreeSlack = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[36]);
				_extData.TotalSlack = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[37]);
				_extData.IsCritical = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[38]);
				_extData.EffortDriven = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[54]);
				_extData.Work = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[43]);
				_extData.ActualWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[46]);
				_extData.OvertimeWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[44]);
				_extData.ActualOvertimeWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[53]);
				_extData.RemainingOvertimeWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[57]);
				_extData.RemainingWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[60]);
				_extData.RegularWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[61]);
				_extData.BudgetWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[63]);
				_extData.BudgetCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[64]);
				_extData.AssignmentRollup = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[62]);
				_extData.IsFreeform = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[66]);
				_extData.IsActive = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[67]);
				_extData.FreeformStart = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[68]);
				_extData.FreeformFinish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[69]);
				_extData.FreeformDuration = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[70]);
				_extData.Rolledup = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[71]);
				_extData.External = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[72]);
				_extData.FinishSlack = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[35]);
				_extData.StartSlack = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[34]);
				Process();
			}
		}
	}

	private class Resources : IReadSchedulingData
	{
		private ResourceExternalData _extData;

		private SchedulingDal _dal;

		private int _resourceTypeOrdinal;

		private int _unitsOrdinal;

		private int _rateTableContourOrdinal;

		private int _calendarOrdinal;

		public Resources(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			_extData = new ResourceExternalData();
			_extData.Usage = (ResourceUsage)1;
			_extData.OutSource = false;
			_extData.Contour = null;
		}

		private void GetOrdinals()
		{
			_resourceTypeOrdinal = _dal.Reader.GetOrdinal("RES_TYPE");
			_unitsOrdinal = _dal.Reader.GetOrdinal("RES_AVAILABILITY");
			_rateTableContourOrdinal = _dal.Reader.GetOrdinal("RES_RATES_TABLE");
			_calendarOrdinal = _dal.Reader.GetOrdinal("CAL_UID");
		}

		private void Process()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_calendarOrdinal))
			{
				_extData.CalendarGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(_calendarOrdinal);
			}
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_resourceTypeOrdinal))
			{
				Microsoft.Office.Project.Server.Library.Resource.Type @int = (Microsoft.Office.Project.Server.Library.Resource.Type)((WebProjGenericDataReader)_dal.Reader).GetInt32(_resourceTypeOrdinal);
				_extData.Type = ProjectMain.GetSchedulingEngineResType(@int);
				_extData.IsBudget = ProjectMain.GetBudgetStateFromResType(@int);
			}
			else
			{
				_extData.Type = (ResourceType)0;
			}
			_extData.IsUnassigned = _extData.Guid == ProjectMain.UnassignedGuid;
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_rateTableContourOrdinal))
			{
				RateTableBuilder[] rateTableInfo = ((WebProjDataReader)_dal.Reader).GetRateTableInfo(_rateTableContourOrdinal);
				if (rateTableInfo != null && rateTableInfo.Length > 0)
				{
					_extData.CostRateTable = new Guid[rateTableInfo.Length];
					int num = 0;
					for (int i = 0; i < rateTableInfo.Length; i++)
					{
						if (rateTableInfo[i] != null)
						{
							CostRateTableExternalData val = rateTableInfo[i].ToRateTable();
							val.Guid = PSUtility.NewSequentialUid();
							ref Guid reference = ref _extData.CostRateTable[num++];
							reference = val.Guid;
							val.DefaultStandardRate = _extData.StandardRate;
							val.DefaultOvertimeRate = _extData.OvertimeRate;
							val.DefaultPerUseCost = _extData.CostPerUse;
							_dal.SchedulingData.RateTables.Insert((IRateTable)(object)val);
						}
						else
						{
							ref Guid reference2 = ref _extData.CostRateTable[num++];
							reference2 = Guid.Empty;
						}
					}
				}
			}
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_unitsOrdinal))
			{
				ByteArray byteArrayFromLongArray = ((WebProjGenericDataReader)_dal.Reader).GetByteArrayFromLongArray(_unitsOrdinal);
				_extData.Contour = ((WebProjDataReader)_dal.Reader).GetAvailabilityContour(byteArrayFromLongArray, _extData.MaxUnits);
			}
			_dal.SchedulingData.Resources.Insert((IResource)(object)_extData);
		}

		public void ReadDirect()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals((SchedulingDataTypes)4, 37);
			GetOrdinals();
			while (_dal.Reader.Read())
			{
				NewData();
				_extData.Guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_extData.Id = ((WebProjGenericDataReader)_dal.Reader).GetDouble(array[30]);
				_extData.MaxUnits = ((WebProjGenericDataReader)_dal.Reader).GetUnits(array[5]);
				_extData.CostPerUse = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[11]);
				_extData.StandardRate = ((WebProjGenericDataReader)_dal.Reader).GetCostRate(array[12]);
				_extData.OvertimeRate = ((WebProjGenericDataReader)_dal.Reader).GetCostRate(array[13]);
				_extData.AccrueAt = ((WebProjDataReader)_dal.Reader).GetAccrual(array[14]);
				_extData.CanLevel = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[16]);
				_extData.BudgetWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[31]);
				_extData.BudgetCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[32]);
				_extData.Start = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[34]);
				_extData.Finish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[35]);
				_extData.CalendarGuid = _extData.Guid;
				Process();
			}
		}
	}

	private class Assignments : IReadSchedulingData
	{
		private AssignmentExternalData _extData;

		private SchedulingDal _dal;

		private int _contourOrdinal;

		private int _demandRequestedOrdinal;

		private int _bookingTypeOrdinal;

		public Assignments(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			_extData = new AssignmentExternalData();
		}

		private void GetOrdinals()
		{
			_contourOrdinal = _dal.Reader.GetOrdinal("ASSN_CONTOUR_DATA");
			_demandRequestedOrdinal = _dal.Reader.GetOrdinal("ASSN_DEMAND_REQ");
			_bookingTypeOrdinal = _dal.Reader.GetOrdinal("ASSN_BOOKING_TYPE");
		}

		private HowToAssign DetermineHowToAssign(Guid projectGuid)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			HowToAssign result = (HowToAssign)0;
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_demandRequestedOrdinal))
			{
				result = (HowToAssign)((WebProjGenericDataReader)_dal.Reader).GetInt16(_demandRequestedOrdinal);
			}
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_bookingTypeOrdinal) && ((WebProjGenericDataReader)_dal.Reader).GetInt16(_bookingTypeOrdinal) == 2)
			{
				result = (HowToAssign)2;
			}
			if (_dal.HowToAssignInfoTable.ContainsKey(projectGuid))
			{
				HowToAssignInfo howToAssignInfo = (HowToAssignInfo)_dal.HowToAssignInfoTable[projectGuid];
				if (howToAssignInfo.IsAdminProject)
				{
					result = (HowToAssign)2;
				}
				if (howToAssignInfo.ProtectActuals)
				{
					result = (HowToAssign)2;
				}
			}
			return result;
		}

		private void Process()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			double units = _extData.Units;
			if (ReadContourData(_dal.Reader, _contourOrdinal, ref units, out var remainingWork, out var actualWork, out var acturalOvertimeWork, out var budgetWork, out var budgetCost, out var actualExceptions, out var _))
			{
				if (remainingWork == null)
				{
					_extData.Units = units;
					_extData.RemainingWorkContour = null;
				}
				else
				{
					_extData.RemainingWorkContour = remainingWork;
				}
				_extData.ActualWorkContour = ((actualWork != null) ? actualWork.ToFixedWorkContour(_extData.Start) : null);
				_extData.ActualOvertimeWorkContour = ((acturalOvertimeWork != null) ? acturalOvertimeWork.ToFixedWorkContour(_extData.Start) : null);
				_extData.BudgetWorkContour = budgetWork;
				_extData.BudgetCostContour = budgetCost;
				_extData.actualExceptions = actualExceptions;
				_extData.ActualContoursUseCalendars = true;
			}
			_extData.HowToAssign = DetermineHowToAssign(_extData.ProjectGuid);
			_dal.SchedulingData.Assignments.Insert((IAssignment)(object)_extData);
		}

		public void ReadDirect()
		{
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals((SchedulingDataTypes)8, 46);
			GetOrdinals();
			while (_dal.Reader.Read())
			{
				NewData();
				_extData.Guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_extData.ProjectGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[1]);
				_extData.TaskGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[2]);
				_extData.Work = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[7]);
				_extData.Delay = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[9]);
				_extData.Start = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[10]);
				_extData.Finish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[11]);
				_extData.CostRateTable = ((WebProjGenericDataReader)_dal.Reader).GetInt32(array[13]);
				_extData.Units = ((WebProjGenericDataReader)_dal.Reader).GetUnits(array[14]);
				_extData.ActualCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[15]);
				_extData.Cost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[16]);
				_extData.OvertimeWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[20]);
				_extData.PercentWorkComplete = ((WebProjGenericDataReader)_dal.Reader).GetInt16(array[21]);
				_extData.AssignedProjectGuid = _extData.ProjectGuid;
				_extData.RequestedProjectGuid = _extData.ProjectGuid;
				_extData.AssignedResourceGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[4]);
				_extData.RequestedResourceGuid = _extData.AssignedResourceGuid;
				_extData.ActualStart = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[25]);
				_extData.ActualFinish = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[26]);
				_extData.ActualOvertimeCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[27]);
				_extData.ActualOvertimeWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[28]);
				_extData.ActualWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[29]);
				_extData.OvertimeCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[30]);
				_extData.RemainingOvertimeCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[31]);
				_extData.RemainingOvertimeWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[32]);
				_extData.RemainingCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[33]);
				_extData.RemainingWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[34]);
				_extData.RegularWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[35]);
				_extData.Stop = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[36]);
				_extData.Resume = ((WebProjDataReader)_dal.Reader).GetAbsDateTime(array[37]);
				_extData.BudgetWork = ((WebProjGenericDataReader)_dal.Reader).GetWork(array[38]);
				_extData.BudgetCost = ((WebProjGenericDataReader)_dal.Reader).GetCost(array[39]);
				_extData.MaterialRateFormat = ((WebProjGenericDataReader)_dal.Reader).GetInt32(array[42]);
				_extData.SysIgnoreResourceCalendar = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[45]);
				Process();
			}
		}
	}

	private class Calendars : IReadSchedulingData
	{
		private CalendarExternalData _extData;

		private SchedulingDal _dal;

		private CalendarBuilder builder;

		private int _calInfoOrdinal;

		private int _isBaseCalendarOrdinal;

		private int _baseCalendarOrdinal;

		public Calendars(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData(CalendarExternalData defaultCalendar)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			_extData = new CalendarExternalData();
			NewCalendarBuilder(defaultCalendar);
		}

		private void GetOrdinals()
		{
			_calInfoOrdinal = _dal.Reader.GetOrdinal("CAL_INFO");
			_isBaseCalendarOrdinal = _dal.Reader.GetOrdinal("CAL_IS_BASE_CAL");
			_baseCalendarOrdinal = _dal.Reader.GetOrdinal("CAL_BASE_UID");
		}

		private void NewCalendarBuilder(CalendarExternalData defaultCalendar)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected O, but got Unknown
			bool boolean = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(_isBaseCalendarOrdinal);
			builder = new CalendarBuilder();
			if (boolean)
			{
				builder.BaseCalendar = defaultCalendar;
				return;
			}
			Guid guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(_baseCalendarOrdinal);
			if (guid == Guid.Empty)
			{
				builder.BaseCalendar = defaultCalendar;
			}
			else if (((IQueryGuid)_dal.SchedulingData.Calendars).Contains(guid))
			{
				builder.BaseCalendar = (CalendarExternalData)_dal.SchedulingData.Calendars[guid];
			}
		}

		private void Process(Guid guid)
		{
			WebProjDataReader.GetCalendarInfo(((WebProjGenericDataReader)_dal.Reader).GetByteArray(_calInfoOrdinal), builder);
			builder.ToCalendar().CopyTo((ICalendar)(object)_extData);
			_extData.Guid = guid;
			_dal.SchedulingData.Calendars.Insert((ICalendar)(object)_extData);
		}

		public void ReadDirect()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Expected O, but got Unknown
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals((SchedulingDataTypes)16, 2);
			GetOrdinals();
			CalendarExternalData defaultCalendar = null;
			IEnumerator enumerator = ((IEnumerable)_dal.SchedulingData.Projects).GetEnumerator();
			if (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				ProjectExternalData val = (ProjectExternalData)((current is ProjectExternalData) ? current : null);
				if (val != null)
				{
					defaultCalendar = new CalendarExternalData(PSUtility.NewSequentialUid(), val.DefaultCalendar);
				}
			}
			while (_dal.Reader.Read())
			{
				NewData(defaultCalendar);
				_extData.Guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				Process(_extData.Guid);
			}
		}
	}

	private class Dependencies : IReadSchedulingData
	{
		private DependencyExternalData _extData;

		private SchedulingDal _dal;

		private int _crossProjectOrdinal;

		public Dependencies(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			_extData = new DependencyExternalData();
		}

		private void GetOrdinals()
		{
			_crossProjectOrdinal = _dal.Reader.GetOrdinal("LINK_IS_CROSS_PROJ");
		}

		private void Process()
		{
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_crossProjectOrdinal) && ((WebProjGenericDataReader)_dal.Reader).GetBoolean(_crossProjectOrdinal) && ((IQueryGuid)_dal.SchedulingData.Tasks).Contains(_extData.PredecessorTaskGuid))
			{
				ITask val = _dal.SchedulingData.Tasks[_extData.PredecessorTaskGuid];
				val.GhostType = (GhostType)2;
			}
			_dal.SchedulingData.Dependencies.Insert((IDependency)(object)_extData);
		}

		public void ReadDirect()
		{
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals((SchedulingDataTypes)32, 8);
			GetOrdinals();
			LagType leadLagType = default(LagType);
			RelTime leadLagTime = default(RelTime);
			while (_dal.Reader.Read())
			{
				NewData();
				_extData.Guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_extData.ProjectGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[1]);
				_extData.TaskGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[2]);
				_extData.PredecessorProjectGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[3]);
				_extData.PredecessorTaskGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[4]);
				_extData.Type = (DependencyType)((WebProjGenericDataReader)_dal.Reader).GetInt32(array[7]);
				int @int = ((WebProjGenericDataReader)_dal.Reader).GetInt32(array[5]);
				int int2 = ((WebProjGenericDataReader)_dal.Reader).GetInt32(array[6]);
				ITask val = _dal.SchedulingData.Tasks[_extData.PredecessorTaskGuid];
				ITask val2 = _dal.SchedulingData.Tasks[_extData.TaskGuid];
				if (val != null && val2 != null)
				{
					WebProjDataReader.ConvertWinProjLagType(int2, @int, val2.Duration, ref leadLagType, ref leadLagTime);
					_extData.LeadLagType = leadLagType;
					_extData.LeadLagTime = leadLagTime;
					Process();
				}
			}
		}
	}

	private class ResourcePools : IReadSchedulingData
	{
		private ResourcePoolExternalData _extData;

		private SchedulingDal _dal;

		public ResourcePools(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			_extData = new ResourcePoolExternalData();
		}

		private void Process()
		{
			_dal.SchedulingData.ResourcePools.Insert((IResourcePool)(object)_extData);
		}

		public void ReadDirect()
		{
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals((SchedulingDataTypes)128, 2);
			while (_dal.Reader.Read())
			{
				NewData();
				_extData.Guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				Process();
			}
		}
	}

	private abstract class Skills : IReadSchedulingData
	{
		private SkillExternalData _extData;

		private SchedulingDal _dal;

		private ArrayList _skills;

		private Guid _referenceGuid;

		private int _skillGuidOrdinal;

		private int _refGuidOrdinal;

		protected Guid[] SkillGuids => (Guid[])_skills.ToArray(typeof(Guid));

		protected Guid Reference => _referenceGuid;

		protected SchedulingDal Dal => _dal;

		public Skills(SchedulingDal dal)
		{
			_dal = dal;
			_referenceGuid = Guid.Empty;
			_skills = new ArrayList();
		}

		private void NewData()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			_extData = new SkillExternalData();
		}

		private void GetOrdinals()
		{
			_skillGuidOrdinal = _dal.Reader.GetOrdinal("SKILL_UID");
			_refGuidOrdinal = _dal.Reader.GetOrdinal("REF_UID");
		}

		private void AddSkill(Guid skillGuid)
		{
			if (!(skillGuid == Guid.Empty))
			{
				_skills.Add(skillGuid);
				if (!((IQueryGuid)_dal.SchedulingData.Skills).Contains(skillGuid))
				{
					NewData();
					_extData.Guid = skillGuid;
					_dal.SchedulingData.Skills.Insert((ISkill)(object)_extData);
				}
			}
		}

		protected virtual void Process()
		{
			_skills.Clear();
		}

		public void ReadDirect()
		{
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			Guid empty = Guid.Empty;
			GetOrdinals();
			bool flag = _dal.Reader.Read();
			while (flag)
			{
				empty = ((WebProjGenericDataReader)_dal.Reader).GetGuid(_refGuidOrdinal);
				Guid guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(_skillGuidOrdinal);
				if (empty != _referenceGuid)
				{
					if (_referenceGuid != Guid.Empty)
					{
						Process();
					}
					_referenceGuid = empty;
				}
				AddSkill(guid);
				flag = _dal.Reader.Read();
			}
			if (_referenceGuid != Guid.Empty)
			{
				Process();
			}
		}
	}

	private class ResourceSkills : Skills
	{
		public ResourceSkills(SchedulingDal dal)
			: base(dal)
		{
		}

		protected override void Process()
		{
			if (((IQueryGuid)base.Dal.SchedulingData.Resources).Contains(base.Reference))
			{
				base.Dal.SchedulingData.Resources[base.Reference].Skills = base.SkillGuids;
			}
			base.Process();
		}
	}

	private class AssignmentSkills : Skills
	{
		public AssignmentSkills(SchedulingDal dal)
			: base(dal)
		{
		}

		protected override void Process()
		{
			if (((IQueryGuid)base.Dal.SchedulingData.Assignments).Contains(base.Reference))
			{
				base.Dal.SchedulingData.Assignments[base.Reference].Skills = base.SkillGuids;
			}
			base.Process();
		}
	}

	private class ProjectsNC : IReadSchedulingData
	{
		private Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Project _data;

		private SchedulingDal _dal;

		public ProjectsNC(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			_data = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Project();
		}

		private void Process()
		{
			_dal.NodeConsistencyData.Projects.Insert(_data);
		}

		public void ReadDirect()
		{
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals(NodeConsistencyDataTypes.Project, 10);
			while (_dal.Reader.Read())
			{
				NewData();
				_data.guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_data.dtCurrent = _dal.Reader.GetDateTime(array[1]);
				_data.minsPerDay = ((WebProjGenericDataReader)_dal.Reader).GetInt16(array[2]);
				_data.fMoveActualIfLater = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[3]);
				_data.fMoveRemainingToStatus = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[4]);
				_data.fMoveRemainingIfEarlier = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[5]);
				_data.fMoveActualToStatus = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[6]);
				_data.fNewTasksAreManual = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[7]);
				_data.taskType = (short)((WebProjGenericDataReader)_dal.Reader).GetInt16(array[8]);
				_data.firstDayOfWeek = ((WebProjGenericDataReader)_dal.Reader).GetInt16(array[9]);
				Process();
			}
		}
	}

	private class TasksNC : IReadSchedulingData
	{
		private Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task _data;

		private SchedulingDal _dal;

		private int _contourOrdinal;

		public TasksNC(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			_data = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task();
		}

		private void GetOrdinals()
		{
			_contourOrdinal = _dal.Reader.GetOrdinal("TASK_CONTOUR_DATA");
		}

		private void Process()
		{
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_contourOrdinal))
			{
				double num = 0.0;
				ByteArray byteArrayFromLongArray = ((WebProjGenericDataReader)_dal.Reader).GetByteArrayFromLongArray(_contourOrdinal);
				_data.hwdtb = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromWebProj.ToCturWork(((WebProjDataReader)_dal.Reader).GetRemainingWorkContour(((WebProjGenericDataReader)_dal.Reader).GetByteArrayFromContourData(byteArrayFromLongArray, _Pid_RemainingWorkTable), ref num));
				_data.hawdtb = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromWebProj.ToCturWork(((WebProjDataReader)_dal.Reader).GetActualWorkContour(((WebProjGenericDataReader)_dal.Reader).GetByteArrayFromContourData(byteArrayFromLongArray, _Pid_ActualWorkTable)));
			}
			_dal.NodeConsistencyData.Tasks.Insert(_data);
		}

		public void ReadDirect()
		{
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals(NodeConsistencyDataTypes.Task, 16);
			GetOrdinals();
			while (_dal.Reader.Read())
			{
				NewData();
				_data.guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_data.fSummary = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[1]);
				_data.fMilestone = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[3]);
				_data.durFormat = (short)((WebProjGenericDataReader)_dal.Reader).GetInt16(array[7]);
				_data.fCostIsValid = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[5]);
				_data.fNull = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[8]);
				_data.name = ((WebProjGenericDataReader)_dal.Reader).GetString(array[9]);
				_data.parentGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[4]);
				object value = ((WebProjDataReader)_dal.Reader).GetValue(array[10]);
				_data.freeformStartString = ((value is DBNull) ? null : ((string)value));
				value = ((WebProjDataReader)_dal.Reader).GetValue(array[11]);
				_data.freeformFinishString = ((value is DBNull) ? null : ((string)value));
				value = ((WebProjDataReader)_dal.Reader).GetValue(array[12]);
				_data.freeformDurationString = ((value is DBNull) ? null : ((string)value));
				_data.durFreeformFormat = (short)((WebProjGenericDataReader)_dal.Reader).GetInt16(array[13]);
				Process();
			}
		}
	}

	private class ResourcesNC : IReadSchedulingData
	{
		private Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Resource _data;

		private SchedulingDal _dal;

		private int _rateTableOrdinal;

		private int _isEntOrdinal;

		public ResourcesNC(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			_data = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Resource();
		}

		private void GetOrdinals()
		{
			_rateTableOrdinal = _dal.Reader.GetOrdinal("RES_RATES_TABLE");
			_isEntOrdinal = _dal.Reader.GetOrdinal("RES_IS_ENTERPRISE_RESOURCE");
		}

		private void Process()
		{
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_rateTableOrdinal))
			{
				ByteArray byteArray = ((WebProjGenericDataReader)_dal.Reader).GetByteArray(_rateTableOrdinal);
				if (byteArray != null)
				{
					_data.rateTableA = ByteArrayConvert.GetCostRateTable(byteArray, _Pid_RateTableA);
					_data.rateTableB = ByteArrayConvert.GetCostRateTable(byteArray, _Pid_RateTableB);
					_data.rateTableC = ByteArrayConvert.GetCostRateTable(byteArray, _Pid_RateTableC);
					_data.rateTableD = ByteArrayConvert.GetCostRateTable(byteArray, _Pid_RateTableD);
					_data.rateTableE = ByteArrayConvert.GetCostRateTable(byteArray, _Pid_RateTableE);
				}
			}
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_isEntOrdinal))
			{
				_data.isEnt = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(_isEntOrdinal);
			}
			_dal.NodeConsistencyData.Resources.Insert(_data);
		}

		public void ReadDirect()
		{
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals(NodeConsistencyDataTypes.Resource, 7);
			GetOrdinals();
			while (_dal.Reader.Read())
			{
				NewData();
				_data.guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_data.dtFrom = _dal.Reader.GetDateTime(array[1]);
				_data.dtTo = _dal.Reader.GetDateTime(array[2]);
				_data.bookingType = (short)((WebProjGenericDataReader)_dal.Reader).GetInt16(array[4]);
				_data.isTeam = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[5]);
				_data.fCostIsValid = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[3]);
				_data.defaultOwnerGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[6]);
				Process();
			}
		}
	}

	private class AssignmentsNC : IReadSchedulingData
	{
		private Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Assignment _data;

		private SchedulingDal _dal;

		private int _contourOrdinal;

		public AssignmentsNC(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData()
		{
			_data = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Assignment();
		}

		private void GetOrdinals()
		{
			_contourOrdinal = _dal.Reader.GetOrdinal("ASSN_CONTOUR_DATA");
		}

		private void Process()
		{
			if (((WebProjGenericDataReader)_dal.Reader).IsValidData(_contourOrdinal))
			{
				ByteArray byteArray = ((WebProjGenericDataReader)_dal.Reader).GetByteArray(_contourOrdinal);
				if (byteArray != null)
				{
					ByteArray byteArrayFromContourData = ((WebProjGenericDataReader)_dal.Reader).GetByteArrayFromContourData(byteArray, _Pid_ActualExceptions);
					if (byteArrayFromContourData != null)
					{
						_data.actualExcept = new ContourExceptions(((WebProjDataReader)_dal.Reader).GetCalendarExceptions(byteArrayFromContourData));
					}
					byteArrayFromContourData = ((WebProjGenericDataReader)_dal.Reader).GetByteArrayFromContourData(byteArray, _Pid_RemainingWorkExceptions);
					if (byteArrayFromContourData != null)
					{
						_data.remainingExcept = new ContourExceptions(((WebProjDataReader)_dal.Reader).GetCalendarExceptions(byteArrayFromContourData));
					}
					byteArrayFromContourData = ((WebProjGenericDataReader)_dal.Reader).GetByteArrayFromContourData(byteArray, 144u);
					if (byteArrayFromContourData != null)
					{
						_data.hcostActual = ByteArrayConvert.GetActualCostContour(byteArrayFromContourData);
					}
					byteArrayFromContourData = ((WebProjGenericDataReader)_dal.Reader).GetByteArrayFromContourData(byteArray, 652u);
					if (byteArrayFromContourData != null)
					{
						_data.rateCost = ByteArrayConvert.GetAssnCostRateTable(byteArrayFromContourData);
					}
				}
			}
			_dal.NodeConsistencyData.Assignments.Insert(_data);
		}

		public void ReadDirect()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals(NodeConsistencyDataTypes.Assignment, 6);
			GetOrdinals();
			while (_dal.Reader.Read())
			{
				NewData();
				_data.guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_data.levelingDelay = ((WebProjGenericDataReader)_dal.Reader).GetRelTime(array[1]);
				_data.fCostIsValid = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[2]);
				_data.mgrGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[3]);
				_data.mgrUpdated = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[4]);
				_data.ownerGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[5]);
				Process();
			}
		}
	}

	private class CalendarsNC : IReadSchedulingData
	{
		private Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar _data;

		private SchedulingDal _dal;

		private CalendarBuilder builder;

		private int _calInfoOrdinal;

		private int _isBaseCalendarOrdinal;

		private int _baseCalendarOrdinal;

		public CalendarsNC(SchedulingDal dal)
		{
			_dal = dal;
		}

		private void NewData(CalendarExternalData defaultCalendar)
		{
			_data = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar();
			NewCalendarBuilder(defaultCalendar);
		}

		private void GetOrdinals()
		{
			_calInfoOrdinal = _dal.Reader.GetOrdinal("CAL_INFO");
			_isBaseCalendarOrdinal = _dal.Reader.GetOrdinal("CAL_IS_BASE_CAL");
			_baseCalendarOrdinal = _dal.Reader.GetOrdinal("CAL_BASE_UID");
		}

		private void NewCalendarBuilder(CalendarExternalData defaultCalendar)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected O, but got Unknown
			bool boolean = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(_isBaseCalendarOrdinal);
			builder = new CalendarBuilder();
			if (boolean)
			{
				builder.BaseCalendar = defaultCalendar;
				return;
			}
			Guid guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(_baseCalendarOrdinal);
			if (guid == Guid.Empty)
			{
				builder.BaseCalendar = defaultCalendar;
			}
			else if (((IQueryGuid)_dal.SchedulingData.Calendars).Contains(guid))
			{
				builder.BaseCalendar = (CalendarExternalData)_dal.SchedulingData.Calendars[guid];
			}
		}

		private void Process(Guid guid)
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected O, but got Unknown
			_data.fIsResCal = _dal.NodeConsistencyData.Resources.Contains(guid);
			WebProjDataReader.GetCalendarInfo(((WebProjGenericDataReader)_dal.Reader).GetByteArray(_calInfoOrdinal), builder);
			_data.calInfo = (BasicCalendar)(object)builder.ToCalendar();
			_data.calInfo.BaseCalendarGuid = _data.baseCalGuid;
			_dal.NodeConsistencyData.Calendars.Insert(_data);
			if (!((IQueryGuid)_dal.SchedulingData.Calendars).Contains(guid))
			{
				CalendarExternalData val = new CalendarExternalData();
				builder.ToCalendar().CopyTo((ICalendar)(object)val);
				val.Guid = guid;
				_dal.SchedulingData.Calendars.Insert((ICalendar)(object)val);
			}
		}

		public void ReadDirect()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected O, but got Unknown
			_dal.Reader.CreateValues(_dal.Reader.FieldCount);
			int[] array = _dal.Ordinals(NodeConsistencyDataTypes.Calendar, 3);
			GetOrdinals();
			CalendarExternalData defaultCalendar = null;
			IEnumerator enumerator = ((IEnumerable)_dal.SchedulingData.Projects).GetEnumerator();
			if (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				ProjectExternalData val = (ProjectExternalData)((current is ProjectExternalData) ? current : null);
				if (val != null)
				{
					defaultCalendar = new CalendarExternalData(PSUtility.NewSequentialUid(), val.DefaultCalendar);
				}
			}
			while (_dal.Reader.Read())
			{
				NewData(defaultCalendar);
				_data.guid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[0]);
				_data.baseCalGuid = ((WebProjGenericDataReader)_dal.Reader).GetGuid(array[1]);
				_data.fIsBase = ((WebProjGenericDataReader)_dal.Reader).GetBoolean(array[2]);
				Process(_data.guid);
			}
		}
	}

	public const uint _Pid_RateCostTable = 652u;

	public const uint _Pid_ActualCostTable = 144u;

	private static readonly string _readSchedulingReadProjectDataStoredProc = "MSP_SSP_READ_SCHEDULING_PROJECT_DATA";

	private static readonly string _readSchedulingDataForSsp = "MSP_SSP_READ_SCHEDULING_DATA";

	private static readonly string _paramProjectUID = "@PROJ_UID";

	public static readonly int _invalidOrdinal = -1;

	public static readonly uint _Pid_RemainingWorkTable = 49u;

	public static readonly uint _Pid_ActualWorkTable = 50u;

	public static readonly uint _Pid_ActualOvertimeWorkTable = 51u;

	public static readonly uint _Pid_ActualExceptions = 87u;

	public static readonly uint _Pid_RemainingWorkExceptions = 635u;

	public static readonly uint _Pid_BudgetWorkTable = 671u;

	public static readonly uint _Pid_BudgetCostTable = 672u;

	public static readonly uint _Pid_RateTableA = 61u;

	public static readonly uint _Pid_RateTableB = 62u;

	public static readonly uint _Pid_RateTableC = 63u;

	public static readonly uint _Pid_RateTableD = 64u;

	public static readonly uint _Pid_RateTableE = 65u;

	private Schema _schema;

	private Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Schema _schemaNC;

	private Hashtable _tableHowToAssignInfo;

	private SchedulingEngineData _schedulingData;

	private NodeConsistencyData _nodeConsistencyData;

	private WebProjIProjectServerDataReader _reader;

	public Hashtable HowToAssignInfoTable => _tableHowToAssignInfo;

	private SchedulingEngineData SchedulingData => _schedulingData;

	private NodeConsistencyData NodeConsistencyData => _nodeConsistencyData;

	private WebProjIProjectServerDataReader Reader => _reader;

	internal SchedulingDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		_schema = new Schema();
		_schemaNC = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Schema();
		_tableHowToAssignInfo = new Hashtable();
	}

	private void ReadSchedulingData(IProjectServerDataReader reader)
	{
		Hashtable hashtable = new Hashtable();
		Projects value = new Projects(this);
		hashtable["ProjectTable"] = value;
		hashtable["TaskTable"] = new Tasks(this);
		hashtable["ResourceTable"] = new Resources(this);
		hashtable["AssignmentTable"] = new Assignments(this);
		Calendars value2 = new Calendars(this);
		hashtable["CalendarTable"] = value2;
		hashtable["DependencyTable"] = new Dependencies(this);
		hashtable["ResourcePoolTable"] = new ResourcePools(this);
		hashtable["ResourceSkillTable"] = new ResourceSkills(this);
		hashtable["AssignmentSkillTable"] = new AssignmentSkills(this);
		_reader = new WebProjIProjectServerDataReader(reader);
		do
		{
			string name = _reader.GetName(0);
			if (hashtable.ContainsKey(name))
			{
				if (!_reader.NextResult())
				{
					break;
				}
				((IReadSchedulingData)hashtable[name]).ReadDirect();
			}
		}
		while (_reader.NextResult());
		_reader.Close();
	}

	public SchedulingEngineData LoadProjectData(Guid projectID)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		_schedulingData = new SchedulingEngineData();
		IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader(_readSchedulingReadProjectDataStoredProc, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUID, projectID, DbType.Guid, ParameterDirection.Input));
		try
		{
			ReadSchedulingData(projectServerDataReader);
		}
		finally
		{
			projectServerDataReader?.Close();
		}
		return _schedulingData;
	}

	private int[] Ordinals(SchedulingDataTypes type, int count)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int[] array = new int[count];
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < _reader.FieldCount; i++)
		{
			hashtable[_reader.GetName(i)] = i;
		}
		for (int j = 0; j < count; j++)
		{
			SchedulingDataAttribute val = _schema.Attribute(type, j);
			if (hashtable.ContainsKey(val.SqlName))
			{
				array[val.Ordinal] = (int)hashtable[val.SqlName];
			}
			else
			{
				array[val.Ordinal] = _invalidOrdinal;
			}
		}
		return array;
	}

	private int[] Ordinals(NodeConsistencyDataTypes type, int count)
	{
		int[] array = new int[count];
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < _reader.FieldCount; i++)
		{
			hashtable[_reader.GetName(i)] = i;
		}
		for (int j = 0; j < count; j++)
		{
			NodeConsistencyDataAttribute nodeConsistencyDataAttribute = _schemaNC.Attribute(type, j);
			if (hashtable.ContainsKey(nodeConsistencyDataAttribute.SqlName))
			{
				array[nodeConsistencyDataAttribute.Ordinal] = (int)hashtable[nodeConsistencyDataAttribute.SqlName];
			}
			else
			{
				array[nodeConsistencyDataAttribute.Ordinal] = _invalidOrdinal;
			}
		}
		return array;
	}

	private static bool ReadContourData(WebProjIProjectServerDataReader reader, int ordinal, ref double units, out WorkContour remainingWork, out WorkContour actualWork, out WorkContour acturalOvertimeWork, out FixedWorkContour budgetWork, out FixedCostContour budgetCost, out SimpleDateTimeException[] actualExceptions, out SimpleDateTimeException[] remainingExceptions)
	{
		if (!((WebProjGenericDataReader)reader).IsValidData(ordinal))
		{
			remainingWork = null;
			actualWork = null;
			acturalOvertimeWork = null;
			budgetWork = null;
			budgetCost = null;
			actualExceptions = null;
			remainingExceptions = null;
			return false;
		}
		ByteArray byteArray = ((WebProjGenericDataReader)reader).GetByteArray(ordinal);
		remainingWork = ((WebProjDataReader)reader).GetRemainingWorkContour(((WebProjGenericDataReader)reader).GetByteArrayFromContourData(byteArray, _Pid_RemainingWorkTable), ref units);
		actualWork = ((WebProjDataReader)reader).GetActualWorkContour(((WebProjGenericDataReader)reader).GetByteArrayFromContourData(byteArray, _Pid_ActualWorkTable));
		acturalOvertimeWork = ((WebProjDataReader)reader).GetActualWorkContour(((WebProjGenericDataReader)reader).GetByteArrayFromContourData(byteArray, _Pid_ActualOvertimeWorkTable));
		CturWork baselineWorkContour = ByteArrayConvert.GetBaselineWorkContour(((WebProjGenericDataReader)reader).GetByteArrayFromContourData(byteArray, _Pid_BudgetWorkTable));
		budgetWork = baselineWorkContour?.ToFixedWorkContour(((Int64Contour)baselineWorkContour).startDate);
		CturCost actualCostContour = ByteArrayConvert.GetActualCostContour(((WebProjGenericDataReader)reader).GetByteArrayFromContourData(byteArray, _Pid_BudgetCostTable));
		budgetCost = actualCostContour?.ToFixedCostContour(((Int64Contour)actualCostContour).startDate);
		actualExceptions = ((WebProjDataReader)reader).GetCalendarExceptions(((WebProjGenericDataReader)reader).GetByteArrayFromContourData(byteArray, _Pid_ActualExceptions));
		remainingExceptions = ((WebProjDataReader)reader).GetCalendarExceptions(((WebProjGenericDataReader)reader).GetByteArrayFromContourData(byteArray, _Pid_RemainingWorkExceptions));
		return true;
	}

	public NodeConsistencyData ReadNodeConsistencyData(Guid projectUID)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["ProjectTable"] = new ProjectsNC(this);
		hashtable["TaskTable"] = new TasksNC(this);
		hashtable["ResourceTable"] = new ResourcesNC(this);
		hashtable["AssignmentTable"] = new AssignmentsNC(this);
		hashtable["CalendarTable"] = new CalendarsNC(this);
		IProjectServerDataReader reader = ExecuteStoredProcedureDataReader(_readSchedulingDataForSsp, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUID, projectUID, DbType.Guid, ParameterDirection.Input));
		try
		{
			_reader = new WebProjIProjectServerDataReader(reader);
			_nodeConsistencyData = new NodeConsistencyData();
			do
			{
				string name = _reader.GetName(0);
				if (hashtable.ContainsKey(name))
				{
					if (!_reader.NextResult())
					{
						break;
					}
					((IReadSchedulingData)hashtable[name]).ReadDirect();
				}
			}
			while (_reader.NextResult());
		}
		finally
		{
			if (_reader != null)
			{
				_reader.Close();
			}
		}
		return _nodeConsistencyData;
	}
}
