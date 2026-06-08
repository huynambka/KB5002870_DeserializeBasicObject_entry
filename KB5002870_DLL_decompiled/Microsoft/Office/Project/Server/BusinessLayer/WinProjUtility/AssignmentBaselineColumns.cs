using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class AssignmentBaselineColumns
{
	public const string TableName = "MSP_ASSIGNMENT_BASELINES";

	public static Dictionary<string, column> ColumnList = new Dictionary<string, column>
	{
		{
			"PROJ_UID",
			new column(DBNull.Value)
		},
		{
			"RES_UID",
			new column(DBNull.Value)
		},
		{
			"AB_BASE_NUM",
			new column(DBNull.Value)
		},
		{
			"AB_BASE_START",
			new column(0)
		},
		{
			"AB_BASE_FINISH",
			new column(0)
		},
		{
			"AB_BASE_WORK",
			new column(0m)
		},
		{
			"AB_BASE_COST",
			new column(0m)
		},
		{
			"AB_BASE_COST_PER_USE",
			new column(0m)
		},
		{
			"AB_BASE_BUDGET_WORK",
			new column(0m)
		},
		{
			"AB_BASE_BUDGET_COST",
			new column(0m)
		},
		{
			"AB_BASE_CONTOUR_DATA",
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
