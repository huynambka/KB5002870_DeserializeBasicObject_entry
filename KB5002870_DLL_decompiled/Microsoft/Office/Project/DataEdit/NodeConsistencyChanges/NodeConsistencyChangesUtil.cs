using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class NodeConsistencyChangesUtil
{
	private static List<int> _readonlyTaskColumns;

	private static List<int> _readonlyAssignmentColumns;

	private static List<int> _readonlyLinkColumns;

	private static List<int> _readonlyProjectColumns;

	private static List<int> _readonlyResourceColumns;

	private static List<int> _readonlyProjectCustomFieldColumns;

	private static List<int> _readonlyTaskCustomFieldColumns;

	private static List<int> _readonlyAssignmentCustomFieldColumns;

	private static List<int> _readonlyResourceCustomFieldColumns;

	public NodeConsistencyStateQuerier Querier { get; set; }

	internal NodeConsistencyChangesUtil()
	{
	}

	internal static void ConvertCosts(ProjectUpdatesDataSet dataset, bool toInternal, bool convertIntrinsicFields, bool convertCustomFields)
	{
		double num = (toInternal ? 100.0 : 0.01);
		if (convertIntrinsicFields)
		{
			string[] array = new string[7] { "TASK_COST", "TASK_OVT_COST", "TASK_FIXED_COST", "TASK_ACT_COST", "TASK_ACT_OVT_COST", "TASK_REM_COST", "TASK_REM_OVT_COST" };
			string[] array2 = new string[8] { "RES_COST", "RES_OVT_COST", "RES_COST_PER_USE", "RES_ACT_COST", "RES_ACT_OVT_COST", "RB_BASE_COST", "RES_REM_COST", "RES_REM_OVT_COST" };
			string[] array3 = new string[8] { "ASSN_COST", "ASSN_OVT_COST", "ASSN_ACT_COST", "ASSN_ACT_OVT_COST", "AB_COST", "ASSN_REM_COST", "ASSN_REM_OVT_COST", "AB_COST_PER_USE" };
			bool[] array4 = new bool[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array4[i] = dataset.Task.Columns[array[i]].ReadOnly;
				dataset.Task.Columns[array[i]].ReadOnly = false;
			}
			for (int j = 0; j < dataset.Task.Rows.Count; j++)
			{
				ProjectUpdatesDataSet.TaskRow taskRow = (ProjectUpdatesDataSet.TaskRow)dataset.Task.Rows[j];
				if (taskRow.RowState != DataRowState.Added && taskRow.RowState != DataRowState.Modified)
				{
					continue;
				}
				for (int k = 0; k < array.Length; k++)
				{
					if (taskRow[array[k]] != DBNull.Value)
					{
						taskRow[array[k]] = Math.Round((double)taskRow[array[k]] * num, 2);
					}
				}
			}
			for (int l = 0; l < array.Length; l++)
			{
				dataset.Task.Columns[array[l]].ReadOnly = array4[l];
			}
			bool[] array5 = new bool[array2.Length];
			for (int m = 0; m < array2.Length; m++)
			{
				array5[m] = dataset.ProjectResource.Columns[array2[m]].ReadOnly;
				dataset.ProjectResource.Columns[array2[m]].ReadOnly = false;
			}
			for (int n = 0; n < dataset.ProjectResource.Rows.Count; n++)
			{
				ProjectUpdatesDataSet.ProjectResourceRow projectResourceRow = (ProjectUpdatesDataSet.ProjectResourceRow)dataset.ProjectResource.Rows[n];
				if (projectResourceRow.RowState != DataRowState.Added && projectResourceRow.RowState != DataRowState.Modified && projectResourceRow.RowState != DataRowState.Unchanged)
				{
					continue;
				}
				for (int num2 = 0; num2 < array2.Length; num2++)
				{
					if (projectResourceRow[array2[num2]] != DBNull.Value)
					{
						projectResourceRow[array2[num2]] = Math.Round((double)projectResourceRow[array2[num2]] * num, 2);
					}
				}
			}
			for (int num3 = 0; num3 < array2.Length; num3++)
			{
				dataset.ProjectResource.Columns[array2[num3]].ReadOnly = array5[num3];
			}
			bool[] array6 = new bool[array3.Length];
			for (int num4 = 0; num4 < array3.Length; num4++)
			{
				array6[num4] = dataset.Assignment.Columns[array3[num4]].ReadOnly;
				dataset.Assignment.Columns[array3[num4]].ReadOnly = false;
			}
			for (int num5 = 0; num5 < dataset.Assignment.Rows.Count; num5++)
			{
				ProjectUpdatesDataSet.AssignmentRow assignmentRow = (ProjectUpdatesDataSet.AssignmentRow)dataset.Assignment.Rows[num5];
				if (assignmentRow.RowState != DataRowState.Added && assignmentRow.RowState != DataRowState.Modified)
				{
					continue;
				}
				for (int num6 = 0; num6 < array3.Length; num6++)
				{
					if (assignmentRow[array3[num6]] != DBNull.Value)
					{
						assignmentRow[array3[num6]] = Math.Round((double)assignmentRow[array3[num6]] * num, 2);
					}
				}
			}
			for (int num7 = 0; num7 < array3.Length; num7++)
			{
				dataset.Assignment.Columns[array3[num7]].ReadOnly = array6[num7];
			}
		}
		if (convertCustomFields)
		{
			ConversionTypeManager.ConvertCustomFieldCosts(dataset.ProjectCustomFields, toInternal);
			ConversionTypeManager.ConvertCustomFieldCosts(dataset.TaskCustomFields, toInternal);
			ConversionTypeManager.ConvertCustomFieldCosts(dataset.ProjectResourceCustomFields, toInternal);
			ConversionTypeManager.ConvertCustomFieldCosts(dataset.AssignmentCustomFields, toInternal);
		}
	}

	internal static void AppendColumnName(StringBuilder builder, string columnName)
	{
		if (builder.Length > 0)
		{
			builder.Append(',');
		}
		builder.Append(columnName);
	}

	internal static void SetReadOnlyColumns(ProjectUpdatesDataSet ds, bool setReadOnly)
	{
		List<int> taskReadOnlyColumns = GetTaskReadOnlyColumns();
		SetReadOnlyColumns(ds.Task, taskReadOnlyColumns, setReadOnly);
		List<int> linkReadOnlyColumns = GetLinkReadOnlyColumns();
		SetReadOnlyColumns(ds.Dependency, linkReadOnlyColumns, setReadOnly);
		List<int> assignmentReadOnlyColumns = GetAssignmentReadOnlyColumns();
		SetReadOnlyColumns(ds.Assignment, assignmentReadOnlyColumns, setReadOnly);
		List<int> projectReadOnlyColumns = GetProjectReadOnlyColumns();
		SetReadOnlyColumns(ds.Project, projectReadOnlyColumns, setReadOnly);
		List<int> resourceReadOnlyColumns = GetResourceReadOnlyColumns();
		SetReadOnlyColumns(ds.ProjectResource, resourceReadOnlyColumns, setReadOnly);
		List<int> projectCustomFieldReadOnlyColumns = GetProjectCustomFieldReadOnlyColumns();
		SetReadOnlyColumns(ds.ProjectCustomFields, projectCustomFieldReadOnlyColumns, setReadOnly);
		List<int> taskCustomFieldReadOnlyColumns = GetTaskCustomFieldReadOnlyColumns();
		SetReadOnlyColumns(ds.TaskCustomFields, taskCustomFieldReadOnlyColumns, setReadOnly);
		List<int> resourceCustomFieldReadOnlyColumns = GetResourceCustomFieldReadOnlyColumns();
		SetReadOnlyColumns(ds.ProjectResourceCustomFields, resourceCustomFieldReadOnlyColumns, setReadOnly);
		List<int> assignmentCustomFieldReadOnlyColumns = GetAssignmentCustomFieldReadOnlyColumns();
		SetReadOnlyColumns(ds.AssignmentCustomFields, assignmentCustomFieldReadOnlyColumns, setReadOnly);
	}

	private static void SetReadOnlyColumns(DataTable table, List<int> indices, bool setReadOnly)
	{
		foreach (int index in indices)
		{
			table.Columns[index].ReadOnly = setReadOnly;
		}
	}

	private static List<int> GetTaskReadOnlyColumns()
	{
		if (_readonlyTaskColumns == null)
		{
			List<int> list = new List<int>();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			for (int i = 0; i < projectUpdatesDataSet.Task.Columns.Count; i++)
			{
				if (projectUpdatesDataSet.Task.Columns[i].ReadOnly)
				{
					list.Add(i);
				}
			}
			_readonlyTaskColumns = list;
		}
		return _readonlyTaskColumns;
	}

	private static List<int> GetLinkReadOnlyColumns()
	{
		if (_readonlyLinkColumns == null)
		{
			List<int> list = new List<int>();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			for (int i = 0; i < projectUpdatesDataSet.Dependency.Columns.Count; i++)
			{
				if (projectUpdatesDataSet.Dependency.Columns[i].ReadOnly)
				{
					list.Add(i);
				}
			}
			_readonlyLinkColumns = list;
		}
		return _readonlyLinkColumns;
	}

	private static List<int> GetProjectReadOnlyColumns()
	{
		if (_readonlyProjectColumns == null)
		{
			List<int> list = new List<int>();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			for (int i = 0; i < projectUpdatesDataSet.Project.Columns.Count; i++)
			{
				if (projectUpdatesDataSet.Project.Columns[i].ReadOnly)
				{
					list.Add(i);
				}
			}
			_readonlyProjectColumns = list;
		}
		return _readonlyProjectColumns;
	}

	private static List<int> GetResourceReadOnlyColumns()
	{
		if (_readonlyResourceColumns == null)
		{
			List<int> list = new List<int>();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			for (int i = 0; i < projectUpdatesDataSet.ProjectResource.Columns.Count; i++)
			{
				if (projectUpdatesDataSet.ProjectResource.Columns[i].ReadOnly)
				{
					list.Add(i);
				}
			}
			_readonlyResourceColumns = list;
		}
		return _readonlyResourceColumns;
	}

	private static List<int> GetAssignmentReadOnlyColumns()
	{
		if (_readonlyAssignmentColumns == null)
		{
			List<int> list = new List<int>();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			for (int i = 0; i < projectUpdatesDataSet.Assignment.Columns.Count; i++)
			{
				if (projectUpdatesDataSet.Assignment.Columns[i].ReadOnly)
				{
					list.Add(i);
				}
			}
			_readonlyAssignmentColumns = list;
		}
		return _readonlyAssignmentColumns;
	}

	private static List<int> GetProjectCustomFieldReadOnlyColumns()
	{
		if (_readonlyProjectCustomFieldColumns == null)
		{
			List<int> list = new List<int>();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			for (int i = 0; i < projectUpdatesDataSet.ProjectCustomFields.Columns.Count; i++)
			{
				if (projectUpdatesDataSet.ProjectCustomFields.Columns[i].ReadOnly)
				{
					list.Add(i);
				}
			}
			_readonlyProjectCustomFieldColumns = list;
		}
		return _readonlyProjectCustomFieldColumns;
	}

	private static List<int> GetTaskCustomFieldReadOnlyColumns()
	{
		if (_readonlyTaskCustomFieldColumns == null)
		{
			List<int> list = new List<int>();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			for (int i = 0; i < projectUpdatesDataSet.TaskCustomFields.Columns.Count; i++)
			{
				if (projectUpdatesDataSet.TaskCustomFields.Columns[i].ReadOnly)
				{
					list.Add(i);
				}
			}
			_readonlyTaskCustomFieldColumns = list;
		}
		return _readonlyTaskCustomFieldColumns;
	}

	private static List<int> GetAssignmentCustomFieldReadOnlyColumns()
	{
		if (_readonlyAssignmentCustomFieldColumns == null)
		{
			List<int> list = new List<int>();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			for (int i = 0; i < projectUpdatesDataSet.AssignmentCustomFields.Columns.Count; i++)
			{
				if (projectUpdatesDataSet.AssignmentCustomFields.Columns[i].ReadOnly)
				{
					list.Add(i);
				}
			}
			_readonlyAssignmentCustomFieldColumns = list;
		}
		return _readonlyAssignmentCustomFieldColumns;
	}

	private static List<int> GetResourceCustomFieldReadOnlyColumns()
	{
		if (_readonlyResourceCustomFieldColumns == null)
		{
			List<int> list = new List<int>();
			ProjectUpdatesDataSet projectUpdatesDataSet = new ProjectUpdatesDataSet();
			for (int i = 0; i < projectUpdatesDataSet.ProjectResourceCustomFields.Columns.Count; i++)
			{
				if (projectUpdatesDataSet.ProjectResourceCustomFields.Columns[i].ReadOnly)
				{
					list.Add(i);
				}
			}
			_readonlyResourceCustomFieldColumns = list;
		}
		return _readonlyResourceCustomFieldColumns;
	}
}
