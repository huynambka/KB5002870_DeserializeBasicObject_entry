using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class TaskBaselineColumns
{
	public const string TableName = "MSP_TASK_BASELINES";

	public static Dictionary<string, column> ColumnList = new Dictionary<string, column>
	{
		{
			"PROJ_UID",
			new column(DBNull.Value)
		},
		{
			"TASK_UID",
			new column(DBNull.Value)
		},
		{
			"TB_BASE_NUM",
			new column(DBNull.Value)
		},
		{
			"TB_BASE_DUR",
			new column(0)
		},
		{
			"TB_BASE_DUR_FMT",
			new column(0)
		},
		{
			"TB_BASE_START",
			new column(0)
		},
		{
			"TB_BASE_FINISH",
			new column(0)
		},
		{
			"TB_BASE_WORK",
			new column(0m)
		},
		{
			"TB_BASE_COST",
			new column(0m)
		},
		{
			"TB_BASE_FIXED_COST",
			new column(0m)
		},
		{
			"TB_BASE_FIXED_COST_ACCRUAL",
			new column(0)
		},
		{
			"TB_BASE_COMMITMENT_START",
			new column(DBNull.Value)
		},
		{
			"TB_BASE_COMMITMENT_FINISH",
			new column(DBNull.Value)
		},
		{
			"TB_BASE_BUDGET_WORK",
			new column(0m)
		},
		{
			"TB_BASE_BUDGET_COST",
			new column(0m)
		},
		{
			"TB_BASE_CONTOUR_DATA",
			new column(DBNull.Value)
		}
	};

	public static object GetDefaultValue(string ColumnValue)
	{
		if (ColumnList.ContainsKey(ColumnValue))
		{
			return ColumnList[ColumnValue].defaultValue();
		}
		return null;
	}
}
