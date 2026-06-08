using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.ExchangeSync;

internal static class TaskProperties
{
	public class TaskPercentCompleteProp : ITaskProperty
	{
		private const string DataField = "ASSN_PCT_WORK_COMPLETE";

		private static BasePathToElementType _path;

		public uint pid => 251658274u;

		public int Mask => 2;

		public static BasePathToElementType Path
		{
			get
			{
				if (_path == null)
				{
					_path = new PathToUnindexedFieldType();
					((PathToUnindexedFieldType)_path).FieldURI = UnindexedFieldURIType.taskPercentComplete;
				}
				return _path;
			}
		}

		public bool IsConflictingProperty(int propertyMask)
		{
			return false;
		}

		public object GetValue(ExchangePullTasksDataSet.PullTasksRow pulledRow, TaskType task, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			return task.PercentComplete;
		}

		public bool IsDifferent(TaskType task, DataRow row, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			double value = ((row["ASSN_PCT_WORK_COMPLETE"] == DBNull.Value) ? 0.0 : Convert.ToDouble(row["ASSN_PCT_WORK_COMPLETE"]));
			return task.PercentComplete.CompareTo(value) != 0;
		}

		public void SetChangeDescription(List<SetItemFieldType> changes, IPlatformContext context, ExchangeSyncDataSet.AssignmentsRow row)
		{
			if (changes == null)
			{
				throw new ArgumentNullException("changes");
			}
			SetItemFieldType setItemFieldType = new SetItemFieldType();
			TaskType taskType = new TaskType();
			InitValue(row, taskType);
			setItemFieldType.Item = Path;
			setItemFieldType.Item1 = taskType;
			if (taskType.PercentComplete < 100.0)
			{
				SetItemFieldType setItemFieldType2 = new SetItemFieldType();
				TaskType taskType2 = new TaskType();
				taskType2.Status = TaskStatusType.InProgress;
				taskType2.StatusSpecified = true;
				setItemFieldType2.Item = new PathToUnindexedFieldType();
				((PathToUnindexedFieldType)setItemFieldType2.Item).FieldURI = UnindexedFieldURIType.taskStatus;
				setItemFieldType2.Item1 = taskType2;
				changes.Add(setItemFieldType2);
			}
			if (100.0 == taskType.PercentComplete)
			{
				SetItemFieldType setItemFieldType3 = new SetItemFieldType();
				TaskType taskType3 = new TaskType();
				taskType3.CompleteDate = DateTime.SpecifyKind(PlatformContextUtility.GetTodaysDate(context), DateTimeKind.Local);
				taskType3.CompleteDateSpecified = true;
				setItemFieldType3.Item = new PathToUnindexedFieldType();
				((PathToUnindexedFieldType)setItemFieldType3.Item).FieldURI = UnindexedFieldURIType.taskCompleteDate;
				setItemFieldType3.Item1 = taskType3;
				changes.Add(setItemFieldType3);
			}
			changes.Add(setItemFieldType);
		}

		public void InitValue(ExchangeSyncDataSet.AssignmentsRow row, TaskType task)
		{
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			task.PercentComplete = (row.IsASSN_PCT_WORK_COMPLETENull() ? 0.0 : Convert.ToDouble(row.ASSN_PCT_WORK_COMPLETE));
			task.PercentCompleteSpecified = true;
		}
	}

	public class TaskBodyProp : ITaskProperty
	{
		private static BasePathToElementType path;

		public uint pid
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public int Mask
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public static BasePathToElementType Path
		{
			get
			{
				if (path == null)
				{
					path = new PathToUnindexedFieldType();
					((PathToUnindexedFieldType)path).FieldURI = UnindexedFieldURIType.itemBody;
				}
				return path;
			}
		}

		public bool IsDifferent(TaskType task, DataRow row, ExchangeSyncUtil util)
		{
			return !(row is ExchangePullTasksDataSet.PullTasksRow);
		}

		public void SetChangeDescription(List<SetItemFieldType> changes, IPlatformContext context, ExchangeSyncDataSet.AssignmentsRow row)
		{
			if (changes == null)
			{
				throw new ArgumentNullException("changes");
			}
			SetItemFieldType setItemFieldType = new SetItemFieldType();
			TaskType taskType = new TaskType();
			InitValue(row, taskType);
			setItemFieldType.Item = Path;
			setItemFieldType.Item1 = taskType;
			changes.Add(setItemFieldType);
		}

		public object GetValue(ExchangePullTasksDataSet.PullTasksRow pulledRow, TaskType row, ExchangeSyncUtil util)
		{
			throw new NotImplementedException();
		}

		public object GetValue(object value)
		{
			throw new NotImplementedException();
		}

		public void InitValue(ExchangeSyncDataSet.AssignmentsRow row, TaskType task)
		{
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (task.Body == null)
			{
				task.Body = new BodyType();
			}
			if (!(row["AssignmentStatus"] is DBNull))
			{
				switch (row.Field<int>("AssignmentStatus"))
				{
				case 0:
					task.Body.Value = string.Empty;
					break;
				case 1:
					task.Body.Value = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
					{
						PSResourceManager.PSI.GetString("EXCHANGE_SYNC_APPROVAL_TASK_BODY"),
						row.Field<string>("AssignmentComment")
					});
					break;
				case 2:
					task.Body.Value = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
					{
						PSResourceManager.PSI.GetString("EXCHANGE_SYNC_REJECTION_TASK_BODY"),
						row.Field<string>("AssignmentComment")
					});
					break;
				default:
					throw new InvalidOperationException("Invalid assignment transaction type");
				}
			}
		}

		public bool IsConflictingProperty(int propertyMask)
		{
			return false;
		}
	}

	public class TaskSubjectProp : ITaskProperty
	{
		private const string DataField = "TASK_NAME";

		private static BasePathToElementType _path;

		public uint pid => 251658273u;

		public int Mask => 32;

		public static BasePathToElementType Path
		{
			get
			{
				if (_path == null)
				{
					_path = new PathToUnindexedFieldType();
					((PathToUnindexedFieldType)_path).FieldURI = UnindexedFieldURIType.itemSubject;
				}
				return _path;
			}
		}

		public bool IsConflictingProperty(int propertyMask)
		{
			return false;
		}

		public object GetValue(ExchangePullTasksDataSet.PullTasksRow pulledRow, TaskType task, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (pulledRow == null)
			{
				throw new ArgumentNullException("pulledRow");
			}
			return GetSubjectNoHierarchy(pulledRow, task);
		}

		private string GetSubjectNoHierarchy(DataRow row, TaskType task)
		{
			string text = ((row["TASK_HIERARCHY"] == DBNull.Value) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " ({0})", new object[1] { ((string)row["TASK_HIERARCHY"]).Replace('\r', '\\') }));
			if (!string.IsNullOrEmpty(text) && task.Subject.EndsWith(text, StringComparison.Ordinal))
			{
				return task.Subject.Substring(0, task.Subject.Length - text.Length);
			}
			return task.Subject;
		}

		public bool IsDifferent(TaskType task, DataRow row, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (task.Subject == null)
			{
				return true;
			}
			string strB = ((row["TASK_NAME"] == DBNull.Value) ? string.Empty : ((string)row["TASK_NAME"]));
			return string.Compare(GetSubjectNoHierarchy(row, task), strB, StringComparison.Ordinal) != 0;
		}

		public void SetChangeDescription(List<SetItemFieldType> changes, IPlatformContext context, ExchangeSyncDataSet.AssignmentsRow row)
		{
			if (changes == null)
			{
				throw new ArgumentNullException("changes");
			}
			SetItemFieldType setItemFieldType = new SetItemFieldType();
			TaskType taskType = new TaskType();
			InitValue(row, taskType);
			setItemFieldType.Item = Path;
			setItemFieldType.Item1 = taskType;
			changes.Add(setItemFieldType);
		}

		public void InitValue(ExchangeSyncDataSet.AssignmentsRow row, TaskType task)
		{
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			string text = string.Empty;
			if (!row.IsTASK_HIERARCHYNull() && !string.IsNullOrEmpty(row.TASK_HIERARCHY))
			{
				text = row.TASK_HIERARCHY.Replace('\r', '\\');
			}
			task.Subject = (row.IsTASK_NAMENull() ? string.Empty : row.TASK_NAME);
			if (!string.IsNullOrEmpty(task.Subject) && !string.IsNullOrEmpty(text))
			{
				task.Subject += string.Format(CultureInfo.InvariantCulture, " ({0})", new object[1] { text });
			}
		}
	}

	public class TaskStartDateProp : ITaskProperty
	{
		private const string DataField = "ASSN_START_DATE";

		private static BasePathToElementType _path;

		public uint pid => 251658252u;

		public int Mask => 8;

		public static BasePathToElementType Path
		{
			get
			{
				if (_path == null)
				{
					_path = new PathToUnindexedFieldType();
					((PathToUnindexedFieldType)_path).FieldURI = UnindexedFieldURIType.taskStartDate;
				}
				return _path;
			}
		}

		public bool IsConflictingProperty(int propertyMask)
		{
			if ((propertyMask & 1) == 1 && (propertyMask & 2) == 2 && (propertyMask & 4) == 4)
			{
				return true;
			}
			return false;
		}

		public object GetValue(ExchangePullTasksDataSet.PullTasksRow pulledRow, TaskType task, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (util == null)
			{
				throw new ArgumentNullException("util");
			}
			DateTime dateTime = DateTime.SpecifyKind(task.StartDate.Date.Add(pulledRow.PROJ_OPT_DEF_START_TIME.TimeOfDay), DateTimeKind.Local);
			DateTime dateTime2 = util.ConvertTimeZone(WinConst.s_min_date);
			if (dateTime < dateTime2)
			{
				return dateTime2;
			}
			return dateTime;
		}

		public bool IsDifferent(TaskType task, DataRow row, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (util == null)
			{
				throw new ArgumentNullException("util");
			}
			DateTime sourceDateTime = ((row["ASSN_START_DATE"] == DBNull.Value) ? DateTime.MinValue : ((DateTime)row["ASSN_START_DATE"]));
			return task.StartDate.CompareTo(util.ConvertTimeZone(sourceDateTime)) != 0;
		}

		public void SetChangeDescription(List<SetItemFieldType> changes, IPlatformContext context, ExchangeSyncDataSet.AssignmentsRow row)
		{
			if (changes == null)
			{
				throw new ArgumentNullException("changes");
			}
			SetItemFieldType setItemFieldType = new SetItemFieldType();
			TaskType taskType = new TaskType();
			InitValue(row, taskType);
			setItemFieldType.Item = Path;
			setItemFieldType.Item1 = taskType;
			changes.Add(setItemFieldType);
		}

		public void InitValue(ExchangeSyncDataSet.AssignmentsRow row, TaskType task)
		{
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			task.StartDate = DateTime.SpecifyKind(row.IsASSN_START_DATENull() ? DateTime.MinValue : row.ASSN_START_DATE, DateTimeKind.Local);
			task.StartDateSpecified = true;
		}
	}

	public class TaskDueDateProp : ITaskProperty
	{
		private const string DataField = "ASSN_FINISH_DATE";

		private static BasePathToElementType _path;

		public uint pid => 251658253u;

		public int Mask => 16;

		public static BasePathToElementType Path
		{
			get
			{
				if (_path == null)
				{
					_path = new PathToUnindexedFieldType();
					((PathToUnindexedFieldType)_path).FieldURI = UnindexedFieldURIType.taskDueDate;
				}
				return _path;
			}
		}

		public bool IsConflictingProperty(int propertyMask)
		{
			if ((propertyMask & 1) == 1 && (propertyMask & 2) == 2 && (propertyMask & 4) == 4)
			{
				return true;
			}
			return false;
		}

		public object GetValue(ExchangePullTasksDataSet.PullTasksRow pulledRow, TaskType task, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (util == null)
			{
				throw new ArgumentNullException("util");
			}
			DateTime dateTime = DateTime.SpecifyKind(task.DueDate.Date.Add(pulledRow.PROJ_OPT_DEF_FINISH_TIME.TimeOfDay), DateTimeKind.Local);
			DateTime dateTime2 = util.ConvertTimeZone(WinConst.s_max_date);
			if (dateTime > dateTime2)
			{
				dateTime = dateTime2;
			}
			return dateTime;
		}

		public bool IsDifferent(TaskType task, DataRow row, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			DateTime sourceDateTime = ((row["ASSN_FINISH_DATE"] == DBNull.Value) ? DateTime.MaxValue : ((DateTime)row["ASSN_FINISH_DATE"]));
			return task.DueDate.CompareTo(util.ConvertTimeZone(sourceDateTime)) != 0;
		}

		public void SetChangeDescription(List<SetItemFieldType> changes, IPlatformContext context, ExchangeSyncDataSet.AssignmentsRow row)
		{
			if (changes == null)
			{
				throw new ArgumentNullException("changes");
			}
			SetItemFieldType setItemFieldType = new SetItemFieldType();
			TaskType taskType = new TaskType();
			InitValue(row, taskType);
			setItemFieldType.Item = Path;
			setItemFieldType.Item1 = taskType;
			changes.Add(setItemFieldType);
		}

		public void InitValue(ExchangeSyncDataSet.AssignmentsRow row, TaskType task)
		{
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			task.DueDate = DateTime.SpecifyKind(row.IsASSN_FINISH_DATENull() ? DateTime.MaxValue : row.ASSN_FINISH_DATE, DateTimeKind.Local);
			task.DueDateSpecified = true;
		}
	}

	public class TaskActualWorkProp : ITaskProperty
	{
		private const string DataField = "ASSN_ACT_WORK";

		private static BasePathToElementType _path;

		public uint pid => 251658250u;

		public int Mask => 4;

		public static BasePathToElementType Path
		{
			get
			{
				if (_path == null)
				{
					_path = new PathToUnindexedFieldType();
					((PathToUnindexedFieldType)_path).FieldURI = UnindexedFieldURIType.taskActualWork;
				}
				return _path;
			}
		}

		public bool IsConflictingProperty(int propertyMask)
		{
			if ((propertyMask & 2) == 2)
			{
				return true;
			}
			return false;
		}

		public object GetValue(ExchangePullTasksDataSet.PullTasksRow pulledRow, TaskType task, ExchangeSyncUtil util)
		{
			return GetValue(task);
		}

		public int GetValue(TaskType task)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			return task.ActualWork * 1000;
		}

		public bool IsDifferent(TaskType task, DataRow row, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (util == null)
			{
				throw new ArgumentNullException("util");
			}
			int obj = ((row["ASSN_ACT_WORK"] != DBNull.Value) ? Convert.ToInt32(row["ASSN_ACT_WORK"]) : 0);
			return !GetValue(task).Equals(obj);
		}

		public void SetChangeDescription(List<SetItemFieldType> changes, IPlatformContext context, ExchangeSyncDataSet.AssignmentsRow row)
		{
			if (changes == null)
			{
				throw new ArgumentNullException("changes");
			}
			SetItemFieldType setItemFieldType = new SetItemFieldType();
			TaskType taskType = new TaskType();
			InitValue(row, taskType);
			setItemFieldType.Item = Path;
			setItemFieldType.Item1 = taskType;
			changes.Add(setItemFieldType);
		}

		public void InitValue(ExchangeSyncDataSet.AssignmentsRow row, TaskType task)
		{
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			task.ActualWork = ((!row.IsASSN_ACT_WORKNull()) ? Convert.ToInt32(row.ASSN_ACT_WORK / 1000m) : 0);
			task.ActualWorkSpecified = true;
		}
	}

	public class TaskTotalWorkProp : ITaskProperty
	{
		private const string DataField = "ASSN_WORK";

		private static BasePathToElementType _path;

		public uint pid => 251658246u;

		public int Mask => 1;

		public static BasePathToElementType Path
		{
			get
			{
				if (_path == null)
				{
					_path = new PathToUnindexedFieldType();
					((PathToUnindexedFieldType)_path).FieldURI = UnindexedFieldURIType.taskTotalWork;
				}
				return _path;
			}
		}

		public bool IsConflictingProperty(int propertyMask)
		{
			return false;
		}

		public object GetValue(ExchangePullTasksDataSet.PullTasksRow pulledRow, TaskType task, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			return (decimal)(task.TotalWork * 1000);
		}

		public decimal GetValue(TaskType task)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			return task.TotalWork * 1000;
		}

		public bool IsDifferent(TaskType task, DataRow row, ExchangeSyncUtil util)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			decimal value = ((row["ASSN_WORK"] == DBNull.Value) ? 0m : Convert.ToDecimal(row["ASSN_WORK"]));
			return !GetValue(task).Equals(value);
		}

		public void SetChangeDescription(List<SetItemFieldType> changes, IPlatformContext context, ExchangeSyncDataSet.AssignmentsRow row)
		{
			if (changes == null)
			{
				throw new ArgumentNullException("changes");
			}
			SetItemFieldType setItemFieldType = new SetItemFieldType();
			TaskType taskType = new TaskType();
			InitValue(row, taskType);
			setItemFieldType.Item = Path;
			setItemFieldType.Item1 = taskType;
			changes.Add(setItemFieldType);
		}

		public void InitValue(ExchangeSyncDataSet.AssignmentsRow row, TaskType task)
		{
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			task.TotalWork = ((!row.IsASSN_WORKNull()) ? Convert.ToInt32(row.ASSN_WORK / 1000m) : 0);
			task.TotalWorkSpecified = true;
		}
	}

	public const string ITEM_PROP_ASSNGUID = "1E40243C-C8D2-4850-B93C-DFCEBE65E276";

	private static ITaskProperty[] _allProperties;

	private static BasePathToElementType[] _allPropertyPaths;

	private static PathToExtendedFieldType _assnGuidFieldPath;

	public static ITaskProperty[] AllProperties
	{
		get
		{
			if (_allProperties == null)
			{
				_allProperties = new ITaskProperty[7]
				{
					new TaskSubjectProp(),
					new TaskStartDateProp(),
					new TaskDueDateProp(),
					new TaskActualWorkProp(),
					new TaskTotalWorkProp(),
					new TaskPercentCompleteProp(),
					new TaskBodyProp()
				};
			}
			return _allProperties;
		}
	}

	public static BasePathToElementType[] AllPropertyPaths
	{
		get
		{
			if (_allPropertyPaths == null)
			{
				_allPropertyPaths = new BasePathToElementType[8]
				{
					AssnGuidFieldPath,
					TaskSubjectProp.Path,
					TaskPercentCompleteProp.Path,
					TaskStartDateProp.Path,
					TaskDueDateProp.Path,
					TaskActualWorkProp.Path,
					TaskTotalWorkProp.Path,
					TaskBodyProp.Path
				};
			}
			return _allPropertyPaths;
		}
	}

	public static PathToExtendedFieldType AssnGuidFieldPath
	{
		get
		{
			if (_assnGuidFieldPath == null)
			{
				_assnGuidFieldPath = new PathToExtendedFieldType();
				_assnGuidFieldPath.PropertySetId = "1E40243C-C8D2-4850-B93C-DFCEBE65E276";
				_assnGuidFieldPath.PropertyName = "AssnUID";
				_assnGuidFieldPath.PropertyType = MapiPropertyTypeType.String;
			}
			return _assnGuidFieldPath;
		}
	}

	public static TaskType InitTaskItem(ExchangeSyncDataSet.AssignmentsRow row)
	{
		TaskType taskType = new TaskType();
		taskType.ItemClass = "IPM.Task.Microsoft.Office.Server.Project";
		taskType.Body = new BodyType();
		ITaskProperty[] allProperties = AllProperties;
		foreach (ITaskProperty taskProperty in allProperties)
		{
			taskProperty.InitValue(row, taskType);
		}
		ExtendedPropertyType extendedPropertyType = new ExtendedPropertyType();
		extendedPropertyType.ExtendedFieldURI = AssnGuidFieldPath;
		extendedPropertyType.Item = row.ASSN_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
		taskType.ExtendedProperty = new ExtendedPropertyType[1] { extendedPropertyType };
		return taskType;
	}
}
