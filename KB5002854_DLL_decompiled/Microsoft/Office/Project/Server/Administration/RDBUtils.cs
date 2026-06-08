using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

public static class RDBUtils
{
	private static List<string> RDBColumnPoolTables = new List<string>
	{
		"MSP_EpmCPAssnStr0", "MSP_EpmCPAssnUid0", "MSP_EpmCPAssnVar0", "MSP_EpmCPPrjStr0", "MSP_EpmCPPrjUid0", "MSP_EpmCPPrjVar0", "MSP_EpmCPResStr0", "MSP_EpmCPResUid0", "MSP_EpmCPResVar0", "MSP_EpmCPTaskStr0",
		"MSP_EpmCPTaskUid0", "MSP_EpmCPTaskVar0", "MSP_EpmCPAssnStr1", "MSP_EpmCPAssnUid1", "MSP_EpmCPAssnVar1", "MSP_EpmCPPrjStr1", "MSP_EpmCPPrjUid1", "MSP_EpmCPPrjVar1", "MSP_EpmCPResStr1", "MSP_EpmCPResUid1",
		"MSP_EpmCPResVar1", "MSP_EpmCPTaskStr1", "MSP_EpmCPTaskUid1", "MSP_EpmCPTaskVar1", "MSP_EpmCPAssnStr2", "MSP_EpmCPAssnUid2", "MSP_EpmCPAssnVar2", "MSP_EpmCPPrjStr2", "MSP_EpmCPPrjUid2", "MSP_EpmCPPrjVar2",
		"MSP_EpmCPResStr2", "MSP_EpmCPResUid2", "MSP_EpmCPResVar2", "MSP_EpmCPTaskStr2", "MSP_EpmCPTaskUid2", "MSP_EpmCPTaskVar2", "MSP_EpmCPAssnStr3", "MSP_EpmCPPrjStr3", "MSP_EpmCPResStr3", "MSP_EpmCPTaskStr3",
		"MSP_EpmCPAssnStr4", "MSP_EpmCPPrjStr4", "MSP_EpmCPResStr4", "MSP_EpmCPTaskStr4", "MSP_EpmCPAssnStr5", "MSP_EpmCPPrjStr5", "MSP_EpmCPResStr5", "MSP_EpmCPTaskStr5", "MSP_EpmCPAssnStr6", "MSP_EpmCPPrjStr6",
		"MSP_EpmCPResStr6", "MSP_EpmCPTaskStr6", "MSP_EpmCPAssnStr7", "MSP_EpmCPPrjStr7", "MSP_EpmCPResStr7", "MSP_EpmCPTaskStr7", "MSP_EpmCPAssnStr8", "MSP_EpmCPPrjStr8", "MSP_EpmCPResStr8", "MSP_EpmCPTaskStr8",
		"MSP_EpmCPAssnStr9", "MSP_EpmCPPrjStr9", "MSP_EpmCPResStr9", "MSP_EpmCPTaskStr9", "MSP_EpmCPAssnStr10", "MSP_EpmCPPrjStr10", "MSP_EpmCPResStr10", "MSP_EpmCPTaskStr10", "MSP_EpmCPAssnStr11", "MSP_EpmCPPrjStr11",
		"MSP_EpmCPResStr11", "MSP_EpmCPTaskStr11", "MSP_EpmCPAssnStr12", "MSP_EpmCPPrjStr12", "MSP_EpmCPResStr12", "MSP_EpmCPTaskStr12", "MSP_EpmCPAssnStr13", "MSP_EpmCPPrjStr13", "MSP_EpmCPResStr13", "MSP_EpmCPTaskStr13",
		"MSP_EpmCPAssnStr14", "MSP_EpmCPPrjStr14", "MSP_EpmCPResStr14", "MSP_EpmCPTaskStr14", "MSP_EpmCPAssnStr15", "MSP_EpmCPPrjStr15", "MSP_EpmCPResStr15", "MSP_EpmCPTaskStr15", "MSP_EpmCPAssnStr16", "MSP_EpmCPPrjStr16",
		"MSP_EpmCPResStr16", "MSP_EpmCPTaskStr16", "MSP_EpmCPAssnStr17", "MSP_EpmCPPrjStr17", "MSP_EpmCPResStr17", "MSP_EpmCPTaskStr17", "MSP_EpmCPAssnStr18", "MSP_EpmCPPrjStr18", "MSP_EpmCPResStr18", "MSP_EpmCPTaskStr18",
		"MSP_EpmCPAssnStr19", "MSP_EpmCPPrjStr19", "MSP_EpmCPResStr19", "MSP_EpmCPTaskStr19", "MSP_EpmCPAssnStr20", "MSP_EpmCPPrjStr20", "MSP_EpmCPResStr20", "MSP_EpmCPTaskStr20", "MSP_EpmCPAssnStr21", "MSP_EpmCPPrjStr21",
		"MSP_EpmCPResStr21", "MSP_EpmCPTaskStr21", "MSP_EpmCPAssnStr22", "MSP_EpmCPPrjStr22", "MSP_EpmCPResStr22", "MSP_EpmCPTaskStr22", "MSP_EpmCPAssnStr23", "MSP_EpmCPPrjStr23", "MSP_EpmCPResStr23", "MSP_EpmCPTaskStr23",
		"MSP_EpmCPAssnStr24", "MSP_EpmCPPrjStr24", "MSP_EpmCPResStr24", "MSP_EpmCPTaskStr24", "MSP_EpmCPAssnStr25", "MSP_EpmCPPrjStr25", "MSP_EpmCPResStr25", "MSP_EpmCPTaskStr25", "MSP_EpmCPAssnStr26", "MSP_EpmCPPrjStr26",
		"MSP_EpmCPResStr26", "MSP_EpmCPTaskStr26", "MSP_EpmCPAssnStr27", "MSP_EpmCPPrjStr27", "MSP_EpmCPResStr27", "MSP_EpmCPTaskStr27", "MSP_EpmCPAssnStr28", "MSP_EpmCPPrjStr28", "MSP_EpmCPResStr28", "MSP_EpmCPTaskStr28",
		"MSP_EpmCPAssnStr29", "MSP_EpmCPPrjStr29", "MSP_EpmCPResStr29", "MSP_EpmCPTaskStr29", "MSP_EpmCPAssnUid3", "MSP_EpmCPPrjUid3", "MSP_EpmCPResUid3", "MSP_EpmCPTaskUid3", "MSP_EpmCPAssnUid4", "MSP_EpmCPPrjUid4",
		"MSP_EpmCPResUid4", "MSP_EpmCPTaskUid4", "MSP_EpmCPAssnUid5", "MSP_EpmCPPrjUid5", "MSP_EpmCPResUid5", "MSP_EpmCPTaskUid5", "MSP_EpmCPAssnUid6", "MSP_EpmCPPrjUid6", "MSP_EpmCPResUid6", "MSP_EpmCPTaskUid6",
		"MSP_EpmCPAssnUid7", "MSP_EpmCPPrjUid7", "MSP_EpmCPResUid7", "MSP_EpmCPTaskUid7", "MSP_EpmCPAssnUid8", "MSP_EpmCPPrjUid8", "MSP_EpmCPResUid8", "MSP_EpmCPTaskUid8", "MSP_EpmCPAssnVar3", "MSP_EpmCPPrjVar3",
		"MSP_EpmCPResVar3", "MSP_EpmCPTaskVar3", "MSP_EpmCPAssnVar4", "MSP_EpmCPPrjVar4", "MSP_EpmCPResVar4", "MSP_EpmCPTaskVar4", "MSP_EpmCPAssnVar5", "MSP_EpmCPPrjVar5", "MSP_EpmCPResVar5", "MSP_EpmCPTaskVar5",
		"MSP_EpmCPAssnVar6", "MSP_EpmCPPrjVar6", "MSP_EpmCPResVar6", "MSP_EpmCPTaskVar6", "MSP_EpmCPAssnVar7", "MSP_EpmCPPrjVar7", "MSP_EpmCPResVar7", "MSP_EpmCPTaskVar7", "MSP_EpmCPAssnVar8", "MSP_EpmCPPrjVar8",
		"MSP_EpmCPResVar8", "MSP_EpmCPTaskVar8", "MSP_TimesheetCPStr0", "MSP_TimesheetCPUid0", "MSP_TimesheetCPVar0", "MSP_TimesheetCPStr1", "MSP_TimesheetCPUid1", "MSP_TimesheetCPVar1", "MSP_TimesheetCPStr2", "MSP_TimesheetCPUid2",
		"MSP_TimesheetCPVar2", "MSP_TimesheetCPStr3", "MSP_TimesheetCPStr4", "MSP_TimesheetCPStr5", "MSP_TimesheetCPStr6", "MSP_TimesheetCPStr7", "MSP_TimesheetCPStr8", "MSP_TimesheetCPStr9", "MSP_TimesheetCPStr10", "MSP_TimesheetCPStr11",
		"MSP_TimesheetCPStr12", "MSP_TimesheetCPStr13", "MSP_TimesheetCPStr14", "MSP_TimesheetCPStr15", "MSP_TimesheetCPStr16", "MSP_TimesheetCPStr17", "MSP_TimesheetCPStr18", "MSP_TimesheetCPStr19", "MSP_TimesheetCPStr20", "MSP_TimesheetCPStr21",
		"MSP_TimesheetCPStr22", "MSP_TimesheetCPStr23", "MSP_TimesheetCPStr24", "MSP_TimesheetCPStr25", "MSP_TimesheetCPStr26", "MSP_TimesheetCPStr27", "MSP_TimesheetCPStr28", "MSP_TimesheetCPStr29", "MSP_TimesheetCPUid3", "MSP_TimesheetCPUid4",
		"MSP_TimesheetCPUid5", "MSP_TimesheetCPUid6", "MSP_TimesheetCPUid7", "MSP_TimesheetCPUid8", "MSP_TimesheetCPVar3", "MSP_TimesheetCPVar4", "MSP_TimesheetCPVar5", "MSP_TimesheetCPVar6", "MSP_TimesheetCPVar7", "MSP_TimesheetCPVar8"
	};

	public static bool IsKnownColumnPoolTable(string columnPoolTableName)
	{
		if (string.IsNullOrWhiteSpace(columnPoolTableName))
		{
			return false;
		}
		return RDBColumnPoolTables.Exists((string table) => string.Compare(table, columnPoolTableName, StringComparison.OrdinalIgnoreCase) == 0);
	}

	public static bool IsRDBUserViewsEnabled()
	{
		return !SPFarm.IsSPO;
	}
}
