using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ReportingPostTimesheetClassChangedEventArgs : PostEventArgs
{
	private Guid m_classGuid;

	private TimesheetEnum.LineClassType m_classType;

	private string m_className;

	private string m_classDescription;

	public Guid ClassGuid => m_classGuid;

	public TimesheetEnum.LineClassType ClassType => m_classType;

	public string ClassName => m_className;

	public string ClassDescription => m_classDescription;

	protected ReportingPostTimesheetClassChangedEventArgs()
	{
	}

	public ReportingPostTimesheetClassChangedEventArgs(Guid classGuid, TimesheetEnum.LineClassType classType, string className, string classDescription)
	{
		m_classGuid = classGuid;
		m_classType = classType;
		m_className = className;
		m_classDescription = classDescription;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "ClassGuid='{0}'. ClassType='{1}'. ClassName='{2}'. ClassDescription='{3}'.", ClassGuid, ClassType, ClassName, ClassDescription);
	}
}
