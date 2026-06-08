using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class ResourceBaselineColumns
{
	public const string TableName = "MSP_PROJECT_RESOURCE_BASELINES";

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
			"RB_BASE_NUM",
			new column(DBNull.Value)
		},
		{
			"RB_BASE_WORK",
			new column(0m)
		},
		{
			"RB_BASE_COST",
			new column(0m)
		},
		{
			"RB_BASE_BUDGET_WORK",
			new column(0m)
		},
		{
			"RB_BASE_BUDGET_COST",
			new column(0m)
		},
		{
			"RB_BASE_CONTOUR_DATA",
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
