using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class FormulaDataProvider : IFormulaDataProvider, IFieldEvaluator, IParserFormulaDataProvider, IDisposable
{
	internal enum EntityType
	{
		Project,
		Task,
		Resource,
		Assignment
	}

	internal class HardToCalcFields
	{
		internal class TaskResourceItems
		{
			public string Names;

			public string Initials;

			public string Phonetics;

			public string Groups;

			public TaskResourceItems()
			{
				Names = string.Empty;
				Initials = string.Empty;
				Phonetics = string.Empty;
				Groups = string.Empty;
			}

			internal static void AddItem(ref string item, string value)
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (item.Length > 0)
					{
						item = item + "," + value;
					}
					else
					{
						item = value;
					}
				}
			}

			public void Add(string name, string initials, string phonetics, string group)
			{
				AddItem(ref Names, name);
				AddItem(ref Initials, initials);
				AddItem(ref Phonetics, phonetics);
				AddItem(ref Groups, group);
			}
		}

		private class OutlineNumberingFormulaData : IOutlineNumbering
		{
			private SortedList<double, ITask> _tasks;

			public int Count => _tasks.Count;

			public OutlineNumberingFormulaData(SortedList<double, ITask> tasks)
			{
				_tasks = tasks;
			}

			public Guid Current(int i)
			{
				return _tasks.Values[i].Guid;
			}

			public Guid Parent(int i)
			{
				return _tasks.Values[i].ParentOutlineGuid;
			}
		}

		private SchedulingEngineData _engineData;

		private IFieldEvaluator _userData;

		public bool Status;

		public bool TaskResources;

		public bool TaskCalendars;

		public bool ResourceCalendars;

		public bool ProjectCalendars;

		public bool TaskIds;

		public bool ResourceIds;

		public bool OutlineNumbers;

		public bool PredSuccStrings;

		private Dictionary<Guid, ArrayList> _assignmentStatus;

		private Dictionary<Guid, string> _calendarNames;

		private Dictionary<Guid, TaskResourceItems> _taskResourceItems;

		private Dictionary<Guid, string> _outlineNumbers;

		private SortedList<double, ITask> _taskIds;

		private SortedList<double, IResource> _resourceIds;

		private Dictionary<Guid, List<Guid>> _taskToPredecessorsMap;

		private Dictionary<Guid, List<Guid>> _taskToSuccessorsMap;

		private PredSuccStringCalculator<IDependency> _predSuccCalc;

		public HardToCalcFields(SchedulingEngineData engineData, IFieldEvaluator userData)
		{
			_engineData = engineData;
			_userData = userData;
		}

		public string Names(Guid nodeId)
		{
			if (_taskResourceItems.ContainsKey(nodeId))
			{
				return _taskResourceItems[nodeId].Names;
			}
			return string.Empty;
		}

		public string Initials(Guid nodeId)
		{
			if (_taskResourceItems.ContainsKey(nodeId))
			{
				return _taskResourceItems[nodeId].Initials;
			}
			return string.Empty;
		}

		public string Phonetics(Guid nodeId)
		{
			if (_taskResourceItems.ContainsKey(nodeId))
			{
				return _taskResourceItems[nodeId].Phonetics;
			}
			return string.Empty;
		}

		public string Groups(Guid nodeId)
		{
			if (_taskResourceItems.ContainsKey(nodeId))
			{
				return _taskResourceItems[nodeId].Groups;
			}
			return string.Empty;
		}

		public string GetTaskOutlineNumber(Guid nodeId)
		{
			if (_outlineNumbers.ContainsKey(nodeId))
			{
				return _outlineNumbers[nodeId];
			}
			return string.Empty;
		}

		public int GetTaskId(Guid nodeId)
		{
			return _taskIds.Values.IndexOf(_taskIds[_engineData.Tasks[nodeId].Id]) - 1;
		}

		public int GetResourceId(Guid nodeId)
		{
			return _resourceIds.Values.IndexOf(_resourceIds[_engineData.Resources[nodeId].Id]) - 1;
		}

		public string GetPredecessors(Guid taskUid)
		{
			return _predSuccCalc.GetPredSuccString(Guid.Empty, GetPredecessorsList(taskUid), (IDependency l) => l.PredecessorTaskGuid);
		}

		private IEnumerable<Guid> GetPredecessorsList(Guid taskUid)
		{
			_taskToPredecessorsMap.TryGetValue(taskUid, out var value);
			return value;
		}

		public string GetSuccessors(Guid taskUid)
		{
			return _predSuccCalc.GetPredSuccString(Guid.Empty, GetSuccessorsList(taskUid), (IDependency l) => l.TaskGuid);
		}

		private IEnumerable<Guid> GetSuccessorsList(Guid taskUid)
		{
			_taskToSuccessorsMap.TryGetValue(taskUid, out var value);
			return value;
		}

		public string GetCalendarName(Guid nodeId)
		{
			if (_calendarNames.ContainsKey(nodeId))
			{
				return _calendarNames[nodeId];
			}
			return _calendarNames[Guid.Empty];
		}

		public bool GetAssignmentStatus(Guid nodeId, string fieldName, bool initialResult)
		{
			bool flag = initialResult;
			if (_assignmentStatus.ContainsKey(nodeId))
			{
				ArrayList arrayList = _assignmentStatus[nodeId];
				foreach (DataRow item in arrayList)
				{
					if (item[fieldName] != DBNull.Value)
					{
						flag = ((!initialResult) ? (flag || (bool)item[fieldName]) : (flag && (bool)item[fieldName]));
					}
				}
			}
			return flag;
		}

		public void InitAssignmentStatusMapping(DataTable assignments)
		{
			if (!Status || assignments == null || assignments.Rows.Count == 0)
			{
				return;
			}
			_assignmentStatus = new Dictionary<Guid, ArrayList>();
			foreach (DataRow row in assignments.Rows)
			{
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				if (row["TASK_UID"] != DBNull.Value)
				{
					guid = (Guid)row["TASK_UID"];
				}
				if (row["RES_UID"] != DBNull.Value)
				{
					guid2 = (Guid)row["RES_UID"];
				}
				if (!(guid == Guid.Empty) && !(guid2 == Guid.Empty))
				{
					if (!_assignmentStatus.ContainsKey(guid))
					{
						_assignmentStatus[guid] = new ArrayList();
					}
					ArrayList arrayList = _assignmentStatus[guid];
					arrayList.Add(row);
					if (!_assignmentStatus.ContainsKey(guid2))
					{
						_assignmentStatus[guid2] = new ArrayList();
					}
					ArrayList arrayList2 = _assignmentStatus[guid2];
					arrayList2.Add(row);
				}
			}
		}

		public void InitTaskLinkMapping(IPlatformContext context)
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Expected O, but got Unknown
			if (!PredSuccStrings)
			{
				return;
			}
			_taskToPredecessorsMap = new Dictionary<Guid, List<Guid>>();
			_taskToSuccessorsMap = new Dictionary<Guid, List<Guid>>();
			foreach (IDependency item in (IEnumerable)_engineData.Dependencies)
			{
				IDependency val = item;
				Guid guid = val.Guid;
				Guid predecessorTaskGuid = val.PredecessorTaskGuid;
				Guid taskGuid = val.TaskGuid;
				if (!_taskToPredecessorsMap.TryGetValue(taskGuid, out var value))
				{
					value = new List<Guid>();
					_taskToPredecessorsMap.Add(taskGuid, value);
				}
				value.Add(guid);
				if (!_taskToSuccessorsMap.TryGetValue(predecessorTaskGuid, out value))
				{
					value = new List<Guid>();
					_taskToSuccessorsMap.Add(predecessorTaskGuid, value);
				}
				value.Add(guid);
			}
			char listSeparator = new Project(context).ReadServerListSeparator();
			PredSuccStringCalculator<IDependency>.GuidToLinkData getDataForLink = (Guid p, Guid l) => _engineData.Dependencies[l];
			PredSuccStringCalculator<IDependency>.TaskGuidToId getTaskId = (Guid p, Guid t) => GetTaskId(t);
			_predSuccCalc = new PredSuccStringCalculator<IDependency>(listSeparator, getDataForLink, getTaskId);
		}

		public void InitTaskResourceMapping(DataTable assignments, DataTable resources)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			if (!TaskResources)
			{
				return;
			}
			if (resources.Columns.Contains("RES_NAME"))
			{
				flag = true;
			}
			if (resources.Columns.Contains("RES_INITIALS"))
			{
				flag2 = true;
			}
			if (resources.Columns.Contains("RES_PHONETICS"))
			{
				flag3 = true;
			}
			if (resources.Columns.Contains("RES_GROUP"))
			{
				flag4 = true;
			}
			if (!flag4 && !flag && !flag2 && !flag3)
			{
				return;
			}
			_taskResourceItems = new Dictionary<Guid, TaskResourceItems>();
			Dictionary<Guid, DataRow> dictionary = new Dictionary<Guid, DataRow>();
			foreach (DataRow row in resources.Rows)
			{
				dictionary[(Guid)row["RES_UID"]] = row;
			}
			Dictionary<Guid, DataRow> dictionary2 = new Dictionary<Guid, DataRow>();
			foreach (DataRow row2 in assignments.Rows)
			{
				dictionary2[(Guid)row2["ASSN_UID"]] = row2;
			}
			Guid[] array = ((IQueryGuid)_engineData.Assignments).QueryGuids();
			for (int i = 0; i < array.Length; i++)
			{
				ITask val = null;
				IResource val2 = null;
				IAssignment val3 = _engineData.Assignments[array[i]];
				_ = val3.TaskGuid;
				if (val3.TaskGuid != Guid.Empty)
				{
					val = _engineData.Tasks[val3.TaskGuid];
				}
				_ = val3.AssignedResourceGuid;
				if (val3.AssignedResourceGuid != Guid.Empty)
				{
					val2 = _engineData.Resources[val3.AssignedResourceGuid];
				}
				if (val != null && val2 != null)
				{
					if (!_taskResourceItems.ContainsKey(val3.TaskGuid))
					{
						_taskResourceItems[val3.TaskGuid] = new TaskResourceItems();
					}
					if (flag)
					{
						text = (string)_userData.GetData(2, val3.AssignedResourceGuid, 205520897);
					}
					if (flag2)
					{
						text2 = (string)_userData.GetData(2, val3.AssignedResourceGuid, 205520898);
					}
					if (flag3)
					{
						text3 = (string)_userData.GetData(2, val3.AssignedResourceGuid, 205521148);
					}
					if (flag4)
					{
						text4 = (string)_userData.GetData(2, val3.AssignedResourceGuid, 205520899);
					}
					_taskResourceItems[val3.TaskGuid].Add((flag && text == null && dictionary[val3.AssignedResourceGuid]["RES_NAME"] != DBNull.Value) ? ((string)dictionary[val3.AssignedResourceGuid]["RES_NAME"]) : text, (flag2 && text2 == null && dictionary[val3.AssignedResourceGuid]["RES_INITIALS"] != DBNull.Value) ? ((string)dictionary[val3.AssignedResourceGuid]["RES_INITIALS"]) : text2, (flag3 && text3 == null && dictionary[val3.AssignedResourceGuid]["RES_PHONETICS"] != DBNull.Value) ? ((string)dictionary[val3.AssignedResourceGuid]["RES_PHONETICS"]) : text3, (flag4 && text4 == null && dictionary[val3.AssignedResourceGuid]["RES_GROUP"] != DBNull.Value) ? ((string)dictionary[val3.AssignedResourceGuid]["RES_GROUP"]) : text4);
				}
			}
		}

		public void LoadInitCalendarMapping(IPlatformContext context, Guid projectUid)
		{
			if (!TaskCalendars && (!ResourceCalendars & !ProjectCalendars))
			{
				return;
			}
			DataSet dataSet = context.Dal.Working.Project.ReadCalendars(projectUid);
			DataSet dataSet2 = context.Dal.Working.Project.ReadProject(projectUid, 1);
			_calendarNames = new Dictionary<Guid, string>();
			if (dataSet2 != null && dataSet2.Tables.Count == 1 && dataSet2.Tables[0].Rows.Count > 0 && dataSet2.Tables[0].Rows[0]["CAL_NAME"] != DBNull.Value)
			{
				_calendarNames[Guid.Empty] = (string)dataSet2.Tables[0].Rows[0]["CAL_NAME"];
			}
			else
			{
				_calendarNames[Guid.Empty] = string.Empty;
			}
			if (dataSet == null || dataSet.Tables.Count != 1 || dataSet.Tables[0].Rows.Count <= 0)
			{
				return;
			}
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (row["CAL_NAME"] != DBNull.Value)
				{
					_calendarNames[(Guid)row["CAL_UID"]] = (string)row["CAL_NAME"];
				}
			}
			foreach (DataRow row2 in dataSet.Tables[0].Rows)
			{
				if (row2["CAL_NAME"] != DBNull.Value)
				{
					continue;
				}
				if (row2["CAL_BASE_UID"] != DBNull.Value)
				{
					if (_calendarNames.ContainsKey((Guid)row2["CAL_BASE_UID"]))
					{
						_calendarNames[(Guid)row2["CAL_UID"]] = _calendarNames[(Guid)row2["CAL_BASE_UID"]];
					}
					else
					{
						_calendarNames[(Guid)row2["CAL_UID"]] = _calendarNames[Guid.Empty];
					}
				}
				else
				{
					_calendarNames[(Guid)row2["CAL_UID"]] = _calendarNames[Guid.Empty];
				}
			}
		}

		public void HandleSortedFields()
		{
			if (TaskIds || OutlineNumbers || PredSuccStrings)
			{
				Guid[] array = ((IQueryGuid)_engineData.Tasks).QueryGuids();
				_taskIds = new SortedList<double, ITask>(array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					_taskIds[_engineData.Tasks[array[i]].Id] = _engineData.Tasks[array[i]];
				}
				if (OutlineNumbers)
				{
					_outlineNumbers = Microsoft.Office.Project.Server.BusinessLayer.OutlineNumbers.CreateOutlineNumbers(new OutlineNumberingFormulaData(_taskIds), 1);
				}
			}
			if (ResourceIds)
			{
				Guid[] array2 = ((IQueryGuid)_engineData.Resources).QueryGuids();
				_resourceIds = new SortedList<double, IResource>(array2.Length);
				for (int j = 0; j < array2.Length; j++)
				{
					_resourceIds[_engineData.Resources[array2[j]].Id] = _engineData.Resources[array2[j]];
				}
			}
		}
	}

	internal const uint GraphicalIndicatorBit = 2147483648u;

	internal const uint TaskSummaryGraphicalIndicatorBit = 1073741824u;

	internal const uint ProjectSummaryGraphicalIndicatorBit = 536870912u;

	internal const uint GraphicalIndicators = 3758096384u;

	private static readonly Dictionary<Guid, EntityType> EntityGuidToEntityTypeMap = new Dictionary<Guid, EntityType>
	{
		{
			new Guid(EntityCollection.Entities.ProjectEntity.UniqueId),
			EntityType.Project
		},
		{
			new Guid(EntityCollection.Entities.TaskEntity.UniqueId),
			EntityType.Task
		},
		{
			new Guid(EntityCollection.Entities.ResourceEntity.UniqueId),
			EntityType.Resource
		},
		{
			new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId),
			EntityType.Assignment
		}
	};

	public static int EntityCount = 4;

	private BasicParseInfoProvider _parseInfo;

	private ExpressionParser _parser;

	private bool _rollupToSummaries;

	private TextConverter _textConverter;

	private IPlatformContext _context;

	private Guid _projectUid;

	private string _projectName;

	private Dictionary<Guid, ArrayList> _taskChildren;

	private Dictionary<Guid, int> _taskDescendants;

	private Guid _projectSummaryTask;

	private SchedulingEngineData _engineData;

	private bool _nonSchedulingChange;

	private IFieldEvaluator _userData;

	private ProjectDataSet _resultsCustomFieldsDataSet;

	private Dictionary<Tuple<Guid, int>, DataRow[]>[] _resultsCustomFieldsDictionary;

	private ProjectDataSet _dataCustomField;

	private Dictionary<Tuple<Guid, int>, DataRow[]>[] _dataCustomFieldsDictionary;

	private Dictionary<int, CustomFieldDataSet.CustomFieldsRow> _customFieldsDefinition;

	private Dictionary<Guid, Tuple<decimal, object>> _lookupTableValues;

	private ProjectDataSet _deletedCustomField;

	private HashSet<Tuple<Guid, int>> _deletedCustomFieldsDictionary;

	private DataSet _dataFields;

	private Dictionary<int, DataRow>[] _entityFormulaFields;

	private Dictionary<int, int>[] _propertyIndexMap;

	private Dictionary<Guid, DataRow[]>[] _guidToCustomFieldGuidMap;

	private Dictionary<Tuple<int, int>, int> _multiValuedCustomFields;

	private Dictionary<Guid, Dictionary<int, DataRow>>[] _guidPropertyMapping;

	private Dictionary<Guid, DataRow>[] _guidEntityMapping;

	private Dictionary<Guid, Dictionary<int, DataRow>> _taskBaselineValues;

	private Dictionary<Guid, Dictionary<int, DataRow>> _resourceBaselineValues;

	private static readonly IDictionary<int, string[]> _intrinsicFieldIdToName = new Dictionary<int, string[]>
	{
		{
			188743722,
			new string[1] { "TASK_ACT_FINISH" }
		},
		{
			188743721,
			new string[1] { "TASK_ACT_START" }
		},
		{
			188744833,
			new string[1] { "TASK_COMMITMENT_FINISH" }
		},
		{
			188744832,
			new string[1] { "TASK_COMMITMENT_START" }
		},
		{
			188743698,
			new string[1] { "TASK_CONSTRAINT_DATE" }
		},
		{
			188743773,
			new string[1] { "CREATED_DATE" }
		},
		{
			188744117,
			new string[1] { "TASK_DEADLINE" }
		},
		{
			188743718,
			new string[1] { "TASK_EARLY_FINISH" }
		},
		{
			188743717,
			new string[1] { "TASK_EARLY_START" }
		},
		{
			188743716,
			new string[1] { "TASK_SCHED_FINISH" }
		},
		{
			188744964,
			new string[1] { "TASK_FINISH_DATE" }
		},
		{
			188744963,
			new string[1] { "TASK_START_DATE" }
		},
		{
			188743720,
			new string[1] { "TASK_LATE_FINISH" }
		},
		{
			188743719,
			new string[1] { "TASK_LATE_START" }
		},
		{
			188744050,
			new string[1] { "TASK_PRELEVELED_FINISH" }
		},
		{
			188744049,
			new string[1] { "TASK_PRELEVELED_START" }
		},
		{
			188743779,
			new string[1] { "TASK_RESUME_DATE" }
		},
		{
			188743715,
			new string[1] { "TASK_SCHED_START" }
		},
		{
			188743780,
			new string[1] { "TASK_STOP_DATE" }
		},
		{
			188743708,
			new string[1] { "TASK_ACT_DUR" }
		},
		{
			188743709,
			new string[1] { "TASK_SCHED_DUR" }
		},
		{
			188743710,
			new string[1] { "TASK_DUR_VAR" }
		},
		{
			188744119,
			new string[1] { "TASK_FINISH_SLACK" }
		},
		{
			188743726,
			new string[1] { "TASK_FINISH_VAR" }
		},
		{
			188744968,
			new string[1] { "TASK_DUR" }
		},
		{
			188743701,
			new string[1] { "TASK_FREE_SLACK" }
		},
		{
			188743700,
			new string[1] { "TASK_LEVELING_DELAY" }
		},
		{
			188743711,
			new string[1] { "TASK_REM_DUR" }
		},
		{
			188744118,
			new string[1] { "TASK_START_SLACK" }
		},
		{
			188743725,
			new string[1] { "TASK_START_VAR" }
		},
		{
			188743702,
			new string[1] { "TASK_TOTAL_SLACK" }
		},
		{
			188744076,
			new string[1] { "TASK_DUR_IS_EST" }
		},
		{
			188743778,
			new string[1] { "TASK_HAS_LINKED_FIELDS" }
		},
		{
			188744079,
			new string[1] { "TASK_IGNORES_RES_CAL" }
		},
		{
			188744959,
			new string[1] { "TASK_IS_ACTIVE" }
		},
		{
			188743699,
			new string[1] { "TASK_IS_CRITICAL" }
		},
		{
			188743812,
			new string[1] { "TASK_IS_EFFORT_DRIVEN" }
		},
		{
			188743912,
			new string[1] { "TASK_IS_EXTERNAL" }
		},
		{
			188744960,
			new string[1] { "TASK_IS_MANUAL" }
		},
		{
			188743751,
			new string[1] { "TASK_IS_MARKED" }
		},
		{
			188743704,
			new string[1] { "TASK_IS_MILESTONE" }
		},
		{
			188743905,
			new string[1] { "TASK_IS_OVERALLOCATED" }
		},
		{
			188743926,
			new string[1] { "TASK_IS_READONLY_SUBPROJ" }
		},
		{
			188743809,
			new string[1] { "TASK_IS_RECURRING" }
		},
		{
			188744057,
			new string[1] { "TASK_IS_ROLLUP_ASSN" }
		},
		{
			188743772,
			new string[1] { "TASK_IS_SUMMARY" }
		},
		{
			188743933,
			new string[1] { "TASK_LEVELING_ADJUSTS_ASSN" }
		},
		{
			188743932,
			new string[1] { "TASK_LEVELING_CAN_SPLIT" }
		},
		{
			188745065,
			new string[1] { "TASK_LOCKDOWN_BY_MANAGER" }
		},
		{
			188743844,
			new string[1] { "TASK_ACT_OVT_WORK" }
		},
		{
			188744820,
			new string[1] { "TASK_ACT_OVT_WORK_PROT" }
		},
		{
			188743682,
			new string[1] { "TASK_ACT_WORK" }
		},
		{
			188744819,
			new string[1] { "TASK_ACT_WORK_PROT" }
		},
		{
			188744851,
			new string[1] { "TASK_BUDGET_WORK" }
		},
		{
			188743697,
			new string[1] { "TASK_CONSTRAINT_TYPE" }
		},
		{
			188744217,
			new string[1] { "TASK_CPI" }
		},
		{
			188744219,
			new string[2] { "TASK_CV", "TASK_BCWP" }
		},
		{
			188743880,
			new string[1] { "TASK_FIXED_COST_ACCRUAL" }
		},
		{
			188743929,
			new string[1] { "TASK_OUTLINE_LEVEL" }
		},
		{
			188743843,
			new string[1] { "TASK_OVT_WORK" }
		},
		{
			188743712,
			new string[1] { "TASK_PCT_COMP" }
		},
		{
			188743713,
			new string[1] { "TASK_PCT_WORK_COMP" }
		},
		{
			188744799,
			new string[1] { "TASK_PHY_PCT_COMP" }
		},
		{
			188743705,
			new string[1] { "TASK_PRIORITY" }
		},
		{
			188743846,
			new string[1] { "TASK_REG_WORK" }
		},
		{
			188743845,
			new string[1] { "TASK_REM_OVT_WORK" }
		},
		{
			188743684,
			new string[1] { "TASK_REM_WORK" }
		},
		{
			188744218,
			new string[1] { "TASK_SPI" }
		},
		{
			188744220,
			new string[2] { "TASK_SV", "TASK_BCWS" }
		},
		{
			188744222,
			new string[1] { "TASK_TCPI" }
		},
		{
			188743808,
			new string[1] { "TASK_TYPE" }
		},
		{
			188743680,
			new string[1] { "TASK_WORK" }
		},
		{
			188743683,
			new string[1] { "TASK_WORK_VAR" }
		},
		{
			188743792,
			new string[1] { "TASK_CONTACT" }
		},
		{
			188743898,
			new string[1] { "TASK_HYPERLINK_ADDRESS" }
		},
		{
			188743897,
			new string[1] { "TASK_HYPERLINK_FRIENDLY_NAME" }
		},
		{
			188743900,
			new string[1] { "TASK_HYPERLINK_HREF" }
		},
		{
			188743899,
			new string[1] { "TASK_HYPERLINK_SUB_ADDRESS" }
		},
		{
			188743694,
			new string[1] { "TASK_NAME" }
		},
		{
			188743774,
			new string[1] { "TASK_NOTES" }
		},
		{
			188743696,
			new string[1] { "TASK_WBS" }
		},
		{
			188743766,
			new string[1] { "TASK_WINPROJ_UNIQUE_ID" }
		},
		{
			188743687,
			new string[1] { "TASK_ACT_COST" }
		},
		{
			188743849,
			new string[1] { "TASK_ACT_OVT_COST" }
		},
		{
			188743800,
			new string[1] { "TASK_ACWP" }
		},
		{
			188743691,
			new string[1] { "TASK_BCWP" }
		},
		{
			188743692,
			new string[1] { "TASK_BCWS" }
		},
		{
			188744852,
			new string[1] { "TASK_BUDGET_COST" }
		},
		{
			188743685,
			new string[1] { "TASK_COST" }
		},
		{
			188743689,
			new string[1] { "TASK_COST_VAR" }
		},
		{
			188743763,
			new string[1] { "TASK_CV" }
		},
		{
			188744221,
			new string[1] { "TASK_EAC" }
		},
		{
			188743688,
			new string[1] { "TASK_FIXED_COST" }
		},
		{
			188743848,
			new string[1] { "TASK_OVT_COST" }
		},
		{
			188743690,
			new string[1] { "TASK_REM_COST" }
		},
		{
			188743850,
			new string[1] { "TASK_REM_OVT_COST" }
		},
		{
			188743693,
			new string[1] { "TASK_SV" }
		},
		{
			188744121,
			new string[1] { "TASK_VAC" }
		}
	};

	private HardToCalcFields _hardToCalcFields;

	private CalendarAdapterUtilities _calendarAdapterUtilities;

	private bool _disposed;

	public ProjectDataSet Results
	{
		get
		{
			ValidateResultsDataset();
			return _resultsCustomFieldsDataSet;
		}
	}

	public Dictionary<Guid, Dictionary<int, DataRow>>[] GuidPropertyMapping
	{
		get
		{
			return _guidPropertyMapping;
		}
		set
		{
			_guidPropertyMapping = value;
		}
	}

	private HashSet<Tuple<int, Guid>> CalculatedCustomFields { get; set; }

	public Dictionary<Guid, DataRow>[] GuidEntityMapping
	{
		get
		{
			return _guidEntityMapping;
		}
		set
		{
			_guidEntityMapping = value;
		}
	}

	public TextConverter TextConverter
	{
		get
		{
			return _textConverter;
		}
		set
		{
			_textConverter = value;
		}
	}

	public int DefaultDurationUnits => 7;

	public FormulaDataProvider(IPlatformContext context, Guid projectUid, string projectName, SchedulingEngineData engineData, IFieldEvaluator userData, bool rollupToSummaries, TextConverter textConverter)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		_context = context;
		_projectUid = projectUid;
		_projectName = projectName;
		_userData = userData;
		_rollupToSummaries = rollupToSummaries;
		_nonSchedulingChange = engineData == null;
		_engineData = (SchedulingEngineData)((!_nonSchedulingChange) ? ((object)engineData) : ((object)new SchedulingEngineData()));
		_parseInfo = new BasicParseInfoProvider(CultureInfo.InvariantCulture);
		_textConverter = textConverter;
		_parser = new ExpressionParser(this, _parseInfo);
		_hardToCalcFields = new HardToCalcFields(_engineData, _userData);
	}

	private void InitTable(IEnumerable<DataRow> rows, EntityType entityType)
	{
		ConvertToFormula convertToFormula = new ConvertToFormula();
		if (_entityFormulaFields[(int)entityType] == null)
		{
			_entityFormulaFields[(int)entityType] = new Dictionary<int, DataRow>();
		}
		foreach (DataRow row in rows)
		{
			int key = (int)row["MD_PROP_ID"];
			if (row["MD_PROP_FORMULA"] != DBNull.Value || (entityType == EntityType.Task && (byte)row["MD_AGGREGATION_TYPE_ENUM"] != 10))
			{
				_entityFormulaFields[(int)entityType][key] = row;
			}
			ConvertGraphicalIndicatorFormula(row, entityType, convertToFormula, "MD_PROP_GRAPHICAL_INDICATOR", 2147483648u);
			ConvertGraphicalIndicatorFormula(row, entityType, convertToFormula, "MD_PROP_SUMM_GRAPHICAL_INDICATOR", 1073741824u);
			ConvertGraphicalIndicatorFormula(row, entityType, convertToFormula, "MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR", 536870912u);
		}
		_propertyIndexMap[(int)entityType] = new Dictionary<int, int>();
		int num = 0;
		foreach (int key2 in _entityFormulaFields[(int)entityType].Keys)
		{
			_propertyIndexMap[(int)entityType][key2] = num++;
		}
	}

	private void ConvertGraphicalIndicatorFormula(DataRow dataRow, EntityType entityType, ConvertToFormula convertToFormula, string giColumn, uint giBit)
	{
		if (dataRow[giColumn] == DBNull.Value)
		{
			return;
		}
		int num = (int)dataRow["MD_PROP_ID"];
		string formula = (string)dataRow[giColumn];
		int fieldType = (byte)dataRow["MD_PROP_TYPE_ENUM"];
		try
		{
			dataRow[giColumn] = convertToFormula.ToFormula(num, formula, fieldType);
			_entityFormulaFields[(int)entityType][num | (int)giBit] = dataRow;
			if (!_entityFormulaFields[(int)entityType].ContainsKey(num))
			{
				_entityFormulaFields[(int)entityType][num] = dataRow;
			}
		}
		catch (FormulaException ex)
		{
			_context.Error.SendTraceTag(1647602791u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Error converting graphical indicator to formula: {0}", ex.ToString());
		}
	}

	private void PopulateDataInRow(DataRow row, int propId, EntityType entityType)
	{
		row["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
		row["PROJ_UID"] = _projectUid;
		row["MD_PROP_UID"] = _entityFormulaFields[(int)entityType][propId]["MD_PROP_UID"];
		row["MD_PROP_ID"] = (long)propId & 0x1FFFFFFFL;
		row["FIELD_TYPE_ENUM"] = _entityFormulaFields[(int)entityType][propId]["MD_PROP_TYPE_ENUM"];
	}

	private void SetupRowsForCustomFieldsResultsDataSet(DataTable table, EntityType entityType)
	{
		Guid[] array = null;
		string text = "";
		DataTable dataTable = null;
		_guidToCustomFieldGuidMap[(int)entityType] = new Dictionary<Guid, DataRow[]>();
		switch (entityType)
		{
		case EntityType.Project:
			dataTable = ((_userData is SchedulingData) ? ((SchedulingData)_userData).UserData.Project : null);
			text = "PROJ_UID";
			array = GetAllNodes(((IQueryGuid)_engineData.Projects).QueryGuids(), dataTable, text);
			break;
		case EntityType.Task:
			dataTable = ((_userData is SchedulingData) ? ((SchedulingData)_userData).UserData.Task : null);
			text = "TASK_UID";
			array = GetAllNodes(((IQueryGuid)_engineData.Tasks).QueryGuids(), dataTable, text);
			break;
		case EntityType.Resource:
			dataTable = ((_userData is SchedulingData) ? ((SchedulingData)_userData).UserData.ProjectResource : null);
			text = "RES_UID";
			array = GetAllNodes(((IQueryGuid)_engineData.Resources).QueryGuids(), dataTable, text);
			break;
		case EntityType.Assignment:
			dataTable = ((_userData is SchedulingData) ? ((SchedulingData)_userData).UserData.Assignment : null);
			text = "ASSN_UID";
			array = GetAllNodes(((IQueryGuid)_engineData.Assignments).QueryGuids(), dataTable, text);
			break;
		}
		int num = ((_entityFormulaFields[(int)entityType] != null) ? _entityFormulaFields[(int)entityType].Keys.Count : 0);
		for (int i = 0; i < array.Length; i++)
		{
			DataRow[] array2 = new DataRow[num];
			for (int j = 0; j < num; j++)
			{
				array2[j] = null;
			}
			_guidToCustomFieldGuidMap[(int)entityType][array[i]] = array2;
		}
		table.Columns["INDICATOR_VALUE"].ReadOnly = false;
		for (int k = 0; k < table.Rows.Count; k++)
		{
			if (_guidToCustomFieldGuidMap[(int)entityType].ContainsKey((Guid)table.Rows[k][text]))
			{
				DataRow[] array2 = _guidToCustomFieldGuidMap[(int)entityType][(Guid)table.Rows[k][text]];
				int key = (int)table.Rows[k]["MD_PROP_ID"];
				if (_propertyIndexMap[(int)entityType].ContainsKey(key))
				{
					array2[_propertyIndexMap[(int)entityType][key]] = table.Rows[k];
				}
			}
			else
			{
				table.Rows[k].Delete();
			}
		}
		table.AcceptChanges();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int key2 in _propertyIndexMap[(int)entityType].Keys)
		{
			dictionary[_propertyIndexMap[(int)entityType][key2]] = key2;
		}
		foreach (Guid key3 in _guidToCustomFieldGuidMap[(int)entityType].Keys)
		{
			DataRow[] array2 = _guidToCustomFieldGuidMap[(int)entityType][key3];
			for (int l = 0; l < array2.Length; l++)
			{
				int num2 = dictionary[l];
				int num3 = dictionary[l] & 0x1FFFFFFF;
				if (array2[l] == null && num2 == num3)
				{
					switch (entityType)
					{
					case EntityType.Project:
					{
						ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = ((ProjectDataSet.ProjectCustomFieldsDataTable)table).NewProjectCustomFieldsRow();
						PopulateDataInRow(projectCustomFieldsRow, num3, entityType);
						table.Rows.Add(projectCustomFieldsRow);
						array2[l] = projectCustomFieldsRow;
						break;
					}
					case EntityType.Task:
					{
						ProjectDataSet.TaskCustomFieldsRow taskCustomFieldsRow = ((ProjectDataSet.TaskCustomFieldsDataTable)table).NewTaskCustomFieldsRow();
						taskCustomFieldsRow.TASK_UID = key3;
						PopulateDataInRow(taskCustomFieldsRow, num3, entityType);
						table.Rows.Add(taskCustomFieldsRow);
						array2[l] = taskCustomFieldsRow;
						break;
					}
					case EntityType.Resource:
					{
						ProjectDataSet.ProjectResourceCustomFieldsRow projectResourceCustomFieldsRow = ((ProjectDataSet.ProjectResourceCustomFieldsDataTable)table).NewProjectResourceCustomFieldsRow();
						projectResourceCustomFieldsRow.RES_UID = key3;
						PopulateDataInRow(projectResourceCustomFieldsRow, num3, entityType);
						table.Rows.Add(projectResourceCustomFieldsRow);
						array2[l] = projectResourceCustomFieldsRow;
						break;
					}
					case EntityType.Assignment:
					{
						ProjectDataSet.AssignmentCustomFieldsRow assignmentCustomFieldsRow = ((ProjectDataSet.AssignmentCustomFieldsDataTable)table).NewAssignmentCustomFieldsRow();
						assignmentCustomFieldsRow.ASSN_UID = key3;
						PopulateDataInRow(assignmentCustomFieldsRow, num3, entityType);
						table.Rows.Add(assignmentCustomFieldsRow);
						array2[l] = assignmentCustomFieldsRow;
						break;
					}
					}
				}
			}
		}
	}

	private static void MergeTables(ProjectDataSet from, ProjectDataSet to, string table)
	{
		from.Tables[table].PrimaryKey = new DataColumn[1] { from.Tables[table].Columns["CUSTOM_FIELD_UID"] };
		to.Tables[table].PrimaryKey = new DataColumn[1] { to.Tables[table].Columns["CUSTOM_FIELD_UID"] };
		to.Merge(from.Tables[table]);
	}

	private void SetupCustomFieldsResultsDataSet()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		bool flag = _entityFormulaFields[0] != null;
		if (flag)
		{
			foreach (int key in _entityFormulaFields[0].Keys)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(key);
			}
		}
		bool flag2 = _entityFormulaFields[1] != null;
		if (flag2)
		{
			foreach (int key2 in _entityFormulaFields[1].Keys)
			{
				if (stringBuilder2.Length > 0)
				{
					stringBuilder2.Append(",");
				}
				stringBuilder2.Append(key2);
			}
		}
		bool flag3 = _entityFormulaFields[2] != null;
		if (flag3)
		{
			foreach (int key3 in _entityFormulaFields[2].Keys)
			{
				if (stringBuilder3.Length > 0)
				{
					stringBuilder3.Append(",");
				}
				stringBuilder3.Append(key3);
			}
		}
		bool flag4 = _entityFormulaFields[3] != null;
		CalculatedCustomFields = new HashSet<Tuple<int, Guid>>();
		_resultsCustomFieldsDataSet = _context.Dal.Working.Project.ReadCustomFields(_projectUid, stringBuilder.ToString(), stringBuilder2.ToString(), stringBuilder3.ToString());
		if (_userData is SchedulingData)
		{
			ProjectDataSet userData = ((SchedulingData)_userData).UserData;
			_deletedCustomField = (ProjectDataSet)userData.GetChanges(DataRowState.Deleted);
			if (_deletedCustomField != null)
			{
				BuildDeletedCustomFieldsDictionary();
			}
			ProjectDataSet projectDataSet = (ProjectDataSet)userData.GetChanges();
			if (projectDataSet != null)
			{
				MergeTables(projectDataSet, _resultsCustomFieldsDataSet, "ProjectCustomFields");
				MergeTables(projectDataSet, _resultsCustomFieldsDataSet, "TaskCustomFields");
				MergeTables(projectDataSet, _resultsCustomFieldsDataSet, "ProjectResourceCustomFields");
				MergeTables(projectDataSet, _resultsCustomFieldsDataSet, "AssignmentCustomFields");
				_resultsCustomFieldsDataSet.AcceptChanges();
			}
		}
		if (flag && _entityFormulaFields[0].Keys.Count > 0)
		{
			SetupRowsForCustomFieldsResultsDataSet(_resultsCustomFieldsDataSet.ProjectCustomFields, EntityType.Project);
		}
		if (flag2 && _entityFormulaFields[1].Keys.Count > 0)
		{
			SetupRowsForCustomFieldsResultsDataSet(_resultsCustomFieldsDataSet.TaskCustomFields, EntityType.Task);
		}
		if (flag3 && _entityFormulaFields[2].Keys.Count > 0)
		{
			SetupRowsForCustomFieldsResultsDataSet(_resultsCustomFieldsDataSet.ProjectResourceCustomFields, EntityType.Resource);
		}
		if (flag4 && _entityFormulaFields[3].Keys.Count > 0)
		{
			SetupRowsForCustomFieldsResultsDataSet(_resultsCustomFieldsDataSet.AssignmentCustomFields, EntityType.Assignment);
		}
		BuildDictionaryFromDataSet(ref _resultsCustomFieldsDictionary, _resultsCustomFieldsDataSet);
	}

	private void BuildDeletedCustomFieldsDictionary()
	{
		_deletedCustomFieldsDictionary = new HashSet<Tuple<Guid, int>>();
		_deletedCustomFieldsDictionary.UnionWith(from t in _deletedCustomField.ProjectCustomFields.AsEnumerable()
			select new Tuple<Guid, int>((Guid)t["PROJ_UID", DataRowVersion.Original], (int)t["MD_PROP_ID", DataRowVersion.Original]));
		_deletedCustomFieldsDictionary.UnionWith(from t in _deletedCustomField.TaskCustomFields.AsEnumerable()
			select new Tuple<Guid, int>((Guid)t["TASK_UID", DataRowVersion.Original], (int)t["MD_PROP_ID", DataRowVersion.Original]));
		_deletedCustomFieldsDictionary.UnionWith(from t in _deletedCustomField.ProjectResourceCustomFields.AsEnumerable()
			select new Tuple<Guid, int>((Guid)t["RES_UID", DataRowVersion.Original], (int)t["MD_PROP_ID", DataRowVersion.Original]));
		_deletedCustomFieldsDictionary.UnionWith(from t in _deletedCustomField.AssignmentCustomFields.AsEnumerable()
			select new Tuple<Guid, int>((Guid)t["ASSN_UID", DataRowVersion.Original], (int)t["MD_PROP_ID", DataRowVersion.Original]));
	}

	private void BuildDictionaryFromDataSet(ref Dictionary<Tuple<Guid, int>, DataRow[]>[] dictionary, ProjectDataSet dataset)
	{
		dictionary = new Dictionary<Tuple<Guid, int>, DataRow[]>[EntityCount];
		BuildDictionaryFromDataSet(dictionary[0] = new Dictionary<Tuple<Guid, int>, DataRow[]>(), EntityType.Project, dataset.ProjectCustomFields, "PROJ_UID");
		BuildDictionaryFromDataSet(dictionary[1] = new Dictionary<Tuple<Guid, int>, DataRow[]>(), EntityType.Task, dataset.TaskCustomFields, "TASK_UID");
		BuildDictionaryFromDataSet(dictionary[2] = new Dictionary<Tuple<Guid, int>, DataRow[]>(), EntityType.Resource, dataset.ProjectResourceCustomFields, "RES_UID");
		BuildDictionaryFromDataSet(dictionary[3] = new Dictionary<Tuple<Guid, int>, DataRow[]>(), EntityType.Assignment, dataset.AssignmentCustomFields, "ASSN_UID");
	}

	private void BuildDictionaryFromDataSet(Dictionary<Tuple<Guid, int>, DataRow[]> dictionary, EntityType entity, DataTable cfTable, string keyColumnName)
	{
		Dictionary<Tuple<Guid, int>, List<DataRow>> dictionary2 = new Dictionary<Tuple<Guid, int>, List<DataRow>>();
		foreach (DataRow row in cfTable.Rows)
		{
			Tuple<Guid, int> key = new Tuple<Guid, int>((Guid)row[keyColumnName], (int)row["MD_PROP_ID"]);
			if (_multiValuedCustomFields.ContainsKey(new Tuple<int, int>((int)entity, (int)row["MD_PROP_ID"])))
			{
				if (!dictionary2.ContainsKey(key))
				{
					List<DataRow> list = new List<DataRow>();
					list.Add(row);
					dictionary2.Add(key, list);
				}
				else
				{
					dictionary2[key].Add(row);
				}
			}
			else
			{
				dictionary[key] = new DataRow[1] { row };
			}
		}
		foreach (KeyValuePair<Tuple<Guid, int>, List<DataRow>> item in dictionary2)
		{
			dictionary.Add(item.Key, item.Value.ToArray());
		}
	}

	private bool CheckAndInitFormulas(FormulaEvaluator evaluator)
	{
		bool flag = false;
		_multiValuedCustomFields = new Dictionary<Tuple<int, int>, int>();
		Dictionary<string, IEnumerable<DataRow>> dictionary = BuildFormulaFieldsDataSet();
		_entityFormulaFields = new Dictionary<int, DataRow>[EntityCount];
		_propertyIndexMap = new Dictionary<int, int>[EntityCount];
		_guidToCustomFieldGuidMap = new Dictionary<Guid, DataRow[]>[EntityCount];
		if (dictionary != null && (dictionary["Project"].Any() || dictionary["Task"].Any() || dictionary["Resource"].Any() || dictionary["Assignment"].Any()))
		{
			flag = true;
			InitTable(dictionary["Project"], EntityType.Project);
			InitTable(dictionary["Task"], EntityType.Task);
			InitTable(dictionary["Resource"], EntityType.Resource);
			InitTable(dictionary["Assignment"], EntityType.Assignment);
		}
		if (flag)
		{
			_dataFields = new DataSet();
			_dataFields.Tables.Add(new DataTable("Project"));
			_dataFields.Tables.Add(new DataTable("Task"));
			_dataFields.Tables.Add(new DataTable("Resource"));
			_dataFields.Tables.Add(new DataTable("Assignment"));
			SetupCustomFieldsResultsDataSet();
			LoadData(evaluator);
		}
		else
		{
			_context.Error.SendTraceTag(8450466u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "No Formula Custom Fields found for Project:{0}", _projectUid);
		}
		return flag;
	}

	internal Dictionary<string, IEnumerable<DataRow>> BuildFormulaFieldsDataSet()
	{
		_customFieldsDefinition = new Dictionary<int, CustomFieldDataSet.CustomFieldsRow>();
		CustomFieldDataSet customFieldDataSet = ReadFormulasForProject(_context, _projectUid);
		if (customFieldDataSet == null)
		{
			_context.Error.SendTraceTag(8450467u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "No Custom Fields found for Project:{0}", _projectUid);
			return null;
		}
		Dictionary<string, List<DataRow>> resultDict = new Dictionary<string, List<DataRow>>();
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		dictionary.Add(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId), "Project");
		dictionary.Add(new Guid(EntityCollection.Entities.TaskEntity.UniqueId), "Task");
		dictionary.Add(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), "Resource");
		dictionary.Add(new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), "Assignment");
		dictionary.Values.Apply(delegate(string tableName)
		{
			resultDict.Add(tableName, new List<DataRow>());
		});
		foreach (CustomFieldDataSet.CustomFieldsRow customField in customFieldDataSet.CustomFields)
		{
			if (dictionary.TryGetValue(customField.MD_ENT_TYPE_UID, out var value) && (!customField.IsMD_PROP_FORMULANull() || !customField.IsMD_PROP_GRAPHICAL_INDICATORNull() || !customField.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull() || !customField.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull() || (!customField.IsMD_AGGREGATION_TYPE_ENUMNull() && customField.MD_AGGREGATION_TYPE_ENUM != 10)))
			{
				resultDict[value].Add(customField);
			}
			if (customField.MD_PROP_MAX_VALUES > 1)
			{
				int item = (int)EntityGuidToEntityTypeMap[customField.MD_ENT_TYPE_UID];
				_multiValuedCustomFields.Add(new Tuple<int, int>(item, customField.MD_PROP_ID), customField.MD_PROP_MAX_VALUES);
			}
			_customFieldsDefinition.Add(customField.MD_PROP_ID, customField);
		}
		return resultDict.ToDictionary((KeyValuePair<string, List<DataRow>> t) => t.Key, (KeyValuePair<string, List<DataRow>> t) => t.Value.AsEnumerable());
	}

	internal static CustomFieldDataSet ReadFormulasForProject(IPlatformContext context, Guid projectUid)
	{
		CustomFieldDataSet customFieldDataSet = context.Dal.CustomField.ReadCustomFields();
		CustomFieldDataSet customFieldDataSet2 = context.Dal.Project.ReadProjectLocalCustomFieldDefinitions(projectUid);
		CustomFieldDataSet customFieldDataSet3 = customFieldDataSet;
		if (customFieldDataSet3 == null)
		{
			ULS.SendTraceTag(8450496u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "No enterprise custom fields found for Project:{0}", projectUid);
			customFieldDataSet3 = customFieldDataSet2;
			if (customFieldDataSet3 == null)
			{
				ULS.SendTraceTag(8450497u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "No local custom fields found for Project:{0}", projectUid);
				return null;
			}
		}
		else if (customFieldDataSet2 != null)
		{
			customFieldDataSet3.Merge(customFieldDataSet2);
		}
		return customFieldDataSet3;
	}

	private void InitForSummary()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		Dictionary<Guid, ITask> dictionary = new Dictionary<Guid, ITask>();
		foreach (ITask item2 in (IEnumerable)_engineData.Tasks)
		{
			ITask val = item2;
			dictionary[val.Guid] = val;
		}
		_taskDescendants = new Dictionary<Guid, int>();
		_taskChildren = new Dictionary<Guid, ArrayList>();
		_projectSummaryTask = Guid.Empty;
		foreach (ITask item3 in (IEnumerable)_engineData.Tasks)
		{
			ITask val2 = item3;
			if (val2.ParentOutlineGuid == val2.Guid)
			{
				_projectSummaryTask = val2.Guid;
			}
			else if (!val2.ParentOutlineGuid.Equals(Guid.Empty) && val2.IsActive == dictionary[val2.ParentOutlineGuid].IsActive)
			{
				if (!_taskChildren.ContainsKey(val2.ParentOutlineGuid))
				{
					_taskChildren[val2.ParentOutlineGuid] = new ArrayList();
				}
				ArrayList arrayList = _taskChildren[val2.ParentOutlineGuid];
				arrayList.Add(val2.Guid);
			}
		}
		Queue<Guid> queue = new Queue<Guid>();
		Stack<Guid> stack = new Stack<Guid>();
		queue.Enqueue(_projectSummaryTask);
		while (queue.Count > 0)
		{
			Guid guid = queue.Dequeue();
			stack.Push(guid);
			if (!_taskChildren.ContainsKey(guid))
			{
				continue;
			}
			foreach (Guid item4 in _taskChildren[guid])
			{
				queue.Enqueue(item4);
			}
		}
		while (stack.Count > 0)
		{
			Guid key = stack.Pop();
			int num = 0;
			if (!_taskChildren.ContainsKey(key))
			{
				_taskDescendants[key] = 1;
				continue;
			}
			foreach (Guid item5 in _taskChildren[key])
			{
				num += _taskDescendants[item5];
			}
			_taskDescendants[key] = num;
		}
	}

	public bool Init(FormulaEvaluator evaluator)
	{
		if (!CheckAndInitFormulas(evaluator))
		{
			_context.Error.SendTraceTag(8450498u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Failed to CheckAndInitFormulas for Project:{0}", _projectUid);
			return false;
		}
		InitForSummary();
		return true;
	}

	private static void InitGpmTable(DataTable table, EntityType entityType, Dictionary<Guid, Dictionary<int, DataRow>>[] guidPropertyMapping)
	{
		string columnName = "";
		guidPropertyMapping[(int)entityType] = new Dictionary<Guid, Dictionary<int, DataRow>>();
		switch (entityType)
		{
		case EntityType.Project:
			columnName = "PROJ_UID";
			break;
		case EntityType.Task:
			columnName = "TASK_UID";
			break;
		case EntityType.Resource:
			columnName = "RES_UID";
			break;
		case EntityType.Assignment:
			columnName = "ASSN_UID";
			break;
		}
		for (int i = 0; i < table.Rows.Count; i++)
		{
			if (table.Rows[i].RowState == DataRowState.Deleted)
			{
				continue;
			}
			Guid key = (Guid)table.Rows[i][columnName];
			if (!guidPropertyMapping[(int)entityType].ContainsKey(key))
			{
				guidPropertyMapping[(int)entityType][key] = new Dictionary<int, DataRow>();
			}
			if (table.Rows[i]["MD_PROP_ID"] != DBNull.Value)
			{
				int key2 = (int)table.Rows[i]["MD_PROP_ID"];
				if (!guidPropertyMapping[(int)entityType][key].ContainsKey(key2))
				{
					guidPropertyMapping[(int)entityType][key][key2] = table.Rows[i];
				}
			}
		}
	}

	public static void InitGuidPropertyMapping(ProjectDataSet dataset, ref Dictionary<Guid, Dictionary<int, DataRow>>[] guidPropertyMapping)
	{
		guidPropertyMapping = new Dictionary<Guid, Dictionary<int, DataRow>>[EntityCount];
		InitGpmTable(dataset.Tables["ProjectCustomFields"], EntityType.Project, guidPropertyMapping);
		InitGpmTable(dataset.Tables["TaskCustomFields"], EntityType.Task, guidPropertyMapping);
		InitGpmTable(dataset.Tables["ProjectResourceCustomFields"], EntityType.Resource, guidPropertyMapping);
		InitGpmTable(dataset.Tables["AssignmentCustomFields"], EntityType.Assignment, guidPropertyMapping);
	}

	private static void InitGemTable(DataTable table, int entityType, Dictionary<Guid, DataRow>[] guidEntityMapping)
	{
		string columnName = "";
		guidEntityMapping[entityType] = new Dictionary<Guid, DataRow>();
		if (table != null)
		{
			switch ((entityType < EntityCount) ? entityType : (entityType - EntityCount))
			{
			case 0:
				columnName = "PROJ_UID";
				break;
			case 1:
				columnName = "TASK_UID";
				break;
			case 2:
				columnName = "RES_UID";
				break;
			case 3:
				columnName = "ASSN_UID";
				break;
			}
			for (int i = 0; i < table.Rows.Count; i++)
			{
				guidEntityMapping[entityType][(Guid)table.Rows[i][columnName]] = table.Rows[i];
			}
		}
	}

	public static void InitGuidEntityMapping(DataSet dataset, ref Dictionary<Guid, DataRow>[] guidEntityMapping)
	{
		guidEntityMapping = new Dictionary<Guid, DataRow>[EntityCount * 2];
		InitGemTable(dataset.Tables["Project"], 0, guidEntityMapping);
		InitGemTable(dataset.Tables["Task"], 1, guidEntityMapping);
		InitGemTable(dataset.Tables["Resource"], 2, guidEntityMapping);
		InitGemTable(dataset.Tables["Assignment"], 3, guidEntityMapping);
		InitGemTable(dataset.Tables["ProjectBaseline"], EntityCount, guidEntityMapping);
		InitGemTable(dataset.Tables["TaskBaseline"], 1 + EntityCount, guidEntityMapping);
		InitGemTable(dataset.Tables["ResourceBaseline"], 2 + EntityCount, guidEntityMapping);
		InitGemTable(dataset.Tables["AssignmentBaseline"], 3 + EntityCount, guidEntityMapping);
	}

	public int GetEntityTypeFromPropId(int propId)
	{
		if (CustomFields.IsFormulaReferenceableTaskField(propId))
		{
			return 1;
		}
		if (CustomFields.IsFormulaReferenceableResourceField(propId))
		{
			return 2;
		}
		if (CustomFields.IsFormulaReferenceableProjectField(propId))
		{
			return 0;
		}
		ULS.SendTraceTag(17180620u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Entity type cannot be determined for pid used in a formula. [PID={0}]", propId);
		return -1;
	}

	public IEnumerable<int> EntityIds()
	{
		return (IEnumerable<int>)Enum.GetValues(typeof(EntityType));
	}

	public IEnumerable<int> FormulaFields(int entityId)
	{
		return FormulaFields(entityId, includeNonFormulaGIs: true);
	}

	public IEnumerable<int> FormulaFields(int entityId, bool includeNonFormulaGIs)
	{
		if (_entityFormulaFields == null || _entityFormulaFields[entityId] == null)
		{
			return null;
		}
		if (includeNonFormulaGIs)
		{
			return _entityFormulaFields[entityId].Keys;
		}
		return from t in _entityFormulaFields[entityId]
			where t.Value["MD_PROP_FORMULA"] != DBNull.Value
			select t.Key;
	}

	public int GetField(int entityId, string name)
	{
		return System.Convert.ToInt32(name.Substring(4));
	}

	public int GetFieldType(Guid entityUid, string name)
	{
		return 0;
	}

	private bool IsLookupTableCustomField(int entityId, int fieldId)
	{
		if (_entityFormulaFields != null && _entityFormulaFields[entityId] != null && _entityFormulaFields[entityId].TryGetValue(fieldId, out var value))
		{
			return value["MD_LOOKUP_TABLE_UID"] != DBNull.Value;
		}
		return false;
	}

	public FieldType FormulaFieldType(int entityId, int fieldId)
	{
		FieldType result = FieldType.Number;
		if (_entityFormulaFields != null && _entityFormulaFields[entityId] != null && _entityFormulaFields[entityId].ContainsKey(fieldId))
		{
			result = FieldTypeConverter.ConvertCustomFieldType((CustomField.Type)(byte)_entityFormulaFields[entityId][fieldId]["MD_PROP_TYPE_ENUM"]);
		}
		return result;
	}

	public Expression GetFormula(int entityId, int fieldId)
	{
		if (_entityFormulaFields == null || _entityFormulaFields[entityId] == null)
		{
			return null;
		}
		string expressionText = "";
		bool flag = false;
		if ((fieldId & 0xE0000000u) != 0)
		{
			if ((fieldId & 0x80000000u) != 0 && _entityFormulaFields[entityId][fieldId]["MD_PROP_GRAPHICAL_INDICATOR"] != DBNull.Value)
			{
				expressionText = (string)_entityFormulaFields[entityId][fieldId]["MD_PROP_GRAPHICAL_INDICATOR"];
				flag = true;
			}
			else if (((ulong)fieldId & 0x40000000uL) != 0 && _entityFormulaFields[entityId][fieldId]["MD_PROP_SUMM_GRAPHICAL_INDICATOR"] != DBNull.Value)
			{
				expressionText = (string)_entityFormulaFields[entityId][fieldId]["MD_PROP_SUMM_GRAPHICAL_INDICATOR"];
				flag = true;
			}
			else if (((ulong)fieldId & 0x20000000uL) != 0 && _entityFormulaFields[entityId][fieldId]["MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR"] != DBNull.Value)
			{
				expressionText = (string)_entityFormulaFields[entityId][fieldId]["MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR"];
				flag = true;
			}
		}
		else if (_entityFormulaFields[entityId][fieldId]["MD_PROP_FORMULA"] != DBNull.Value)
		{
			expressionText = (string)_entityFormulaFields[entityId][fieldId]["MD_PROP_FORMULA"];
			flag = true;
		}
		if (flag)
		{
			try
			{
				return _parser.Parse(entityId, expressionText);
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(959934583u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Formula evaluation failed for {0} ({1})", _projectUid, ex);
				return null;
			}
		}
		return null;
	}

	public void SetData(int entityId, Guid nodeId, int fieldId, object value)
	{
		_context.Error.SendTraceTag(8450499u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Setting value for EntityId:{0}, NodeId:{1}, FieldId:{2}", entityId, nodeId, fieldId);
		CalculatedCustomFields.Add(new Tuple<int, Guid>(fieldId, nodeId));
		if (value == null)
		{
			_context.Error.SendTraceTag(8450500u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Null value found for EntityId:{0}, FieldId:{1}", entityId, fieldId);
			value = DBNull.Value;
		}
		_context.Error.SendTraceTag(8462863u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Setting value for FieldId:{0}, Value:{1}", fieldId, PIIUtility.FormatForPIIScrub(value));
		bool flag = (fieldId & 0xE0000000u) != 0;
		int num = fieldId & 0x1FFFFFFF;
		int num2 = _propertyIndexMap[entityId][num];
		DataRow dataRow = _guidToCustomFieldGuidMap[entityId][nodeId][num2];
		DataRow dataRow2 = null;
		if (_guidPropertyMapping[entityId].ContainsKey(nodeId) && _guidPropertyMapping[entityId][nodeId].ContainsKey(fieldId))
		{
			dataRow2 = _guidPropertyMapping[entityId][nodeId][fieldId];
		}
		bool flag2 = false;
		if (_customFieldsDefinition.TryGetValue(fieldId, out var value2))
		{
			flag2 = !value2.IsMD_LOOKUP_TABLE_UIDNull();
		}
		if (flag)
		{
			bool flag3 = entityId == 0 || nodeId == GetTopLevelSummaryNode(entityId);
			bool flag4 = !flag3 && IsSummaryNode(entityId, nodeId);
			bool flag5 = !flag3 && !flag4;
			if ((!flag3 || ((ulong)fieldId & 0x20000000uL) == 0) && (!flag4 || ((ulong)fieldId & 0x40000000uL) == 0) && (!flag5 || (fieldId & 0x80000000u) == 0))
			{
				return;
			}
			if (!_multiValuedCustomFields.ContainsKey(new Tuple<int, int>(entityId, num)))
			{
				if (!object.Equals(dataRow["INDICATOR_VALUE"], value))
				{
					dataRow["INDICATOR_VALUE"] = value;
				}
				return;
			}
			DataRow[] array = null;
			switch ((EntityType)entityId)
			{
			case EntityType.Project:
				array = GetCustomFieldRowForFieldId(entityId, nodeId, num);
				break;
			case EntityType.Task:
				array = GetCustomFieldRowForFieldId(entityId, nodeId, num);
				break;
			case EntityType.Resource:
				array = GetCustomFieldRowForFieldId(entityId, nodeId, num);
				break;
			case EntityType.Assignment:
				array = GetCustomFieldRowForFieldId(entityId, nodeId, num);
				break;
			}
			DataRow[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				_ = array2[i];
				if (!object.Equals(dataRow["INDICATOR_VALUE"], value))
				{
					dataRow["INDICATOR_VALUE"] = value;
				}
			}
		}
		else
		{
			if (flag2)
			{
				return;
			}
			switch ((CustomField.Type)(byte)dataRow["FIELD_TYPE_ENUM"])
			{
			case CustomField.Type.COST:
				if (!object.Equals(DBNull.Value, value))
				{
					value = (decimal)value * 100m;
				}
				if (!object.Equals(dataRow["NUM_VALUE"], value))
				{
					dataRow["NUM_VALUE"] = value;
				}
				if (dataRow2 != null && !object.Equals(dataRow2["NUM_VALUE"], value))
				{
					dataRow2["NUM_VALUE"] = value;
				}
				break;
			case CustomField.Type.DATE:
				if (!object.Equals(dataRow["DATE_VALUE"], value))
				{
					dataRow["DATE_VALUE"] = value;
				}
				if (dataRow2 != null && !object.Equals(dataRow2["DATE_VALUE"], value))
				{
					dataRow2["DATE_VALUE"] = value;
				}
				break;
			case CustomField.Type.DURATION:
				if (!object.Equals(DBNull.Value, value))
				{
					value = (int)value * 10;
				}
				if (!object.Equals(dataRow["DUR_VALUE"], value))
				{
					dataRow["DUR_VALUE"] = value;
				}
				if (dataRow2 != null && !object.Equals(dataRow2["DUR_VALUE"], value))
				{
					dataRow2["DUR_VALUE"] = value;
				}
				break;
			case CustomField.Type.FLAG:
				if (!object.Equals(dataRow["FLAG_VALUE"], value))
				{
					dataRow["FLAG_VALUE"] = value;
				}
				if (dataRow2 != null && !object.Equals(dataRow2["FLAG_VALUE"], value))
				{
					dataRow2["FLAG_VALUE"] = value;
				}
				break;
			case CustomField.Type.NUMBER:
				if (!object.Equals(dataRow["NUM_VALUE"], value))
				{
					dataRow["NUM_VALUE"] = value;
				}
				if (dataRow2 != null && !object.Equals(dataRow2["NUM_VALUE"], value))
				{
					dataRow2["NUM_VALUE"] = value;
				}
				break;
			case CustomField.Type.TEXT:
				if (!object.Equals(dataRow["TEXT_VALUE"], value))
				{
					dataRow["TEXT_VALUE"] = value;
				}
				if (dataRow2 != null && !object.Equals(dataRow2["TEXT_VALUE"], value))
				{
					dataRow2["TEXT_VALUE"] = value;
				}
				break;
			}
		}
	}

	internal static Guid[] CleanupNodes(Guid[] nodesAll)
	{
		List<Guid> list = new List<Guid>(nodesAll.Length);
		for (int i = 0; i < nodesAll.Length; i++)
		{
			if (!ProjectMain.IsDummyGuid(nodesAll[i]))
			{
				list.Add(nodesAll[i]);
			}
		}
		return list.ToArray();
	}

	internal static Guid[] GetAllNodes(Guid[] engineNodes, DataTable table, string uidName)
	{
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < engineNodes.Length; i++)
		{
			hashtable[engineNodes[i]] = null;
		}
		if (table != null)
		{
			for (int j = 0; j < table.Rows.Count; j++)
			{
				hashtable[table.Rows[j][uidName]] = null;
			}
		}
		ArrayList arrayList = new ArrayList(hashtable.Keys);
		return CleanupNodes((Guid[])arrayList.ToArray(typeof(Guid)));
	}

	public IEnumerable<Guid> FormulaNodes(int entityId)
	{
		Guid[] result = null;
		DataTable dataTable = null;
		switch ((EntityType)entityId)
		{
		case EntityType.Project:
			dataTable = ((_userData is SchedulingData) ? ((SchedulingData)_userData).UserData.Project : null);
			result = GetAllNodes(((IQueryGuid)_engineData.Projects).QueryGuids(), dataTable, "PROJ_UID");
			break;
		case EntityType.Task:
			dataTable = ((_userData is SchedulingData) ? ((SchedulingData)_userData).UserData.Task : null);
			result = GetAllNodes(((IQueryGuid)_engineData.Tasks).QueryGuids(), dataTable, "TASK_UID");
			break;
		case EntityType.Resource:
			dataTable = ((_userData is SchedulingData) ? ((SchedulingData)_userData).UserData.ProjectResource : null);
			result = GetAllNodes(((IQueryGuid)_engineData.Resources).QueryGuids(), dataTable, "RES_UID");
			break;
		case EntityType.Assignment:
			dataTable = ((_userData is SchedulingData) ? ((SchedulingData)_userData).UserData.Assignment : null);
			result = GetAllNodes(((IQueryGuid)_engineData.Assignments).QueryGuids(), dataTable, "ASSN_UID");
			break;
		}
		return result;
	}

	public bool UsesFormula(int entityId, Guid nodeId, int fieldId)
	{
		bool flag = entityId == 0 || nodeId == GetTopLevelSummaryNode(entityId);
		bool flag2 = !flag && IsSummaryNode(entityId, nodeId);
		bool flag3 = !flag && !flag2;
		if ((fieldId & -536870912) != 0 && ((flag && ((ulong)fieldId & 0x20000000uL) == 0) || (flag2 && ((ulong)fieldId & 0x40000000uL) == 0) || (flag3 && (fieldId & 0x80000000u) == 0)))
		{
			return false;
		}
		return true;
	}

	public bool UsesSummaryNodes(int entityId)
	{
		if (entityId != 1)
		{
			return false;
		}
		return _rollupToSummaries;
	}

	public bool IsSummaryNode(int entityId, Guid nodeId)
	{
		if (entityId != 1)
		{
			return false;
		}
		if (!_taskChildren.ContainsKey(nodeId))
		{
			return false;
		}
		return true;
	}

	public Guid GetTopLevelSummaryNode(int entityId)
	{
		if (entityId != 1)
		{
			return Guid.Empty;
		}
		return _projectSummaryTask;
	}

	public Guid[] GetChildNodes(int entityId, Guid nodeId)
	{
		if (entityId != 1)
		{
			return new Guid[0];
		}
		if (!_taskChildren.ContainsKey(nodeId))
		{
			return new Guid[0];
		}
		return (Guid[])_taskChildren[nodeId].ToArray(typeof(Guid));
	}

	public int GetNumDescendants(Guid taskUid)
	{
		return _taskDescendants[taskUid];
	}

	public RollupType GetRollupType(int entityId, int fieldId)
	{
		if (entityId != 1)
		{
			return RollupType.None;
		}
		if (_entityFormulaFields == null || _entityFormulaFields[entityId] == null || !_entityFormulaFields[entityId].ContainsKey(fieldId))
		{
			return RollupType.None;
		}
		if ((fieldId & 0x80000000u) != 0 && _entityFormulaFields[entityId][fieldId]["MD_PROP_GRAPHICAL_INDICATOR"] != DBNull.Value)
		{
			return RollupType.Formula;
		}
		if (((ulong)fieldId & 0x40000000uL) != 0 && _entityFormulaFields[entityId][fieldId]["MD_PROP_SUMM_GRAPHICAL_INDICATOR"] != DBNull.Value)
		{
			return RollupType.Formula;
		}
		if (((ulong)fieldId & 0x20000000uL) != 0 && _entityFormulaFields[entityId][fieldId]["MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR"] != DBNull.Value)
		{
			return RollupType.Formula;
		}
		if (_entityFormulaFields[entityId][fieldId]["MD_AGGREGATION_TYPE_ENUM"] != DBNull.Value)
		{
			RollupType rollupType = (RollupType)(byte)_entityFormulaFields[entityId][fieldId]["MD_AGGREGATION_TYPE_ENUM"];
			FieldType fieldType = FormulaFieldType(entityId, fieldId);
			if (fieldType == FieldType.Flag)
			{
				switch (rollupType)
				{
				case RollupType.Minimum:
					rollupType = RollupType.And;
					break;
				case RollupType.Maximum:
					rollupType = RollupType.Or;
					break;
				}
			}
			return rollupType;
		}
		return RollupType.None;
	}

	public int GetProjectFirstDayOfWeek()
	{
		return _userData.GetProjectFirstDayOfWeek();
	}

	public object GetData(int entityId, Guid nodeId, int fieldId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (entityId == 1 && nodeId == _projectUid)
		{
			obj = GetDataInternal(entityId, _projectSummaryTask, fieldId, canChangeEntity: true);
		}
		else if (entityId == 0 && nodeId != _projectUid)
		{
			obj = GetDataInternal(entityId, _projectUid, fieldId, canChangeEntity: true);
			if (obj != null && obj is AbsDateTime val)
			{
				obj = ((!((AbsDateTime)(ref val)).IsNA) ? ((object)((AbsDateTime)(ref val)).ToDateTime()) : null);
			}
		}
		else
		{
			obj = GetDataInternal(entityId, nodeId, fieldId, canChangeEntity: true);
		}
		if (obj == null)
		{
			obj = GetDefaultValue(fieldId);
		}
		return obj;
	}

	private object GetDataInternal(int entityId, Guid nodeId, int fieldId, bool canChangeEntity)
	{
		object obj = null;
		if (!CalculatedCustomFields.Contains(new Tuple<int, Guid>(fieldId, nodeId)))
		{
			obj = _userData.GetData(entityId, nodeId, fieldId);
		}
		switch ((EntityType)entityId)
		{
		case EntityType.Project:
			if (obj == null)
			{
				obj = GetProjectData(nodeId, fieldId, canChangeEntity);
			}
			break;
		case EntityType.Task:
			if (obj == null)
			{
				obj = GetTaskData(nodeId, fieldId);
			}
			break;
		case EntityType.Resource:
			if (obj == null)
			{
				obj = GetResourceData(nodeId, fieldId);
			}
			break;
		case EntityType.Assignment:
			if (obj == null)
			{
				obj = GetAssignmentData(nodeId, fieldId);
			}
			break;
		}
		if (obj != null)
		{
			if (obj is LookupTableValueData)
			{
				return _lookupTableValues[((LookupTableValueData)obj).LTGuid].Item2;
			}
			if (obj is List<LookupTableValueData>)
			{
				List<LookupTableValueData> source = (List<LookupTableValueData>)obj;
				List<Tuple<decimal, object>> list = source.Select((LookupTableValueData t) => _lookupTableValues[t.LTGuid]).ToList();
				list.Sort();
				return PSDBUtility.EnumerableToString(list.Select((Tuple<decimal, object> t) => t.Item2));
			}
		}
		if (obj == null && (CustomFields.IsEnterpriseCustomField(fieldId) || CustomFields.IsLocalCustomField(CustomFields.ConvertMdPropIdToMdPropUId(fieldId))))
		{
			int field = fieldId & 0x1FFFFFFF;
			DataRow[] array = null;
			switch ((EntityType)entityId)
			{
			case EntityType.Project:
				array = GetCustomFieldRowForFieldId(entityId, nodeId, field);
				break;
			case EntityType.Task:
				array = GetCustomFieldRowForFieldId(entityId, nodeId, field);
				break;
			case EntityType.Resource:
				array = GetCustomFieldRowForFieldId(entityId, nodeId, field);
				break;
			case EntityType.Assignment:
				array = GetCustomFieldRowForFieldId(entityId, nodeId, field);
				break;
			}
			if (array != null && array.Length > 1)
			{
				List<Tuple<decimal, object>> list2 = new List<Tuple<decimal, object>>(array.Length);
				DataRow[] array2 = array;
				foreach (DataRow dataRow in array2)
				{
					try
					{
						Guid key = new Guid(dataRow["CODE_VALUE"].ToString());
						if (_lookupTableValues.TryGetValue(key, out var value))
						{
							list2.Add(value);
						}
					}
					catch (FormatException)
					{
					}
				}
				if (list2.Count == 0)
				{
					return null;
				}
				list2.Sort();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("{0}", list2[0].Item2.ToString());
				for (int num2 = 1; num2 < list2.Count; num2++)
				{
					stringBuilder.AppendFormat(",{0}", list2[num2].Item2.ToString());
				}
				return stringBuilder.ToString();
			}
			DataRow dataRow2 = null;
			if (array != null)
			{
				dataRow2 = array[0];
			}
			if (dataRow2 != null && dataRow2["CODE_VALUE"] == DBNull.Value)
			{
				switch ((CustomField.Type)(byte)dataRow2["FIELD_TYPE_ENUM"])
				{
				case CustomField.Type.COST:
					if (dataRow2["NUM_VALUE"] != DBNull.Value)
					{
						obj = (decimal)dataRow2["NUM_VALUE"] / 100m;
					}
					break;
				case CustomField.Type.DATE:
					if (dataRow2["DATE_VALUE"] != DBNull.Value)
					{
						obj = dataRow2["DATE_VALUE"];
					}
					break;
				case CustomField.Type.DURATION:
					if (dataRow2["DUR_VALUE"] != DBNull.Value)
					{
						obj = (int)dataRow2["DUR_VALUE"] / 10;
					}
					break;
				case CustomField.Type.FLAG:
					if (dataRow2["FLAG_VALUE"] != DBNull.Value)
					{
						obj = dataRow2["FLAG_VALUE"];
					}
					break;
				case CustomField.Type.NUMBER:
					if (dataRow2["NUM_VALUE"] != DBNull.Value)
					{
						obj = dataRow2["NUM_VALUE"];
					}
					break;
				case CustomField.Type.TEXT:
					if (dataRow2["TEXT_VALUE"] != DBNull.Value)
					{
						obj = dataRow2["TEXT_VALUE"];
					}
					break;
				}
			}
			if (dataRow2 != null && dataRow2["CODE_VALUE"] != DBNull.Value)
			{
				Tuple<decimal, object> value2 = null;
				if (_lookupTableValues.TryGetValue((Guid)dataRow2["CODE_VALUE"], out value2))
				{
					switch ((CustomField.Type)(byte)dataRow2["FIELD_TYPE_ENUM"])
					{
					case CustomField.Type.COST:
						obj = FormulaConvert.ToNumber(TextConverter, value2.Item2) / 100.0;
						break;
					case CustomField.Type.DURATION:
					{
						bool valid = true;
						obj = FormulaConvert.ToInt32(TextConverter, value2.Item2, ref valid) / 10;
						break;
					}
					default:
						obj = value2.Item2;
						break;
					}
				}
			}
			if (!canChangeEntity && obj == null && !IsLookupTableCustomField(entityId, fieldId))
			{
				obj = GetDefaultValue(fieldId);
			}
		}
		return obj;
	}

	private object GetDefaultValue(int fieldId)
	{
		int key = fieldId & 0x1FFFFFFF;
		if (_customFieldsDefinition.ContainsKey(key))
		{
			switch ((CustomField.Type)_customFieldsDefinition[key].MD_PROP_TYPE_ENUM)
			{
			case CustomField.Type.COST:
				return 0.0m;
			case CustomField.Type.DATE:
				return FormulaConvert.InternalBaseDate;
			case CustomField.Type.DURATION:
				return 0;
			case CustomField.Type.FLAG:
				return false;
			case CustomField.Type.NUMBER:
				return 0.0;
			case CustomField.Type.TEXT:
				return string.Empty;
			}
		}
		return null;
	}

	private DataRow[] GetCustomFieldRowForFieldId(int entityId, Guid nodeId, int field)
	{
		Tuple<Guid, int> key = new Tuple<Guid, int>(nodeId, field);
		if (_resultsCustomFieldsDictionary[entityId] != null && _resultsCustomFieldsDictionary[entityId].ContainsKey(key))
		{
			return _resultsCustomFieldsDictionary[entityId][key];
		}
		if (_guidToCustomFieldGuidMap[entityId] != null && _guidToCustomFieldGuidMap[entityId].ContainsKey(nodeId) && _propertyIndexMap[entityId].ContainsKey(field))
		{
			return new DataRow[1] { _guidToCustomFieldGuidMap[entityId][nodeId][_propertyIndexMap[entityId][field]] };
		}
		if (_deletedCustomFieldsDictionary != null && _deletedCustomFieldsDictionary.Contains(new Tuple<Guid, int>(nodeId, field)))
		{
			return null;
		}
		if (_dataCustomFieldsDictionary[entityId].ContainsKey(key))
		{
			return _dataCustomFieldsDictionary[entityId][key];
		}
		return null;
	}

	public BasicCalendar GetCalendar(string name)
	{
		return _userData.GetCalendar(name);
	}

	public BasicCalendar GetBasicStandardCalendar()
	{
		if (_calendarAdapterUtilities == null)
		{
			_calendarAdapterUtilities = new CalendarAdapterUtilities(_context);
		}
		return GetCalendar(_calendarAdapterUtilities.StandardCalendarName);
	}

	public IPlatformContext GetPlatformContext()
	{
		return _context;
	}

	private object GetProjectData(Guid nodeId, int fieldId, bool canChangeEntity)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = null;
		object obj = null;
		IProject val = _engineData.Projects[nodeId];
		if (val == null)
		{
			return null;
		}
		if (_guidEntityMapping[0].ContainsKey(nodeId))
		{
			dataRow = _guidEntityMapping[0][nodeId];
		}
		switch (fieldId)
		{
		case 37748835:
			obj = AbsDateTime.op_Implicit(val.Current);
			break;
		case 37748739:
			obj = AbsDateTime.op_Implicit(val.Finish);
			break;
		case 37748738:
			obj = AbsDateTime.op_Implicit(val.Start);
			break;
		case 37748805:
			obj = AbsDateTime.op_Implicit(val.Status);
			break;
		case 37748842:
			obj = ((ISchedulingEngineDataTable)_engineData.Resources).Count;
			break;
		case 37748865:
			obj = ((ISchedulingEngineDataTable)_engineData.Tasks).Count;
			break;
		case 37748742:
			if (HaveColumn(dataRow, "PROJ_CREATION_DATE"))
			{
				obj = dataRow["PROJ_CREATION_DATE"];
			}
			break;
		case 37748769:
			if (HaveColumn(dataRow, "PROJ_OPT_DEF_FINISH_TIME"))
			{
				obj = dataRow["PROJ_OPT_DEF_FINISH_TIME"];
			}
			break;
		case 37748764:
			if (HaveColumn(dataRow, "PROJ_OPT_DEF_START_TIME"))
			{
				obj = dataRow["PROJ_OPT_DEF_START_TIME"];
			}
			break;
		case 37748743:
			if (HaveColumn(dataRow, "MOD_DATE"))
			{
				obj = dataRow["MOD_DATE"];
			}
			break;
		case 37748765:
			if (HaveColumn(dataRow, "PROJ_OPT_MINUTES_PER_DAY"))
			{
				obj = dataRow["PROJ_OPT_MINUTES_PER_DAY"];
			}
			break;
		case 37748766:
			if (HaveColumn(dataRow, "PROJ_OPT_MINUTES_PER_WEEK"))
			{
				obj = dataRow["PROJ_OPT_MINUTES_PER_WEEK"];
			}
			break;
		case 37748833:
			obj = ((!HaveColumn(dataRow, "PROJ_NAME")) ? _projectName : dataRow["PROJ_NAME"]);
			break;
		case 37748748:
			if (HaveColumn(dataRow, "PROJ_PROP_AUTHOR"))
			{
				obj = dataRow["PROJ_PROP_AUTHOR"];
			}
			break;
		case 37748750:
			if (HaveColumn(dataRow, "CAL_UID"))
			{
				obj = _hardToCalcFields.GetCalendarName((Guid)dataRow["CAL_UID"]);
			}
			break;
		case 37748745:
			if (HaveColumn(dataRow, "PROJ_PROP_SUBJECT"))
			{
				obj = dataRow["PROJ_PROP_SUBJECT"];
			}
			break;
		case 37748744:
			if (HaveColumn(dataRow, "PROJ_PROP_TITLE"))
			{
				obj = dataRow["PROJ_PROP_TITLE"];
			}
			break;
		}
		if (obj == null && canChangeEntity)
		{
			obj = GetDataInternal(1, _projectSummaryTask, fieldId, canChangeEntity);
		}
		return obj;
	}

	private object GetTaskData(Guid nodeId, int fieldId)
	{
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = null;
		object obj = null;
		ITask val = _engineData.Tasks[nodeId];
		if (val == null)
		{
			return null;
		}
		if (_guidEntityMapping[1].ContainsKey(nodeId))
		{
			dataRow = _guidEntityMapping[1][nodeId];
		}
		switch (fieldId)
		{
		case 188744852:
			obj = (decimal)val.BudgetCost / 100m;
			break;
		case 188744851:
			obj = (decimal)val.BudgetWork / 1000m;
			break;
		case 188743687:
			obj = (decimal)val.ActualCost / 100m;
			break;
		case 188743849:
			obj = (decimal)val.ActualOvertimeCost / 100m;
			break;
		case 188743685:
			obj = (decimal)val.Cost / 100m;
			break;
		case 188743688:
			obj = (decimal)val.FixedCost / 100m;
			break;
		case 188743848:
			obj = (decimal)val.OvertimeCost / 100m;
			break;
		case 188743690:
			obj = (decimal)val.RemainingCost / 100m;
			break;
		case 188743850:
			obj = (decimal)val.RemainingOvertimeCost / 100m;
			break;
		case 188743722:
			obj = AbsDateTime.op_Implicit(val.ActualFinish);
			break;
		case 188743721:
			obj = AbsDateTime.op_Implicit(val.ActualStart);
			break;
		case 188743698:
			obj = AbsDateTime.op_Implicit(((TaskConstraint)(ref val.Constraints[0])).Time);
			break;
		case 188744117:
			obj = AbsDateTime.op_Implicit(val.Deadline);
			break;
		case 188743718:
			obj = AbsDateTime.op_Implicit(val.EarlyFinish);
			break;
		case 188743717:
			obj = AbsDateTime.op_Implicit(val.EarlyStart);
			break;
		case 188743716:
			obj = AbsDateTime.op_Implicit(val.Finish);
			break;
		case 188744964:
			obj = AbsDateTime.op_Implicit(val.FreeformFinish);
			break;
		case 188743720:
			obj = AbsDateTime.op_Implicit(val.LateFinish);
			break;
		case 188743719:
			obj = AbsDateTime.op_Implicit(val.LateStart);
			break;
		case 188744050:
			obj = AbsDateTime.op_Implicit(val.PreleveledFinish);
			break;
		case 188744049:
			obj = AbsDateTime.op_Implicit(val.PreleveledStart);
			break;
		case 188743779:
			obj = AbsDateTime.op_Implicit(val.Resume);
			break;
		case 188743715:
			obj = AbsDateTime.op_Implicit(val.Start);
			break;
		case 188744963:
			obj = AbsDateTime.op_Implicit(val.FreeformStart);
			break;
		case 188743780:
			obj = AbsDateTime.op_Implicit(val.Stop);
			break;
		case 188743708:
			obj = val.ActualDuration.Units / 10;
			break;
		case 188743709:
			obj = val.Duration.Units / 10;
			break;
		case 188744968:
			obj = val.FreeformDuration.Units / 10;
			break;
		case 188744119:
			obj = val.FinishSlack.Units / 10;
			break;
		case 188743701:
			obj = val.FreeSlack.Units / 10;
			break;
		case 188743700:
			obj = val.LevelingDelay.Units / 10;
			break;
		case 188743711:
			obj = val.RemainingDuration.Units / 10;
			break;
		case 188744118:
			obj = val.StartSlack.Units / 10;
			break;
		case 188743702:
			obj = val.TotalSlack.Units / 10;
			break;
		case 188743699:
			obj = val.IsCritical;
			break;
		case 188744076:
			obj = val.Estimated;
			break;
		case 188744079:
			obj = val.IgnoreResourceCalendar;
			break;
		case 188743933:
			obj = val.LevelingAdjustsAssignment;
			break;
		case 188743905:
			obj = val.IsOverallocated;
			break;
		case 188744057:
			obj = val.AssignmentRollup;
			break;
		case 188744959:
			obj = val.IsActive;
			break;
		case 188744960:
			obj = val.IsFreeform;
			break;
		case 188743712:
			obj = val.PercentComplete;
			break;
		case 188743697:
			obj = ((TaskConstraint)(ref val.Constraints[0])).Type;
			break;
		case 188743880:
			obj = val.FixedCostAccrual;
			break;
		case 188743765:
		case 188743929:
			obj = val.OutlineLevel;
			break;
		case 188743705:
			obj = val.Priority;
			break;
		case 188744223:
			obj = val.Status;
			break;
		case 188743713:
			obj = val.PercentWorkComplete;
			break;
		case 188743844:
			obj = (decimal)val.ActualOvertimeWork / 1000m;
			break;
		case 188743682:
			obj = (decimal)val.ActualWork / 1000m;
			break;
		case 188743843:
			obj = (decimal)val.OvertimeWork / 1000m;
			break;
		case 188743846:
			obj = (decimal)val.RegularWork / 1000m;
			break;
		case 188743845:
			obj = (decimal)val.RemainingOvertimeWork / 1000m;
			break;
		case 188743684:
			obj = (decimal)val.RemainingWork / 1000m;
			break;
		case 188743680:
			obj = (decimal)val.Work / 1000m;
			break;
		case 188743689:
			if (HaveColumn(dataRow, "TASK_COST_VAR"))
			{
				obj = (decimal)dataRow["TASK_COST_VAR"] / 100m;
			}
			break;
		case 188743800:
			if (HaveColumn(dataRow, "TASK_ACWP"))
			{
				obj = (decimal)dataRow["TASK_ACWP"] / 100m;
			}
			break;
		case 188743691:
			if (HaveColumn(dataRow, "TASK_BCWP"))
			{
				obj = (decimal)dataRow["TASK_BCWP"] / 100m;
			}
			break;
		case 188743692:
			if (HaveColumn(dataRow, "TASK_BCWS"))
			{
				obj = (decimal)dataRow["TASK_BCWS"] / 100m;
			}
			break;
		case 188744217:
			if (HaveColumn(dataRow, "TASK_CPI"))
			{
				obj = dataRow["TASK_CPI"];
			}
			break;
		case 188743763:
			if (HaveColumn(dataRow, "TASK_CV"))
			{
				obj = (decimal)dataRow["TASK_CV"] / 100m;
			}
			break;
		case 188744219:
			if (HaveColumn(dataRow, "TASK_CV") && HaveColumn(dataRow, "TASK_BCWP"))
			{
				decimal num3 = (decimal)dataRow["TASK_CV"] / 100m;
				decimal num4 = (decimal)dataRow["TASK_BCWP"] / 100m;
				obj = ((num4 == 0.0m) ? 0.0m : (num3 / num4 * 100m));
			}
			break;
		case 188744221:
			if (HaveColumn(dataRow, "TASK_EAC"))
			{
				obj = (decimal)dataRow["TASK_EAC"] / 100m;
			}
			break;
		case 188744218:
			if (HaveColumn(dataRow, "TASK_SPI"))
			{
				obj = dataRow["TASK_SPI"];
			}
			break;
		case 188743693:
			if (HaveColumn(dataRow, "TASK_SV"))
			{
				obj = (decimal)dataRow["TASK_SV"] / 100m;
			}
			break;
		case 188744220:
			if (HaveColumn(dataRow, "TASK_SV") && HaveColumn(dataRow, "TASK_BCWS"))
			{
				decimal num = (decimal)dataRow["TASK_SV"] / 100m;
				decimal num2 = (decimal)dataRow["TASK_BCWS"] / 100m;
				obj = ((num2 == 0.0m) ? 0.0m : (num / num2 * 100m));
			}
			break;
		case 188744222:
			if (HaveColumn(dataRow, "TASK_TCPI"))
			{
				obj = dataRow["TASK_TCPI"];
			}
			break;
		case 188744121:
			if (HaveColumn(dataRow, "TASK_VAC"))
			{
				obj = (decimal)dataRow["TASK_VAC"] / 100m;
			}
			break;
		case 188743726:
			if (HaveColumn(dataRow, "TASK_FINISH_VAR"))
			{
				obj = (int)dataRow["TASK_FINISH_VAR"] / 10;
			}
			break;
		case 188743725:
			if (HaveColumn(dataRow, "TASK_START_VAR"))
			{
				obj = (int)dataRow["TASK_START_VAR"] / 10;
			}
			break;
		case 188743773:
			if (HaveColumn(dataRow, "CREATED_DATE"))
			{
				obj = (DateTime)dataRow["CREATED_DATE"];
			}
			break;
		case 188744832:
			if (HaveColumn(dataRow, "TASK_COMMITMENT_START"))
			{
				obj = (DateTime)dataRow["TASK_COMMITMENT_START"];
			}
			break;
		case 188744833:
			if (HaveColumn(dataRow, "TASK_COMMITMENT_FINISH"))
			{
				obj = (DateTime)dataRow["TASK_COMMITMENT_FINISH"];
			}
			break;
		case 188743710:
			if (HaveColumn(dataRow, "TASK_DUR_VAR"))
			{
				obj = (int)dataRow["TASK_DUR_VAR"] / 10;
			}
			break;
		case 188743931:
			obj = GetAssignmentData(nodeId, 255852619);
			break;
		case 188743791:
			obj = GetAssignmentData(nodeId, 255852618);
			break;
		case 188743790:
			obj = GetAssignmentData(nodeId, 255852616);
			break;
		case 188743930:
			obj = GetAssignmentData(nodeId, 255852617);
			break;
		case 188744126:
			obj = false;
			break;
		case 188743812:
			if (HaveColumn(dataRow, "TASK_IS_EFFORT_DRIVEN"))
			{
				obj = dataRow["TASK_IS_EFFORT_DRIVEN"];
			}
			break;
		case 188743912:
			if (HaveColumn(dataRow, "TASK_IS_EXTERNAL"))
			{
				obj = dataRow["TASK_IS_EXTERNAL"];
			}
			break;
		case 188743932:
			if (HaveColumn(dataRow, "TASK_LEVELING_CAN_SPLIT"))
			{
				obj = dataRow["TASK_LEVELING_CAN_SPLIT"];
			}
			break;
		case 188743778:
			if (HaveColumn(dataRow, "TASK_HAS_LINKED_FIELDS"))
			{
				obj = dataRow["TASK_HAS_LINKED_FIELDS"];
			}
			break;
		case 188743751:
			if (HaveColumn(dataRow, "TASK_IS_MARKED"))
			{
				obj = dataRow["TASK_IS_MARKED"];
			}
			break;
		case 188743704:
			if (HaveColumn(dataRow, "TASK_IS_MILESTONE"))
			{
				obj = dataRow["TASK_IS_MILESTONE"];
			}
			break;
		case 188743809:
			if (HaveColumn(dataRow, "TASK_IS_RECURRING"))
			{
				obj = dataRow["TASK_IS_RECURRING"];
			}
			break;
		case 188743926:
			if (HaveColumn(dataRow, "TASK_IS_READONLY_SUBPROJ"))
			{
				obj = dataRow["TASK_IS_READONLY_SUBPROJ"];
			}
			break;
		case 188743772:
			if (HaveColumn(dataRow, "TASK_IS_SUMMARY"))
			{
				obj = dataRow["TASK_IS_SUMMARY"];
			}
			break;
		case 188743703:
		{
			int taskId = _hardToCalcFields.GetTaskId(nodeId);
			obj = ((taskId > 0) ? ((object)taskId) : null);
			break;
		}
		case 188743782:
			obj = _hardToCalcFields.GetTaskOutlineNumber(nodeId);
			break;
		case 188743727:
			obj = _hardToCalcFields.GetPredecessors(nodeId);
			break;
		case 188743728:
			obj = _hardToCalcFields.GetSuccessors(nodeId);
			break;
		case 188743766:
			if (HaveColumn(dataRow, "TASK_WINPROJ_UNIQUE_ID"))
			{
				obj = dataRow["TASK_WINPROJ_UNIQUE_ID"];
			}
			break;
		case 188743696:
			if (HaveColumn(dataRow, "TASK_WBS"))
			{
				obj = dataRow["TASK_WBS"];
			}
			break;
		case 188743777:
			obj = ((ISchedulingEngineDataTable)_engineData.Tasks).Count;
			break;
		case 188744131:
			obj = null;
			break;
		case 188743808:
			if (HaveColumn(dataRow, "TASK_TYPE"))
			{
				obj = dataRow["TASK_TYPE"];
			}
			break;
		case 188744799:
			if (HaveColumn(dataRow, "TASK_PHY_PCT_COMP"))
			{
				obj = dataRow["TASK_PHY_PCT_COMP"];
			}
			break;
		case 188743683:
			if (HaveColumn(dataRow, "TASK_WORK_VAR"))
			{
				obj = (decimal)dataRow["TASK_WORK_VAR"] / 1000m;
			}
			break;
		case 188744820:
			if (HaveColumn(dataRow, "TASK_ACT_OVT_WORK_PROT"))
			{
				obj = (decimal)dataRow["TASK_ACT_OVT_WORK_PROT"] / 1000m;
			}
			break;
		case 188744819:
			if (HaveColumn(dataRow, "TASK_ACT_WORK_PROT"))
			{
				obj = (decimal)dataRow["TASK_ACT_WORK_PROT"] / 1000m;
			}
			break;
		case 188743774:
			if (HaveColumn(dataRow, "TASK_NOTES"))
			{
				obj = dataRow["TASK_NOTES"];
			}
			break;
		case 188743764:
			obj = GetProjectData(_projectUid, 37748833, canChangeEntity: false);
			break;
		case 188743793:
			obj = _hardToCalcFields.Groups(nodeId);
			break;
		case 188743730:
			obj = _hardToCalcFields.Initials(nodeId);
			break;
		case 188743729:
			obj = _hardToCalcFields.Names(nodeId);
			break;
		case 188744029:
			obj = _hardToCalcFields.Phonetics(nodeId);
			break;
		case 188743706:
			obj = null;
			break;
		case 188744082:
			obj = _hardToCalcFields.GetCalendarName(nodeId);
			break;
		case 188743897:
			if (HaveColumn(dataRow, "TASK_HYPERLINK_FRIENDLY_NAME"))
			{
				obj = dataRow["TASK_HYPERLINK_FRIENDLY_NAME"];
			}
			break;
		case 188743898:
		case 188743900:
			if (HaveColumn(dataRow, "TASK_HYPERLINK_ADDRESS"))
			{
				obj = dataRow["TASK_HYPERLINK_ADDRESS"];
			}
			break;
		case 188743899:
			if (HaveColumn(dataRow, "TASK_HYPERLINK_SUB_ADDRESS"))
			{
				obj = dataRow["TASK_HYPERLINK_SUB_ADDRESS"];
			}
			break;
		case 188743792:
			if (HaveColumn(dataRow, "TASK_CONTACT"))
			{
				obj = dataRow["TASK_CONTACT"];
			}
			break;
		case 188743694:
			if (HaveColumn(dataRow, "TASK_NAME"))
			{
				obj = dataRow["TASK_NAME"];
			}
			else if (nodeId == _projectSummaryTask)
			{
				obj = GetProjectData(_projectUid, 37748833, canChangeEntity: false);
			}
			break;
		default:
		{
			IWinProjProjectData winProjProjectData = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(new System.Version(14, 0));
			if (winProjProjectData.IsBaselineProperty(_context.Dal, fieldId))
			{
				string baselinePropertySqlName = winProjProjectData.GetBaselinePropertySqlName(_context.Dal, fieldId);
				int baselineIndexFromSqlName = GetBaselineIndexFromSqlName(baselinePropertySqlName);
				baselinePropertySqlName = baselinePropertySqlName.Remove(baselinePropertySqlName.LastIndexOf('_')).Replace("TB_BASE_EST_", "TB_BASE_");
				if (!_taskBaselineValues.ContainsKey(nodeId) || !_taskBaselineValues[nodeId].ContainsKey(baselineIndexFromSqlName))
				{
					break;
				}
				obj = _taskBaselineValues[nodeId][baselineIndexFromSqlName][baselinePropertySqlName];
				if (WinProjProjectData.IsFreeformBaselineProperty(fieldId) && obj == DBNull.Value)
				{
					int pid = WinProjProjectData.ConvertBaselineFreeformPidToScheduled(fieldId);
					baselinePropertySqlName = winProjProjectData.GetBaselinePropertySqlName(_context.Dal, pid).Remove(baselinePropertySqlName.LastIndexOf('_'));
					obj = _taskBaselineValues[nodeId][baselineIndexFromSqlName][baselinePropertySqlName];
				}
				if (obj != null && obj != DBNull.Value)
				{
					switch (baselinePropertySqlName)
					{
					case "TB_BASE_COST":
					case "TB_BASE_FIXED_COST":
					case "TB_BASE_BUDGET_COST":
						obj = (decimal)obj / 100m;
						break;
					case "TB_BASE_DUR":
						obj = (int)obj / 10;
						break;
					case "TB_BASE_WORK":
					case "TB_BASE_BUDGET_WORK":
						obj = (decimal)obj / 1000m;
						break;
					case "TB_BASE_START":
					case "TB_BASE_FINISH":
						obj = (DateTime)obj;
						break;
					}
				}
			}
			else
			{
				obj = ProjectMain.PropertyGetValue(1, _guidPropertyMapping, nodeId, fieldId);
			}
			break;
		}
		case 188743775:
		case 188743776:
		case 188744129:
		case 188744130:
			break;
		}
		return obj;
	}

	internal static bool HaveColumn(DataRow row, string columnName)
	{
		if (row != null)
		{
			return row[columnName] != DBNull.Value;
		}
		return false;
	}

	private static int GetBaselineIndexFromSqlName(string baselineColumn)
	{
		int num = baselineColumn.Length - 1;
		while (num >= 0 && char.IsDigit(baselineColumn[num]))
		{
			num--;
		}
		return int.Parse(baselineColumn.Substring(num + 1), CultureInfo.InvariantCulture);
	}

	private object GetResourceData(Guid nodeId, int fieldId)
	{
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = null;
		object obj = null;
		IResource val = _engineData.Resources[nodeId];
		if (val == null)
		{
			return null;
		}
		if (_guidEntityMapping[2].ContainsKey(nodeId))
		{
			dataRow = _guidEntityMapping[2][nodeId];
		}
		switch (fieldId)
		{
		case 205521650:
			obj = (decimal)val.BudgetCost / 100m;
			break;
		case 205521649:
			obj = val.BudgetWork / 1000;
			break;
		case 205520907:
			obj = (decimal)val.ActualCost / 100m;
			break;
		case 205520944:
			obj = (decimal)val.ActualOvertimeCost / 100m;
			break;
		case 205520943:
			obj = (decimal)val.OvertimeCost / 100m;
			break;
		case 205520903:
			obj = val.OvertimeRate;
			break;
		case 205520917:
			obj = (decimal)val.RemainingCost / 100m;
			break;
		case 205520945:
			obj = (decimal)val.RemainingOvertimeCost / 100m;
			break;
		case 205520902:
			obj = val.StandardRate;
			break;
		case 205520908:
			obj = (decimal)val.Cost / 100m;
			break;
		case 205520914:
			obj = (decimal)val.CostPerUse / 100m;
			break;
		case 205521059:
			obj = val.CanLevel;
			break;
		case 205520921:
			obj = val.IsOverallocated;
			break;
		case 205520915:
			obj = val.AccrueAt;
			break;
		case 205520900:
			obj = val.MaxUnits;
			break;
		case 205520922:
			obj = val.PeakUnits;
			break;
		case 205520935:
			obj = val.ActualOvertimeWork / 1000;
			break;
		case 205520910:
			obj = val.ActualWork / 1000;
			break;
		case 205520912:
			obj = val.OvertimeWork / 1000;
			break;
		case 205520934:
			obj = val.RegularWork / 1000;
			break;
		case 205520936:
			obj = val.RemainingOvertimeWork / 1000;
			break;
		case 205520918:
			obj = val.RemainingWork / 1000;
			break;
		case 205520909:
			obj = val.Work / 1000;
			break;
		case 205521056:
			obj = null;
			break;
		case 205520920:
			if (HaveColumn(dataRow, "RES_COST_VAR"))
			{
				obj = (decimal)dataRow["RES_COST_VAR"] / 100m;
			}
			break;
		case 205521158:
			if (HaveColumn(dataRow, "RES_ASSN_FINISH"))
			{
				obj = dataRow["RES_ASSN_FINISH"];
			}
			break;
		case 205521161:
			if (HaveColumn(dataRow, "RES_ASSN_START"))
			{
				obj = dataRow["RES_ASSN_START"];
			}
			break;
		case 205520953:
			if (HaveColumn(dataRow, "RES_AVAIL_FROM"))
			{
				obj = dataRow["RES_AVAIL_FROM"];
			}
			break;
		case 205520954:
			if (HaveColumn(dataRow, "RES_AVAIL_TO"))
			{
				obj = dataRow["RES_AVAIL_TO"];
			}
			break;
		case 205521162:
			obj = GetAssignmentData(nodeId, 255852619);
			break;
		case 205521163:
			obj = GetAssignmentData(nodeId, 255852618);
			break;
		case 205521157:
			obj = GetAssignmentData(nodeId, 255852616);
			break;
		case 205521160:
			obj = GetAssignmentData(nodeId, 255852617);
			break;
		case 205520930:
			if (HaveColumn(dataRow, "RES_HAS_LINKED_FIELDS"))
			{
				obj = dataRow["RES_HAS_LINKED_FIELDS"];
			}
			break;
		case 205520896:
		{
			int resourceId = _hardToCalcFields.GetResourceId(nodeId);
			obj = ((resourceId > 0) ? ((object)resourceId) : null);
			break;
		}
		case 205520929:
			obj = ((ISchedulingEngineDataTable)_engineData.Resources).Count;
			break;
		case 205521194:
			if (HaveColumn(dataRow, "RES_TYPE"))
			{
				obj = dataRow["RES_TYPE"];
			}
			break;
		case 205521168:
			if (HaveColumn(dataRow, "RES_WORKGROUP_MESSAGING"))
			{
				obj = dataRow["RES_WORKGROUP_MESSAGING"];
			}
			break;
		case 205520919:
			if (HaveColumn(dataRow, "RES_WORK_VAR"))
			{
				obj = (decimal)dataRow["RES_WORK_VAR"] / 1000m;
			}
			break;
		case 205520925:
			if (HaveColumn(dataRow, "RES_PCT_WORK_COMPLETE"))
			{
				obj = dataRow["RES_PCT_WORK_COMPLETE"];
			}
			break;
		case 205521617:
			if (HaveColumn(dataRow, "RES_ACT_OVT_WORK_PROT"))
			{
				obj = (decimal)dataRow["RES_ACT_OVT_WORK_PROT"] / 1000m;
			}
			break;
		case 205521616:
			if (HaveColumn(dataRow, "RES_ACT_WORK_PROT"))
			{
				obj = (decimal)dataRow["RES_ACT_WORK_PROT"] / 1000m;
			}
			break;
		case 205520901:
			obj = _hardToCalcFields.GetCalendarName(nodeId);
			break;
		case 205521202:
			obj = false;
			break;
		case 205520924:
			if (HaveColumn(dataRow, "RES_NOTES"))
			{
				obj = dataRow["RES_NOTES"];
			}
			break;
		case 205521169:
			obj = GetProjectData(_projectUid, 37748833, canChangeEntity: false);
			break;
		case 205520906:
			if (HaveColumn(dataRow, "RES_CODE"))
			{
				obj = dataRow["RES_CODE"];
			}
			break;
		case 205520931:
			if (HaveColumn(dataRow, "WRES_EMAIL"))
			{
				obj = dataRow["WRES_EMAIL"];
			}
			break;
		case 205520899:
			if (HaveColumn(dataRow, "RES_GROUP"))
			{
				obj = dataRow["RES_GROUP"];
			}
			break;
		case 205521034:
			if (HaveColumn(dataRow, "RES_HYPERLINK_FRIENDLY_NAME"))
			{
				obj = dataRow["RES_HYPERLINK_FRIENDLY_NAME"];
			}
			break;
		case 205521035:
		case 205521037:
			if (HaveColumn(dataRow, "RES_HYPERLINK_ADDRESS"))
			{
				obj = dataRow["RES_HYPERLINK_ADDRESS"];
			}
			break;
		case 205521036:
			if (HaveColumn(dataRow, "RES_HYPERLINK_SUB_ADDRESS"))
			{
				obj = dataRow["RES_HYPERLINK_SUB_ADDRESS"];
			}
			break;
		case 205520898:
			if (HaveColumn(dataRow, "RES_INITIALS"))
			{
				obj = dataRow["RES_INITIALS"];
			}
			break;
		case 205521195:
			if (HaveColumn(dataRow, "RES_MATERIAL_LABEL"))
			{
				obj = dataRow["RES_MATERIAL_LABEL"];
			}
			break;
		case 205520897:
			if (HaveColumn(dataRow, "RES_NAME"))
			{
				obj = dataRow["RES_NAME"];
			}
			break;
		case 205521148:
			if (HaveColumn(dataRow, "RES_PHONETICS"))
			{
				obj = dataRow["RES_PHONETICS"];
			}
			break;
		case 205521207:
			if (HaveColumn(dataRow, "WRES_ACCOUNT"))
			{
				obj = dataRow["WRES_ACCOUNT"];
			}
			break;
		default:
		{
			IWinProjProjectData winProjProjectData = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(new System.Version(14, 0));
			if (winProjProjectData.IsBaselineProperty(_context.Dal, fieldId))
			{
				string baselinePropertySqlName = winProjProjectData.GetBaselinePropertySqlName(_context.Dal, fieldId);
				int baselineIndexFromSqlName = GetBaselineIndexFromSqlName(baselinePropertySqlName);
				baselinePropertySqlName = baselinePropertySqlName.Remove(baselinePropertySqlName.LastIndexOf('_'));
				if (_resourceBaselineValues.ContainsKey(nodeId) && _resourceBaselineValues[nodeId].ContainsKey(baselineIndexFromSqlName))
				{
					obj = _resourceBaselineValues[nodeId][baselineIndexFromSqlName][baselinePropertySqlName];
					switch (baselinePropertySqlName)
					{
					case "TB_BASE_COST":
					case "TB_BASE_BUDGET_COST":
						obj = (decimal)obj / 100m;
						break;
					case "TB_BASE_WORK":
					case "TB_BASE_BUDGET_WORK":
						obj = (decimal)obj / 1000m;
						break;
					}
				}
			}
			else
			{
				obj = ProjectMain.PropertyGetValue(2, _guidPropertyMapping, nodeId, fieldId);
			}
			break;
		}
		case 205520923:
		case 205520947:
		case 205520948:
		case 205520949:
		case 205520950:
		case 205521164:
		case 205521197:
			break;
		}
		return obj;
	}

	private object GetAssignmentData(Guid nodeId, int fieldId)
	{
		object result = null;
		IAssignment val = _engineData.Assignments[nodeId];
		if (val == null)
		{
			return null;
		}
		switch (fieldId)
		{
		case 255853214:
			result = (decimal)val.BudgetCost / 100m;
			break;
		case 255853213:
			result = val.BudgetWork;
			break;
		case 255852616:
			result = _hardToCalcFields.GetAssignmentStatus(nodeId, "ASSN_IS_CONFIRMED", initialResult: true);
			break;
		case 255852617:
			result = _hardToCalcFields.GetAssignmentStatus(nodeId, "ASSN_RESPONSE_PENDING", initialResult: false);
			break;
		case 255852619:
			result = _hardToCalcFields.GetAssignmentStatus(nodeId, "ASSN_TEAM_STATUS_PENDING", initialResult: false);
			break;
		case 255852618:
			result = _hardToCalcFields.GetAssignmentStatus(nodeId, "ASSN_UPDATE_NEEDED", initialResult: false);
			break;
		}
		return result;
	}

	private static StringBuilder ConvertFieldsToString(ArrayList fields)
	{
		StringBuilder stringBuilder = new StringBuilder(fields.Count * 20);
		for (int i = 0; i < fields.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(fields[i].ToString());
		}
		return stringBuilder;
	}

	private void LoadDataActual(ArrayList[] propertyIds, ArrayList[] fieldNames, ArrayList[] fieldBaseNames)
	{
		StringBuilder[] array = new StringBuilder[EntityCount];
		StringBuilder[] array2 = new StringBuilder[EntityCount];
		StringBuilder[] array3 = new StringBuilder[EntityCount];
		foreach (EntityType value in Enum.GetValues(typeof(EntityType)))
		{
			array[(int)value] = ConvertFieldsToString(propertyIds[(int)value]);
			array2[(int)value] = ConvertFieldsToString(fieldNames[(int)value]);
			array3[(int)value] = ConvertFieldsToString(fieldBaseNames[(int)value]);
		}
		ProjectDal.ProjectFilter projectFilter = new ProjectDal.ProjectFilter(_projectUid, _context.Dal);
		projectFilter.SelectColumns(EntityCollection.Entities.ProjectEntity, array2[0].ToString());
		projectFilter.SelectColumns(EntityCollection.Entities.TaskEntity, array2[1].ToString(), baseline: false);
		projectFilter.SelectColumns(EntityCollection.Entities.ResourceEntity, array2[2].ToString(), baseline: false);
		projectFilter.SelectColumns(EntityCollection.Entities.AssignmentEntity, array2[3].ToString());
		ProjectDal.ReadFormulaData(_context.Dal, projectFilter, _dataFields);
		_context.Error.SendTraceTag(8450501u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Reading Property Ids:{0} for Entity Project for Project:{1}", array[0].ToString(), _projectUid);
		_context.Error.SendTraceTag(8450502u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Reading Property Ids:{0} for Entity Task for Project:{1}", array[1].ToString(), _projectUid);
		_context.Error.SendTraceTag(8450503u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Reading Property Ids:{0} for Entity Resource for Project:{1}", array[2].ToString(), _projectUid);
		_context.Error.SendTraceTag(17077137u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Reading Property Ids:{0} for Entity Assignment for Project:{1}", array[3].ToString(), _projectUid);
		_dataCustomField = _context.Dal.Working.Project.ReadCustomFields(_projectUid, array[0].ToString(), array[1].ToString(), array[2].ToString());
		BuildDictionaryFromDataSet(ref _dataCustomFieldsDictionary, _dataCustomField);
		BuildLookupTableDictionaries();
		InitGuidEntityMapping(_dataFields, ref _guidEntityMapping);
		InitGuidPropertyMapping(_dataCustomField, ref _guidPropertyMapping);
		_hardToCalcFields.HandleSortedFields();
		_hardToCalcFields.InitAssignmentStatusMapping(_dataFields.Tables["Assignment"]);
		_hardToCalcFields.InitTaskResourceMapping(_dataFields.Tables["Assignment"], _dataFields.Tables["Resource"]);
		_hardToCalcFields.LoadInitCalendarMapping(_context, _projectUid);
		_hardToCalcFields.InitTaskLinkMapping(_context);
		LoadTaskBaselineValues(fieldBaseNames[1]);
		LoadResourceBaselineValues(fieldBaseNames[2]);
	}

	private void BuildLookupTableDictionaries()
	{
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = _context.Dal.LookupTable.ReadLookupTables();
		Dictionary<Guid, LookupTableMultiLangDataSet.LookupTablesRow> dictionary = new Dictionary<Guid, LookupTableMultiLangDataSet.LookupTablesRow>(lookupTableMultiLangDataSet.LookupTables.Rows.Count);
		foreach (LookupTableMultiLangDataSet.LookupTablesRow lookupTable in lookupTableMultiLangDataSet.LookupTables)
		{
			dictionary.Add(lookupTable.LT_UID, lookupTable);
		}
		_lookupTableValues = new Dictionary<Guid, Tuple<decimal, object>>();
		foreach (LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValue in lookupTableMultiLangDataSet.LookupTableValues)
		{
			if (dictionary.ContainsKey(lookupTableValue.LT_UID) && lookupTableValue.LCID == dictionary[lookupTableValue.LT_UID].LT_PRIMARY_LCID)
			{
				object obj = null;
				decimal lT_VALUE_SORT_INDEX = lookupTableValue.LT_VALUE_SORT_INDEX;
				if (!lookupTableValue.IsLT_VALUE_DATENull())
				{
					obj = lookupTableValue.LT_VALUE_DATE;
				}
				else if (!lookupTableValue.IsLT_VALUE_DURNull())
				{
					obj = lookupTableValue.LT_VALUE_DUR;
				}
				else if (!lookupTableValue.IsLT_VALUE_NUMNull())
				{
					obj = lookupTableValue.LT_VALUE_NUM;
				}
				else if (!lookupTableValue.IsLT_VALUE_TEXTNull())
				{
					obj = (lookupTableValue.IsLT_VALUE_FULLNull() ? lookupTableValue.LT_VALUE_TEXT : lookupTableValue.LT_VALUE_FULL);
				}
				if (obj != null)
				{
					_lookupTableValues[lookupTableValue.LT_STRUCT_UID] = new Tuple<decimal, object>(lT_VALUE_SORT_INDEX, obj);
				}
			}
		}
	}

	private void LoadTaskBaselineValues(ArrayList baselineNames)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
		foreach (object baselineName in baselineNames)
		{
			string text = baselineName.ToString();
			dictionary2[text.Remove(text.LastIndexOf('_'))] = true;
			dictionary[GetBaselineIndexFromSqlName(text)] = true;
		}
		int count = dictionary.Count;
		int num = 0;
		int[] array = new int[count];
		foreach (KeyValuePair<int, bool> item in dictionary)
		{
			array[num++] = item.Key;
		}
		DataTable dataTable = _context.Dal.Working.Project.ReadTaskBaselineValues(_projectUid, array);
		_taskBaselineValues = new Dictionary<Guid, Dictionary<int, DataRow>>();
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			Guid key = (Guid)dataTable.Rows[i]["TASK_UID"];
			int key2 = (short)dataTable.Rows[i]["TB_BASE_NUM"];
			if (!_taskBaselineValues.ContainsKey(key))
			{
				_taskBaselineValues.Add(key, new Dictionary<int, DataRow>());
			}
			_taskBaselineValues[key].Add(key2, dataTable.Rows[i]);
		}
	}

	private void LoadResourceBaselineValues(ArrayList baselineNames)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
		foreach (object baselineName in baselineNames)
		{
			string text = baselineName.ToString();
			dictionary2[text.Remove(text.LastIndexOf('_'))] = true;
			dictionary[GetBaselineIndexFromSqlName(text)] = true;
		}
		int count = dictionary.Count;
		int num = 0;
		int[] array = new int[count];
		foreach (KeyValuePair<int, bool> item in dictionary)
		{
			array[num++] = item.Key;
		}
		DataTable dataTable = _context.Dal.Working.Project.ReadResourceBaselineValues(_projectUid, array);
		_resourceBaselineValues = new Dictionary<Guid, Dictionary<int, DataRow>>();
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			Guid key = (Guid)dataTable.Rows[i]["RES_UID"];
			int key2 = (short)dataTable.Rows[i]["RB_BASE_NUM"];
			if (!_resourceBaselineValues.ContainsKey(key))
			{
				_resourceBaselineValues.Add(key, new Dictionary<int, DataRow>());
			}
			_resourceBaselineValues[key].Add(key2, dataTable.Rows[i]);
		}
	}

	private static void GetLoadFieldName(ArrayList fieldNames, string fieldName)
	{
		if (!fieldNames.Contains(fieldName))
		{
			fieldNames.Add(fieldName);
		}
	}

	public void LoadData(FormulaEvaluator evaluator)
	{
		ArrayList[] array = new ArrayList[EntityCount];
		ArrayList[] array2 = new ArrayList[EntityCount];
		ArrayList[] array3 = new ArrayList[EntityCount];
		foreach (EntityType value in Enum.GetValues(typeof(EntityType)))
		{
			array[(int)value] = new ArrayList();
			array2[(int)value] = new ArrayList();
			array3[(int)value] = new ArrayList();
		}
		foreach (EntityType value2 in Enum.GetValues(typeof(EntityType)))
		{
			int[] fieldNamesInFormulas = evaluator.GetFieldNamesInFormulas((int)value2);
			switch (value2)
			{
			case EntityType.Project:
				GetProjectLoadData(fieldNamesInFormulas, array, array2, array3);
				break;
			case EntityType.Task:
				GetTaskLoadData(fieldNamesInFormulas, array, array2, array3);
				break;
			case EntityType.Resource:
				GetResourceLoadData(fieldNamesInFormulas, array, array2, array3);
				break;
			case EntityType.Assignment:
				GetAssignmentLoadData(fieldNamesInFormulas, array, array2, array3);
				break;
			}
		}
		LoadDataActual(array, array2, array3);
	}

	private void GetProjectLoadData(int[] fieldId, ArrayList[] propertyIdList, ArrayList[] fieldNameList, ArrayList[] fieldBaseNameList)
	{
		ArrayList arrayList = propertyIdList[0];
		ArrayList arrayList2 = fieldNameList[0];
		for (int i = 0; i < fieldId.Length; i++)
		{
			switch (fieldId[i])
			{
			case 37748742:
				arrayList2.Add("PROJ_CREATION_DATE");
				continue;
			case 37748769:
				arrayList2.Add("PROJ_OPT_DEF_FINISH_TIME");
				continue;
			case 37748764:
				arrayList2.Add("PROJ_OPT_DEF_START_TIME");
				continue;
			case 37748743:
				arrayList2.Add("MOD_DATE");
				continue;
			case 37748765:
				arrayList2.Add("PROJ_OPT_MINUTES_PER_DAY");
				continue;
			case 37748766:
				arrayList2.Add("PROJ_OPT_MINUTES_PER_WEEK");
				continue;
			case 37748833:
				arrayList2.Add("PROJ_NAME");
				continue;
			case 37748748:
				arrayList2.Add("PROJ_PROP_AUTHOR");
				continue;
			case 37748750:
				_hardToCalcFields.ProjectCalendars = true;
				arrayList2.Add("CAL_UID");
				continue;
			case 37748745:
				arrayList2.Add("PROJ_PROP_SUBJECT");
				continue;
			case 37748744:
				arrayList2.Add("PROJ_PROP_TITLE");
				continue;
			}
			if ((fieldId[i] & 0xFFF00000u) == 188743680 && !P11FieldInfo.IsP11ProjectEnterpriseCustomField(fieldId[i]))
			{
				GetTaskLoadData(new int[1] { fieldId[i] }, propertyIdList, fieldNameList, fieldBaseNameList);
			}
			else
			{
				arrayList.Add(fieldId[i]);
			}
		}
	}

	private void GetTaskLoadData(int[] fieldId, ArrayList[] propertyIdList, ArrayList[] fieldNameList, ArrayList[] fieldBaseNameList)
	{
		ArrayList arrayList = propertyIdList[1];
		ArrayList arrayList2 = fieldNameList[1];
		ArrayList arrayList3 = fieldBaseNameList[1];
		ArrayList arrayList4 = new ArrayList();
		for (int i = 0; i < fieldId.Length; i++)
		{
			switch (fieldId[i])
			{
			case 188743790:
			case 188743791:
			case 188743930:
			case 188743931:
				GetAssignmentLoadData(fieldId[i], propertyIdList, fieldNameList, fieldBaseNameList);
				continue;
			case 188744082:
				_hardToCalcFields.TaskCalendars = true;
				arrayList2.Add("TASK_CAL_UID");
				continue;
			case 188743703:
				_hardToCalcFields.TaskIds = true;
				continue;
			case 188743782:
				_hardToCalcFields.OutlineNumbers = true;
				continue;
			case 188743727:
			case 188743728:
				_hardToCalcFields.PredSuccStrings = true;
				continue;
			case 188743764:
				fieldNameList[0].Add("PROJ_NAME");
				continue;
			case 188743729:
			case 188743730:
			case 188743793:
			case 188744029:
				GetResourceLoadData(fieldId[i], propertyIdList, fieldNameList, fieldBaseNameList);
				continue;
			case 188743706:
				continue;
			}
			if (_intrinsicFieldIdToName.TryGetValue(fieldId[i], out var value))
			{
				arrayList2.AddRange(value);
				continue;
			}
			IWinProjProjectData winProjProjectData = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(new System.Version(14, 0));
			string baselinePropertySqlName = winProjProjectData.GetBaselinePropertySqlName(_context.Dal, fieldId[i]);
			if (string.IsNullOrEmpty(baselinePropertySqlName))
			{
				arrayList.Add(fieldId[i]);
				if ((fieldId[i] & 0xFFF00000u) != 188743680)
				{
					arrayList4.Add(fieldId[i]);
				}
			}
			else
			{
				arrayList3.Add(baselinePropertySqlName);
			}
		}
		if (arrayList4.Count > 0)
		{
			GetProjectLoadData((int[])arrayList4.ToArray(typeof(int)), propertyIdList, fieldNameList, fieldBaseNameList);
		}
	}

	private void GetResourceLoadData(int[] fieldId, ArrayList[] propertyIdList, ArrayList[] fieldNameList, ArrayList[] fieldBaseNameList)
	{
		ArrayList arrayList = propertyIdList[2];
		ArrayList arrayList2 = fieldNameList[2];
		ArrayList arrayList3 = fieldBaseNameList[2];
		for (int i = 0; i < fieldId.Length; i++)
		{
			switch (fieldId[i])
			{
			case 205520953:
				arrayList2.Add("RES_AVAIL_FROM");
				continue;
			case 205520954:
				arrayList2.Add("RES_AVAIL_TO");
				continue;
			case 205521158:
				arrayList2.Add("RES_ASSN_FINISH");
				continue;
			case 205521161:
				arrayList2.Add("RES_ASSN_START");
				continue;
			case 205521157:
			case 205521160:
			case 205521162:
			case 205521163:
				GetAssignmentLoadData(fieldId[i], propertyIdList, fieldNameList, fieldBaseNameList);
				continue;
			case 205520930:
				arrayList2.Add("RES_HAS_LINKED_FIELDS");
				continue;
			case 205520896:
				_hardToCalcFields.ResourceIds = true;
				continue;
			case 205521194:
				arrayList2.Add("RES_TYPE");
				continue;
			case 205521168:
				arrayList2.Add("RES_WORKGROUP_MESSAGING");
				continue;
			case 205520925:
				arrayList2.Add("RES_PCT_WORK_COMPLETE");
				continue;
			case 205521617:
				arrayList2.Add("RES_ACT_OVT_WORK_PROT");
				continue;
			case 205521616:
				arrayList2.Add("RES_ACT_WORK_PROT");
				continue;
			case 205520901:
				_hardToCalcFields.ResourceCalendars = true;
				continue;
			case 205520906:
				arrayList2.Add("RES_CODE");
				continue;
			case 205520931:
				arrayList2.Add("WRES_EMAIL");
				continue;
			case 205520899:
				arrayList2.Add("RES_GROUP");
				continue;
			case 205521034:
				arrayList2.Add("RES_HYPERLINK_FRIENDLY_NAME");
				continue;
			case 205521035:
				arrayList2.Add("RES_HYPERLINK_ADDRESS");
				continue;
			case 205521036:
				arrayList2.Add("RES_HYPERLINK_SUB_ADDRESS");
				continue;
			case 205520898:
				arrayList2.Add("RES_INITIALS");
				continue;
			case 205521195:
				arrayList2.Add("RES_MATERIAL_LABEL");
				continue;
			case 205520897:
				arrayList2.Add("RES_NAME");
				continue;
			case 205521148:
				arrayList2.Add("RES_PHONETICS");
				continue;
			case 205521207:
				arrayList2.Add("WRES_ACCOUNT");
				continue;
			}
			IWinProjProjectData winProjProjectData = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetWinProjProjectData(new System.Version(14, 0));
			string baselinePropertySqlName = winProjProjectData.GetBaselinePropertySqlName(_context.Dal, fieldId[i]);
			if (string.IsNullOrEmpty(baselinePropertySqlName))
			{
				arrayList.Add(fieldId[i]);
			}
			else
			{
				arrayList3.Add(baselinePropertySqlName);
			}
		}
	}

	private void GetResourceLoadData(int fieldId, ArrayList[] propertyIdList, ArrayList[] fieldNameList, ArrayList[] fieldBaseNameList)
	{
		ArrayList fieldNames = fieldNameList[2];
		ArrayList fieldNames2 = fieldNameList[3];
		switch (fieldId)
		{
		case 188743793:
			_hardToCalcFields.TaskResources = true;
			GetLoadFieldName(fieldNames, "RES_GROUP");
			GetLoadFieldName(fieldNames2, "TASK_UID");
			GetLoadFieldName(fieldNames2, "RES_UID");
			break;
		case 188743730:
			_hardToCalcFields.TaskResources = true;
			GetLoadFieldName(fieldNames, "RES_INITIALS");
			GetLoadFieldName(fieldNames2, "TASK_UID");
			GetLoadFieldName(fieldNames2, "RES_UID");
			break;
		case 188743729:
			_hardToCalcFields.TaskResources = true;
			GetLoadFieldName(fieldNames, "RES_NAME");
			GetLoadFieldName(fieldNames2, "TASK_UID");
			GetLoadFieldName(fieldNames2, "RES_UID");
			break;
		case 188744029:
			_hardToCalcFields.TaskResources = true;
			GetLoadFieldName(fieldNames, "RES_PHONETICS");
			GetLoadFieldName(fieldNames2, "TASK_UID");
			GetLoadFieldName(fieldNames2, "RES_UID");
			break;
		}
	}

	private static void GetAssignmentLoadData(int[] fieldId, ArrayList[] propertyIdList, ArrayList[] fieldNameList, ArrayList[] fieldBaseNameList)
	{
	}

	private void GetAssignmentLoadData(int fieldId, ArrayList[] propertyIdList, ArrayList[] fieldNameList, ArrayList[] fieldBaseNameList)
	{
		ArrayList fieldNames = fieldNameList[3];
		switch (fieldId)
		{
		case 188743790:
		case 205521157:
		case 255852616:
			_hardToCalcFields.Status = true;
			GetLoadFieldName(fieldNames, "ASSN_IS_CONFIRMED");
			GetLoadFieldName(fieldNames, "TASK_UID");
			GetLoadFieldName(fieldNames, "RES_UID");
			break;
		case 188743930:
		case 205521160:
		case 255852617:
			_hardToCalcFields.Status = true;
			GetLoadFieldName(fieldNames, "ASSN_IS_CONFIRMED");
			GetLoadFieldName(fieldNames, "TASK_UID");
			GetLoadFieldName(fieldNames, "RES_UID");
			break;
		case 188743791:
		case 205521163:
		case 255852618:
			_hardToCalcFields.Status = true;
			GetLoadFieldName(fieldNames, "ASSN_IS_CONFIRMED");
			GetLoadFieldName(fieldNames, "TASK_UID");
			GetLoadFieldName(fieldNames, "RES_UID");
			break;
		case 188743931:
		case 205521162:
		case 255852619:
			_hardToCalcFields.Status = true;
			GetLoadFieldName(fieldNames, "ASSN_TEAM_STATUS_PENDING");
			GetLoadFieldName(fieldNames, "TASK_UID");
			GetLoadFieldName(fieldNames, "RES_UID");
			break;
		}
	}

	private void ValidateResultsDataset()
	{
		for (int num = _resultsCustomFieldsDataSet.ProjectCustomFields.Count - 1; num >= 0; num--)
		{
			if (IsCustomFieldValueRowInvalid(_resultsCustomFieldsDataSet.ProjectCustomFields[num]))
			{
				if (_nonSchedulingChange)
				{
					_resultsCustomFieldsDataSet.ProjectCustomFields.RemoveProjectCustomFieldsRow(_resultsCustomFieldsDataSet.ProjectCustomFields[num]);
				}
				else
				{
					_resultsCustomFieldsDataSet.ProjectCustomFields[num].Delete();
				}
			}
		}
		for (int num2 = _resultsCustomFieldsDataSet.TaskCustomFields.Count - 1; num2 >= 0; num2--)
		{
			if (IsCustomFieldValueRowInvalid(_resultsCustomFieldsDataSet.TaskCustomFields[num2]))
			{
				if (_nonSchedulingChange)
				{
					_resultsCustomFieldsDataSet.TaskCustomFields.RemoveTaskCustomFieldsRow(_resultsCustomFieldsDataSet.TaskCustomFields[num2]);
				}
				else
				{
					_resultsCustomFieldsDataSet.TaskCustomFields[num2].Delete();
				}
			}
		}
		for (int num3 = _resultsCustomFieldsDataSet.AssignmentCustomFields.Count - 1; num3 >= 0; num3--)
		{
			if (IsCustomFieldValueRowInvalid(_resultsCustomFieldsDataSet.AssignmentCustomFields[num3]))
			{
				if (_nonSchedulingChange)
				{
					_resultsCustomFieldsDataSet.AssignmentCustomFields.RemoveAssignmentCustomFieldsRow(_resultsCustomFieldsDataSet.AssignmentCustomFields[num3]);
				}
				else
				{
					_resultsCustomFieldsDataSet.AssignmentCustomFields[num3].Delete();
				}
			}
		}
		for (int num4 = _resultsCustomFieldsDataSet.ProjectResourceCustomFields.Count - 1; num4 >= 0; num4--)
		{
			if (IsCustomFieldValueRowInvalid(_resultsCustomFieldsDataSet.ProjectResourceCustomFields[num4]))
			{
				if (_nonSchedulingChange)
				{
					_resultsCustomFieldsDataSet.ProjectResourceCustomFields.RemoveProjectResourceCustomFieldsRow(_resultsCustomFieldsDataSet.ProjectResourceCustomFields[num4]);
				}
				else
				{
					_resultsCustomFieldsDataSet.ProjectResourceCustomFields[num4].Delete();
				}
			}
		}
	}

	private bool IsCustomFieldValueRowInvalid(ProjectDataSet.ProjectCustomFieldsRow row)
	{
		if (row.IsCODE_VALUENull() && row.IsDATE_VALUENull() && row.IsDUR_VALUENull() && row.IsFLAG_VALUENull() && row.IsNUM_VALUENull() && row.IsTEXT_VALUENull())
		{
			if (!row.IsINDICATOR_VALUENull())
			{
				return row.INDICATOR_VALUE == 0;
			}
			return true;
		}
		return false;
	}

	private bool IsCustomFieldValueRowInvalid(ProjectDataSet.TaskCustomFieldsRow row)
	{
		if (row.IsCODE_VALUENull() && row.IsDATE_VALUENull() && row.IsDUR_VALUENull() && row.IsFLAG_VALUENull() && row.IsNUM_VALUENull() && row.IsTEXT_VALUENull())
		{
			if (!row.IsINDICATOR_VALUENull())
			{
				return row.INDICATOR_VALUE == 0;
			}
			return true;
		}
		return false;
	}

	private bool IsCustomFieldValueRowInvalid(ProjectDataSet.AssignmentCustomFieldsRow row)
	{
		if (row.IsCODE_VALUENull() && row.IsDATE_VALUENull() && row.IsDUR_VALUENull() && row.IsFLAG_VALUENull() && row.IsNUM_VALUENull() && row.IsTEXT_VALUENull())
		{
			if (!row.IsINDICATOR_VALUENull())
			{
				return row.INDICATOR_VALUE == 0;
			}
			return true;
		}
		return false;
	}

	private bool IsCustomFieldValueRowInvalid(ProjectDataSet.ProjectResourceCustomFieldsRow row)
	{
		if (row.IsCODE_VALUENull() && row.IsDATE_VALUENull() && row.IsDUR_VALUENull() && row.IsFLAG_VALUENull() && row.IsNUM_VALUENull() && row.IsTEXT_VALUENull())
		{
			if (!row.IsINDICATOR_VALUENull())
			{
				return row.INDICATOR_VALUE == 0;
			}
			return true;
		}
		return false;
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed && disposing)
		{
			if (_dataFields != null)
			{
				_dataFields.Dispose();
				_dataFields = null;
			}
			if (_resultsCustomFieldsDataSet != null)
			{
				_resultsCustomFieldsDataSet.Dispose();
				_resultsCustomFieldsDataSet = null;
			}
			if (_dataCustomField != null)
			{
				_dataCustomField.Dispose();
				_dataCustomField = null;
			}
			if (_deletedCustomField != null)
			{
				_deletedCustomField.Dispose();
				_deletedCustomField = null;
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
