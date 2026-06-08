using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetClassSyncMessage
{
	private Guid m_classUid;

	private TimesheetEnum.LineClassType m_classType;

	private string m_className;

	private string m_classDescription;

	public Guid ClassUid => m_classUid;

	public TimesheetEnum.LineClassType ClassType => m_classType;

	public string ClassName => m_className;

	public string ClassDescription => m_classDescription;

	public ReportTimesheetClassSyncMessage(Guid classUid, TimesheetEnum.LineClassType classType, string className, string classDescription)
	{
		m_classUid = classUid;
		m_classType = classType;
		m_className = className;
		m_classDescription = classDescription;
	}

	public override string ToString()
	{
		return string.Concat("ClassUid='", ClassUid, "'. ClassType='", ClassType, "'");
	}
}
