using System;
using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetLineClass
{
	private TimesheetLineClassDataSet.LineClassesRow LineRow { get; set; }

	public bool IsEditable => LineRow.TS_LINE_CLASS_IS_EDITABLE;

	public bool DisplayByDefault => LineRow.TS_LINE_CLASS_ALWAYS_DISPLAY;

	public bool Enabled => !LineRow.TS_LINE_CLASS_IS_DISABLED;

	public string Description => LineRow.Field<string>("TS_LINE_CLASS_DESC");

	public string Name => LineRow.TS_LINE_CLASS_NAME;

	public bool ApprovalRequired => LineRow.TS_LINE_CLASS_NEED_APPROVAL;

	public bool AllowMultiLine => LineRow.TS_LINE_CLASS_MULTILINE;

	public Guid LineUid => LineRow.TS_LINE_CLASS_UID;

	public TimesheetEnum.LineClassType ClassType => (TimesheetEnum.LineClassType)LineRow.TS_LINE_CLASS_TYPE;

	public TimesheetLineClass(TimesheetLineClassDataSet.LineClassesRow lineRow)
	{
		LineRow = lineRow;
	}
}
