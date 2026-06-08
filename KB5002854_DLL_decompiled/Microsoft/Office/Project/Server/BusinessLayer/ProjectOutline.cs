using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectOutline
{
	private class NextTaskInfo
	{
		public Guid guid;

		public int outlineLevel;

		public double optIndex;

		public NextTaskInfo(Guid guid, double optIndex, int outlineLevel)
		{
			this.guid = guid;
			this.optIndex = optIndex;
			this.outlineLevel = outlineLevel;
		}
	}

	private ProjectMain _project;

	private Guid _projectSummaryTask;

	private ProjectDataSet _dataset;

	private DataTable _tasks;

	private Hashtable _taskRowByGuid;

	private Hashtable _tasksToInsert;

	private Hashtable _nextTask;

	private Hashtable _insertedAfterTask;

	private Hashtable _precisionFailureTask;

	private static readonly double BadOptIndex = -1.0;

	private static readonly double OptIndexIncrement = 1.0;

	private static readonly double FirstOptIndex = 1.0;

	private static readonly double MinimalOptIndex = 1E-10;

	private static readonly string numFieldName = "N";

	public ProjectOutline(ProjectMain project)
	{
		_project = project;
		_projectSummaryTask = Guid.Empty;
	}

	public Guid GetProjectSummaryTask(Guid projectUid)
	{
		ProjectDataSet.TaskDataTable task = _dataset.Task;
		if (_projectSummaryTask != Guid.Empty)
		{
			return _projectSummaryTask;
		}
		for (int i = 0; i < task.Rows.Count; i++)
		{
			ProjectDataSet.TaskRow taskRow = task[i];
			if (!taskRow.IsAddPositionNull() && taskRow.AddPosition == 4)
			{
				_projectSummaryTask = taskRow.TASK_UID;
				return _projectSummaryTask;
			}
		}
		DAL dal = _project.Context.Dal;
		dal.Working.Project.GetProjectSummaryTask(projectUid, ref _projectSummaryTask);
		return _projectSummaryTask;
	}

	private void InsertColumns()
	{
		ProjectDataSet.TaskDataTable task = _dataset.Task;
		task.Columns["TASK_PARENT_UID"].ReadOnly = false;
		task.Columns["TASK_IS_SUMMARY"].ReadOnly = false;
	}

	private void CheckIfSummaryHasAssignment(Guid projectUid, Guid parentUid)
	{
		if (_project.Context.Dal.Working.Project.DoesTaskHaveAssignment(projectUid, parentUid))
		{
			_project.Context.Error.AddGeneralErrorTag(913060964u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskCannotCreateSubTasksUnderTasksWithAssignments);
		}
	}

	private Guid DetermineParentOfTask(Guid taskPrevUid, int outlineLevel)
	{
		Guid guid = taskPrevUid;
		Guid guid2 = Guid.Empty;
		int num = 0;
		if (outlineLevel <= 1)
		{
			if (_tasks.Rows.Count <= 0)
			{
				return Guid.Empty;
			}
			return (Guid)_tasks.Rows[0]["TASK_UID"];
		}
		while (true)
		{
			ProjectDataSet.TaskRow taskRow = null;
			if (_tasksToInsert.Contains(guid))
			{
				taskRow = (ProjectDataSet.TaskRow)_tasksToInsert[guid];
				if (taskRow.IsTASK_OUTLINE_LEVELNull() || taskRow.IsTASK_PARENT_UIDNull())
				{
					taskRow = null;
				}
				else
				{
					num = taskRow.TASK_OUTLINE_LEVEL;
					guid2 = taskRow.TASK_PARENT_UID;
				}
			}
			if (taskRow == null)
			{
				if (!_taskRowByGuid.Contains(guid))
				{
					break;
				}
				DataRow dataRow = (DataRow)_taskRowByGuid[guid];
				num = (short)dataRow["TASK_OUTLINE_LEVEL"];
				guid2 = (Guid)dataRow["TASK_PARENT_UID"];
			}
			if (num > outlineLevel)
			{
				guid = guid2;
				continue;
			}
			if (num < outlineLevel)
			{
				if (num != outlineLevel - 1)
				{
					break;
				}
				return guid;
			}
			return guid2;
		}
		_project.Context.Error.AddGeneralErrorTag(930112357u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskUnableToInsert);
		return Guid.Empty;
	}

	private bool IsSummary(Guid task)
	{
		if (_tasksToInsert.Contains(task))
		{
			ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)_tasksToInsert[task];
			if (!taskRow.IsTASK_IS_SUMMARYNull())
			{
				return taskRow.TASK_IS_SUMMARY;
			}
		}
		if (_taskRowByGuid.ContainsKey(task))
		{
			int index = (int)((DataRow)_taskRowByGuid[task])[numFieldName];
			return (bool)_tasks.Rows[index]["TASK_IS_SUMMARY"];
		}
		return false;
	}

	private int OutlineLevelOfTask(Guid task)
	{
		if (_tasksToInsert.Contains(task))
		{
			return ((ProjectDataSet.TaskRow)_tasksToInsert[task]).TASK_OUTLINE_LEVEL;
		}
		int index = (int)((DataRow)_taskRowByGuid[task])[numFieldName];
		return (short)_tasks.Rows[index]["TASK_OUTLINE_LEVEL"];
	}

	private Dictionary<Guid, DataRow> FixEmptyTaskRowsOutline(DataTable tasks)
	{
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>(_tasks.Rows.Count / 2);
		Guid key;
		foreach (DataRow row in tasks.Rows)
		{
			if (!row.IsNull("TASK_PARENT_UID") && !row.IsNull("TASK_OUTLINE_LEVEL") && (short)row["TASK_OUTLINE_LEVEL"] > 0)
			{
				key = (Guid)row["TASK_PARENT_UID"];
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, null);
				}
			}
		}
		key = _projectSummaryTask;
		short num = 1;
		Dictionary<Guid, DataRow> dictionary2 = new Dictionary<Guid, DataRow>();
		foreach (DataRow row2 in tasks.Rows)
		{
			Guid guid = (Guid)row2["TASK_UID"];
			if (guid == _projectSummaryTask)
			{
				continue;
			}
			if (row2.IsNull("TASK_PARENT_UID") && (row2.IsNull("TASK_OUTLINE_LEVEL") || (short)row2["TASK_OUTLINE_LEVEL"] == 0))
			{
				row2["TASK_PARENT_UID"] = key;
				row2["TASK_OUTLINE_LEVEL"] = num;
				dictionary2.Add(guid, row2);
				continue;
			}
			short num2 = (short)row2["TASK_OUTLINE_LEVEL"];
			if (dictionary.ContainsKey(guid))
			{
				key = guid;
				num = (short)(1 + num2);
			}
			else if (num2 < num)
			{
				key = (Guid)row2["TASK_PARENT_UID"];
				num = num2;
			}
		}
		return dictionary2;
	}

	public bool HandleTaskInserts(ProjectDataSet dataset, Guid projectUid, Hashtable tasksToInsert, bool isUpdate)
	{
		double num = BadOptIndex;
		int num2 = 1;
		int num3 = 1;
		Guid guid = Guid.Empty;
		bool flag = false;
		_nextTask = new Hashtable();
		_insertedAfterTask = new Hashtable();
		bool flag2 = false;
		_dataset = dataset;
		_tasksToInsert = tasksToInsert;
		try
		{
			InsertColumns();
			_taskRowByGuid = new Hashtable();
			_tasks = _project.Context.Dal.Working.Project.GetAllOutlineInfo(projectUid).Tables[0];
			int num4 = _tasks.Rows.Count;
			_tasks.Columns.Add(numFieldName, typeof(int));
			int i;
			if (num4 > 0)
			{
				for (i = 0; i < num4; i++)
				{
					DataRow dataRow = _tasks.Rows[i];
					dataRow[numFieldName] = i;
					_taskRowByGuid[(Guid)dataRow["TASK_UID"]] = dataRow;
				}
				_projectSummaryTask = (Guid)_tasks.Rows[0]["TASK_UID"];
			}
			else
			{
				for (i = 0; i < dataset.Task.Rows.Count; i++)
				{
					ProjectDataSet.TaskRow taskRow = dataset.Task[i];
					if (!taskRow.IsAddPositionNull() && taskRow.AddPosition == 4)
					{
						taskRow["TASK_OPTINDX"] = FirstOptIndex;
						taskRow["TASK_WINPROJ_UNIQUE_ID"] = 0;
						taskRow.TASK_PARENT_UID = taskRow.TASK_UID;
						_tasks.Rows.Add(FirstOptIndex, taskRow.TASK_UID, taskRow.TASK_UID, 0, 1, 0);
						num4 = 1;
						_projectSummaryTask = taskRow.TASK_UID;
						_taskRowByGuid[taskRow.TASK_UID] = _tasks.Rows[0];
						break;
					}
				}
				if (num4 == 0 || _projectSummaryTask == Guid.Empty)
				{
					_project.Context.Error.AddGeneralErrorTag(930112358u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskNotFound);
					return true;
				}
			}
			Dictionary<Guid, DataRow> dictionary = FixEmptyTaskRowsOutline(_tasks);
			i = 0;
			while (true)
			{
				int num7;
				Guid guid2;
				if (i < dataset.Task.Rows.Count)
				{
					ProjectDataSet.TaskRow taskRow = dataset.Task[i];
					Microsoft.Office.Project.Server.Library.Task.AddPositionType addPositionType = ((!taskRow.IsAddPositionNull()) ? ((Microsoft.Office.Project.Server.Library.Task.AddPositionType)taskRow.AddPosition) : (isUpdate ? Microsoft.Office.Project.Server.Library.Task.AddPositionType.Middle : Microsoft.Office.Project.Server.Library.Task.AddPositionType.Last));
					if (taskRow.TASK_UID == _projectSummaryTask)
					{
						addPositionType = Microsoft.Office.Project.Server.Library.Task.AddPositionType.Summary;
					}
					else if (ProjectMain.IsDummyGuid(taskRow.TASK_UID))
					{
						addPositionType = Microsoft.Office.Project.Server.Library.Task.AddPositionType.Dummy;
					}
					if (isUpdate && addPositionType != Microsoft.Office.Project.Server.Library.Task.AddPositionType.Middle && addPositionType != Microsoft.Office.Project.Server.Library.Task.AddPositionType.Summary && addPositionType != Microsoft.Office.Project.Server.Library.Task.AddPositionType.Dummy)
					{
						_project.Context.Error.AddGeneralErrorTag(930112359u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskAddPositionInvalid);
						return true;
					}
					switch (addPositionType)
					{
					case Microsoft.Office.Project.Server.Library.Task.AddPositionType.First:
					{
						double num5;
						int outlineLevel;
						bool flag3;
						if (_nextTask.ContainsKey(_projectSummaryTask))
						{
							NextTaskInfo nextTaskInfo2 = (NextTaskInfo)_nextTask[_projectSummaryTask];
							guid2 = nextTaskInfo2.guid;
							num5 = nextTaskInfo2.optIndex;
							outlineLevel = nextTaskInfo2.outlineLevel;
							flag3 = false;
						}
						else if (num4 > 1)
						{
							DataRow dataRow = _tasks.Rows[1];
							guid2 = (Guid)dataRow["TASK_UID"];
							num5 = GetOptIndex(dataRow["TASK_OPTINDX"]);
							outlineLevel = (short)dataRow["TASK_OUTLINE_LEVEL"];
							flag3 = false;
						}
						else
						{
							guid2 = Guid.Empty;
							num5 = FirstOptIndex + OptIndexIncrement;
							outlineLevel = 1;
							flag3 = true;
						}
						double badOptIndex;
						if (flag3)
						{
							badOptIndex = num5;
						}
						else
						{
							if ((num5 - FirstOptIndex) / 2.0 < MinimalOptIndex)
							{
								flag2 = true;
							}
							badOptIndex = (num5 + FirstOptIndex) / 2.0;
						}
						taskRow["TASK_OPTINDX"] = badOptIndex;
						taskRow.TASK_OUTLINE_LEVEL = 1;
						taskRow.TASK_PARENT_UID = _projectSummaryTask;
						taskRow.AddAfterTaskUID = _projectSummaryTask;
						if (_nextTask.ContainsKey(_projectSummaryTask))
						{
							_nextTask.Remove(_projectSummaryTask);
						}
						_nextTask[_projectSummaryTask] = new NextTaskInfo(taskRow.TASK_UID, badOptIndex, 1);
						if (!flag3)
						{
							_nextTask[taskRow.TASK_UID] = new NextTaskInfo(guid2, num5, outlineLevel);
						}
						if (!_tasksToInsert.Contains(taskRow.TASK_UID))
						{
							_tasksToInsert[taskRow.TASK_UID] = taskRow;
						}
						if (flag3)
						{
							guid = taskRow.TASK_UID;
							num = badOptIndex;
							num2 = 1;
							flag = !taskRow.IsTASK_IS_SUMMARYNull() && taskRow.TASK_IS_SUMMARY;
						}
						else if (AddToInsertedAfterTask(taskRow.TASK_UID, _projectSummaryTask, _projectSummaryTask))
						{
							flag2 = true;
						}
						goto IL_0c19;
					}
					case Microsoft.Office.Project.Server.Library.Task.AddPositionType.Last:
					{
						if (num == BadOptIndex)
						{
							DataRow dataRow = _tasks.Rows[num4 - 1];
							guid = (Guid)dataRow["TASK_UID"];
							num = GetOptIndex(dataRow["TASK_OPTINDX"]);
							num2 = (short)dataRow["TASK_OUTLINE_LEVEL"];
							flag = (bool)(dataRow.IsNull("TASK_IS_SUMMARY") ? ((object)false) : dataRow["TASK_IS_SUMMARY"]);
						}
						num += OptIndexIncrement;
						taskRow["TASK_OPTINDX"] = num;
						num3 = (taskRow.IsTASK_OUTLINE_LEVELNull() ? 1 : ((taskRow.TASK_OUTLINE_LEVEL > num2) ? (num2 + 1) : taskRow.TASK_OUTLINE_LEVEL));
						if (!isUpdate && !taskRow.IsTASK_IS_NULLNull() && taskRow.TASK_IS_NULL)
						{
							num3 = ((!flag) ? num2 : (num2 + 1));
						}
						taskRow.TASK_OUTLINE_LEVEL = num3;
						Guid guid3 = DetermineParentOfTask(guid, num3);
						if (guid3 == Guid.Empty)
						{
							return true;
						}
						taskRow.TASK_PARENT_UID = guid3;
						taskRow.AddAfterTaskUID = guid;
						_nextTask[guid] = new NextTaskInfo(taskRow.TASK_UID, num, num3);
						guid = taskRow.TASK_UID;
						num2 = num3;
						flag = !taskRow.IsTASK_IS_SUMMARYNull() && taskRow.TASK_IS_SUMMARY;
						if (!_tasksToInsert.Contains(taskRow.TASK_UID))
						{
							_tasksToInsert[taskRow.TASK_UID] = taskRow;
						}
						AddToInsertedAfterTask(taskRow.TASK_UID, taskRow.AddAfterTaskUID, taskRow.AddAfterTaskUID);
						goto IL_0c19;
					}
					case Microsoft.Office.Project.Server.Library.Task.AddPositionType.Middle:
					{
						double badOptIndex = BadOptIndex;
						double num5 = BadOptIndex;
						int num6 = 1;
						int outlineLevel = 1;
						guid2 = Guid.Empty;
						ProjectDataSet.TaskRow taskRow2 = null;
						bool flag3 = false;
						if (taskRow.IsAddAfterTaskUIDNull())
						{
							if (!_taskRowByGuid.Contains(taskRow.TASK_UID))
							{
								break;
							}
							num7 = (int)((DataRow)_taskRowByGuid[taskRow.TASK_UID])[numFieldName];
							if (num7 == 0)
							{
								break;
							}
							taskRow.AddAfterTaskUID = (Guid)_tasks.Rows[--num7]["TASK_UID"];
						}
						if (_tasksToInsert.Contains(taskRow.AddAfterTaskUID))
						{
							taskRow2 = (ProjectDataSet.TaskRow)_tasksToInsert[taskRow.AddAfterTaskUID];
						}
						if (taskRow2 != null)
						{
							badOptIndex = GetOptIndex(taskRow2["TASK_OPTINDX"]);
							num6 = taskRow2.TASK_OUTLINE_LEVEL;
						}
						else
						{
							if (!_taskRowByGuid.Contains(taskRow.AddAfterTaskUID))
							{
								_project.Context.Error.AddGeneralErrorTag(930112360u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskNotFound);
								return true;
							}
							DataRow dataRow = (DataRow)_taskRowByGuid[taskRow.AddAfterTaskUID];
							badOptIndex = GetOptIndex(dataRow["TASK_OPTINDX"]);
							num6 = (short)dataRow["TASK_OUTLINE_LEVEL"];
						}
						Guid guid3 = (isUpdate ? taskRow.TASK_UID : taskRow.AddAfterTaskUID);
						if (_nextTask.ContainsKey(guid3))
						{
							NextTaskInfo nextTaskInfo = (NextTaskInfo)_nextTask[guid3];
							guid2 = nextTaskInfo.guid;
							num5 = nextTaskInfo.optIndex;
							outlineLevel = nextTaskInfo.outlineLevel;
						}
						else
						{
							if (_taskRowByGuid.Contains(guid3))
							{
								num7 = (int)((DataRow)_taskRowByGuid[guid3])[numFieldName];
								if (num7 == 0)
								{
									break;
								}
								if (++num7 < num4)
								{
									DataRow dataRow = _tasks.Rows[num7];
									guid2 = (Guid)dataRow["TASK_UID"];
									num5 = GetOptIndex(dataRow["TASK_OPTINDX"]);
									outlineLevel = (short)dataRow["TASK_OUTLINE_LEVEL"];
								}
							}
							if (num5 == BadOptIndex)
							{
								num5 = badOptIndex + OptIndexIncrement + OptIndexIncrement;
								outlineLevel = num6;
								flag3 = true;
							}
						}
						if (taskRow.IsTASK_OUTLINE_LEVELNull())
						{
							num3 = num6;
							if (num3 <= 0)
							{
								num3 = 1;
							}
							if (isUpdate)
							{
								if (!_taskRowByGuid.Contains(taskRow.TASK_UID))
								{
									break;
								}
								DataRow dataRow = (DataRow)_taskRowByGuid[taskRow.TASK_UID];
								num3 = (short)dataRow["TASK_OUTLINE_LEVEL"];
							}
						}
						else
						{
							num3 = taskRow.TASK_OUTLINE_LEVEL;
							if (num3 > num6)
							{
								num3 = num6 + 1;
							}
						}
						taskRow.TASK_OUTLINE_LEVEL = num3;
						if (!isUpdate)
						{
							if ((num5 - badOptIndex) / 2.0 < MinimalOptIndex)
							{
								flag2 = true;
							}
							badOptIndex = (badOptIndex + num5) / 2.0;
							taskRow["TASK_OPTINDX"] = badOptIndex;
						}
						guid3 = DetermineParentOfTask(taskRow.AddAfterTaskUID, num3);
						if (dictionary.ContainsKey(guid3))
						{
							break;
						}
						if (guid3 == Guid.Empty)
						{
							return true;
						}
						taskRow.TASK_PARENT_UID = guid3;
						if (_nextTask.ContainsKey(taskRow.AddAfterTaskUID))
						{
							_nextTask.Remove(taskRow.AddAfterTaskUID);
						}
						_nextTask[taskRow.AddAfterTaskUID] = new NextTaskInfo(taskRow.TASK_UID, badOptIndex, num3);
						if (!flag3)
						{
							_nextTask[taskRow.TASK_UID] = new NextTaskInfo(guid2, num5, outlineLevel);
						}
						if (!_tasksToInsert.Contains(taskRow.TASK_UID))
						{
							_tasksToInsert[taskRow.TASK_UID] = taskRow;
						}
						if (flag3)
						{
							guid = taskRow.TASK_UID;
							num = badOptIndex + OptIndexIncrement;
							num2 = taskRow.TASK_OUTLINE_LEVEL;
							flag = !taskRow.IsTASK_IS_SUMMARYNull() && taskRow.TASK_IS_SUMMARY;
						}
						if (!isUpdate && AddToInsertedAfterTask(taskRow.TASK_UID, taskRow.AddAfterTaskUID, taskRow.AddAfterTaskUID) && !flag3)
						{
							flag2 = true;
						}
						goto IL_0c19;
					}
					default:
						goto IL_0c19;
					}
					break;
				}
				num7 = num4 + ((!isUpdate) ? dataset.Task.Rows.Count : 0);
				Hashtable hashtable = new Hashtable();
				for (i = 0; i < num7; i++)
				{
					Guid guid3 = ((i < num4) ? ((Guid)_tasks.Rows[i]["TASK_UID"]) : dataset.Task[i - num4].TASK_UID);
					if (guid3 == _projectSummaryTask)
					{
						continue;
					}
					if (_nextTask.Contains(guid3))
					{
						NextTaskInfo nextTaskInfo3 = (NextTaskInfo)_nextTask[guid3];
						hashtable[nextTaskInfo3.guid] = guid3;
					}
					else if (_taskRowByGuid.Contains(guid3))
					{
						int num8 = (int)((DataRow)_taskRowByGuid[guid3])[numFieldName];
						if (++num8 < num4)
						{
							DataRow dataRow = _tasks.Rows[num8];
							hashtable[(Guid)dataRow["TASK_UID"]] = guid3;
						}
					}
				}
				guid2 = _projectSummaryTask;
				while (true)
				{
					if (guid2 != Guid.Empty)
					{
						Guid guid4 = guid2;
						if (guid4 != _projectSummaryTask)
						{
							ProjectDataSet.TaskRow taskRow2 = null;
							DataRow dataRow = null;
							Guid empty = Guid.Empty;
							Guid guid5 = Guid.Empty;
							int num6;
							if (_tasksToInsert.Contains(guid4))
							{
								taskRow2 = (ProjectDataSet.TaskRow)_tasksToInsert[guid4];
								num6 = taskRow2.TASK_OUTLINE_LEVEL;
								guid5 = taskRow2.TASK_PARENT_UID;
							}
							else
							{
								if (!_taskRowByGuid.Contains(guid4))
								{
									break;
								}
								dataRow = (DataRow)_taskRowByGuid[guid4];
								num6 = (short)dataRow["TASK_OUTLINE_LEVEL"];
								if (!dataRow.IsNull("TASK_PARENT_UID"))
								{
									guid5 = (Guid)dataRow["TASK_PARENT_UID"];
								}
							}
							if (!hashtable.Contains(guid4))
							{
								empty = _projectSummaryTask;
							}
							else
							{
								Guid guid3 = (Guid)hashtable[guid4];
								empty = DetermineParentOfTask(guid3, num6);
								if (empty == Guid.Empty)
								{
									break;
								}
							}
							if (!guid5.Equals(empty))
							{
								if (taskRow2 != null)
								{
									taskRow2.TASK_PARENT_UID = empty;
								}
								else
								{
									_project.Existence.newParentTaskUids[guid4] = empty;
								}
								if (dataRow != null)
								{
									dataRow["TASK_PARENT_UID"] = empty;
								}
							}
						}
						guid2 = Guid.Empty;
						if (_nextTask.ContainsKey(guid4))
						{
							NextTaskInfo nextTaskInfo4 = (NextTaskInfo)_nextTask[guid4];
							guid2 = nextTaskInfo4.guid;
						}
						else if (_taskRowByGuid.Contains(guid4))
						{
							int num9 = (int)((DataRow)_taskRowByGuid[guid4])[numFieldName];
							if (++num9 < num4)
							{
								DataRow dataRow = _tasks.Rows[num9];
								guid2 = (Guid)dataRow["TASK_UID"];
							}
						}
						continue;
					}
					for (i = 0; i < num7; i++)
					{
						Guid guid3 = ((i < num4) ? ((Guid)_tasks.Rows[i]["TASK_UID"]) : dataset.Task[i - num4].TASK_UID);
						if (guid3 == _projectSummaryTask || !hashtable.Contains(guid3))
						{
							continue;
						}
						Guid guid6 = (Guid)hashtable[guid3];
						if (guid6 == _projectSummaryTask)
						{
							continue;
						}
						bool flag4 = OutlineLevelOfTask(guid3) > OutlineLevelOfTask(guid6);
						if (flag4 == IsSummary(guid6))
						{
							continue;
						}
						ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)_tasksToInsert[guid6];
						if (flag4)
						{
							if (taskRow != null)
							{
								taskRow.TASK_IS_SUMMARY = true;
							}
							CheckIfSummaryHasAssignment(projectUid, guid6);
							_project.Existence.outlineSummaryTaskUids[guid6] = null;
						}
						else
						{
							if (taskRow != null)
							{
								taskRow.TASK_IS_SUMMARY = false;
							}
							_project.Existence.nonSummaryTaskUids[guid6] = null;
						}
					}
					if (flag2)
					{
						_precisionFailureTask = new Hashtable();
						foreach (Guid key in _insertedAfterTask.Keys)
						{
							if (!ReenumerateInsertedTasks(key))
							{
								goto end_IL_0c1f;
							}
						}
						if (_precisionFailureTask.Count > 0)
						{
							return false;
						}
					}
					return true;
				}
				break;
				IL_0c19:
				i++;
				continue;
				end_IL_0c1f:
				break;
			}
			_project.Context.Error.AddGeneralErrorTag(930112361u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskUnableToInsert);
		}
		catch (Exception ex)
		{
			_project.Context.Error.SendTraceTag(947091823u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: HandleTaskInserts exception {0}", ex);
			_project.Context.Error.AddGeneralErrorTag(930112363u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskUnableToInsert);
		}
		return true;
	}

	private bool AddToInsertedAfterTask(Guid task, Guid afterTask, Guid taskList)
	{
		bool flag = false;
		while (true)
		{
			if (_insertedAfterTask.Contains(taskList))
			{
				ArrayList arrayList = (ArrayList)_insertedAfterTask[taskList];
				_insertedAfterTask.Remove(afterTask);
				ArrayList arrayList2 = new ArrayList();
				bool flag2 = false;
				int count = arrayList.Count;
				for (int i = 0; i < count; i++)
				{
					Guid guid = (Guid)arrayList[i];
					if (!flag2 && guid == afterTask)
					{
						arrayList2.Add(task);
						flag2 = true;
					}
					arrayList2.Add(guid);
				}
				if (!flag2)
				{
					arrayList2.Add(task);
				}
				_insertedAfterTask[taskList] = arrayList2;
				return true;
			}
			if (!(taskList != _projectSummaryTask) || !_tasksToInsert.Contains(taskList))
			{
				break;
			}
			ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)_tasksToInsert[taskList];
			if (taskRow.IsAddAfterTaskUIDNull())
			{
				break;
			}
			taskList = taskRow.AddAfterTaskUID;
		}
		ArrayList arrayList3 = new ArrayList();
		arrayList3.Add(task);
		_insertedAfterTask[taskList] = arrayList3;
		return false;
	}

	private static double GetOptIndex(object field)
	{
		double result = 0.0;
		Type type = field.GetType();
		if (type == typeof(decimal))
		{
			result = (double)(decimal)field;
		}
		else if (type == typeof(double))
		{
			result = (double)field;
		}
		return result;
	}

	private bool ReenumerateInsertedTasks(Guid guidTask)
	{
		double num = 0.0;
		double num2 = 0.0;
		ArrayList arrayList = (ArrayList)_insertedAfterTask[guidTask];
		if (arrayList == null || arrayList.Count == 0)
		{
			return true;
		}
		if (guidTask == _projectSummaryTask)
		{
			num = FirstOptIndex;
		}
		else if (_tasksToInsert.Contains(guidTask))
		{
			ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)_tasksToInsert[guidTask];
			num = GetOptIndex(taskRow["TASK_OPTINDX"]);
		}
		else
		{
			if (!_taskRowByGuid.Contains(guidTask))
			{
				return false;
			}
			DataRow dataRow = (DataRow)_taskRowByGuid[guidTask];
			num = GetOptIndex(dataRow["TASK_OPTINDX"]);
		}
		Guid guid = (Guid)arrayList[0];
		if (_nextTask.ContainsKey(guid))
		{
			NextTaskInfo nextTaskInfo = (NextTaskInfo)_nextTask[guid];
			num2 = nextTaskInfo.optIndex;
			if (_tasksToInsert.Contains(nextTaskInfo.guid))
			{
				ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)_tasksToInsert[nextTaskInfo.guid];
				num2 = GetOptIndex(taskRow["TASK_OPTINDX"]);
			}
		}
		else
		{
			if (_taskRowByGuid.Contains(guid))
			{
				int num3 = (int)((DataRow)_taskRowByGuid[guid])[numFieldName];
				if (++num3 < _tasks.Rows.Count)
				{
					DataRow dataRow = _tasks.Rows[num3];
					num2 = GetOptIndex(dataRow["TASK_OPTINDX"]);
				}
			}
			if (num2 <= 0.0)
			{
				return true;
			}
		}
		int count = arrayList.Count;
		double num4 = (num2 - num) / (double)(count + 1);
		if (num4 < MinimalOptIndex)
		{
			if (!_precisionFailureTask.Contains(guidTask))
			{
				_precisionFailureTask[guidTask] = null;
			}
			return true;
		}
		if (_precisionFailureTask.Contains(guidTask))
		{
			_precisionFailureTask.Remove(guidTask);
		}
		for (int num3 = 0; num3 < count; num3++)
		{
			num2 -= num4;
			guid = (Guid)arrayList[num3];
			if (!_tasksToInsert.Contains(guid))
			{
				return false;
			}
			ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)_tasksToInsert[guid];
			taskRow["TASK_OPTINDX"] = num2;
			if (_insertedAfterTask.Contains(guid) && !ReenumerateInsertedTasks(guid))
			{
				return false;
			}
		}
		return true;
	}

	public bool UpdateOutlineLevel(ProjectDataSet dataset, Guid projectUid)
	{
		_dataset = dataset;
		bool flag = false;
		ProjectDataSet.TaskDataTable task = dataset.Task;
		Hashtable hashtable = new Hashtable();
		if (task.Rows.Count > 0)
		{
			for (int i = 0; i < task.Rows.Count; i++)
			{
				ProjectDataSet.TaskRow taskRow = task[i];
				if (!taskRow.IsTASK_OUTLINE_LEVELNull())
				{
					taskRow.AddPosition = 1;
					hashtable[taskRow.TASK_UID] = taskRow;
					flag = true;
				}
			}
			if (flag)
			{
				HandleTaskInserts(dataset, projectUid, hashtable, isUpdate: true);
			}
		}
		return flag;
	}
}
