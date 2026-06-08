using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class MinimalCalendarInformation
{
	private bool isBase;

	private string name;

	private Guid uid;

	public bool IsBase => isBase;

	public string Name => name;

	public Guid Uid => uid;

	public MinimalCalendarInformation(Guid calendarUid, string name, bool isBaseCalendar)
	{
		uid = calendarUid;
		isBase = isBaseCalendar;
		this.name = name;
	}
}
