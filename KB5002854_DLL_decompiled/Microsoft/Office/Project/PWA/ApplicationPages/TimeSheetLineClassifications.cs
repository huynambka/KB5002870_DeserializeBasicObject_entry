using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class TimeSheetLineClassifications
{
	private static HashSet<Guid> standardLineClasses = new HashSet<Guid>
	{
		TimesheetConst.const_StandardLineClassGuid,
		TimesheetConst.const_SickTimeLineClassGuid,
		TimesheetConst.const_VacationLineClassGuid,
		TimesheetConst.const_AdministrativeLineClassGuid
	};

	public static TimesheetLineClassDataSet Load(PJContext context)
	{
		return SortLineClassesForDisplayInUI(context.PSI.AdminWebService.ReadLineClasses(TimesheetEnum.LineClassType.Regular, TimesheetEnum.LineClassState.Enabled));
	}

	internal static TimesheetLineClassDataSet SortLineClassesForDisplayInUI(TimesheetLineClassDataSet lineClasses)
	{
		TimesheetLineClassDataSet timesheetLineClassDataSet = new TimesheetLineClassDataSet();
		ImportRowsIntoDataSet(isImportingStandardClasses: true, timesheetLineClassDataSet, lineClasses);
		ImportRowsIntoDataSet(isImportingStandardClasses: false, timesheetLineClassDataSet, lineClasses);
		return timesheetLineClassDataSet;
	}

	private static void ImportRowsIntoDataSet(bool isImportingStandardClasses, TimesheetLineClassDataSet destination, TimesheetLineClassDataSet source)
	{
		(from row in source.LineClasses.Rows.OfType<TimesheetLineClassDataSet.LineClassesRow>()
			where isImportingStandardClasses == standardLineClasses.Contains(row.TS_LINE_CLASS_UID)
			select row).Apply(delegate(TimesheetLineClassDataSet.LineClassesRow row)
		{
			destination.LineClasses.ImportRow(row);
		});
	}
}
