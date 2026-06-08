using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetClassSyncMessageEx : ReportingBaseMessage
{
	private string Name;

	private string Description;

	private TimesheetEnum.LineClassType ClsType;

	public Guid ClassUID => m_itemUID;

	public TimesheetEnum.LineClassType ClassType => ClsType;

	public string ClassName => Name;

	public string ClassDescription => Description;

	public ReportTimesheetClassSyncMessageEx(Guid classUid, TimesheetEnum.LineClassType classType, string className, string classDescription, bool isPartOfRefresh)
		: base(MessageAreaType.Timesheet, classUid, isPartOfRefresh)
	{
		Name = className;
		Description = classDescription;
		ClsType = classType;
	}

	public override string ToString()
	{
		return string.Concat("ClassUID='", ClassUID, "'. ClassType='", ClassType, "'");
	}
}
