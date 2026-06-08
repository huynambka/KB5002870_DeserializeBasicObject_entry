using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class CalendarPermissionSetType
{
	private CalendarPermissionType[] calendarPermissionsField;

	private string[] unknownEntriesField;

	[XmlArrayItem("CalendarPermission", IsNullable = false)]
	public CalendarPermissionType[] CalendarPermissions
	{
		get
		{
			return calendarPermissionsField;
		}
		set
		{
			calendarPermissionsField = value;
		}
	}

	[XmlArrayItem("UnknownEntry", IsNullable = false)]
	public string[] UnknownEntries
	{
		get
		{
			return unknownEntriesField;
		}
		set
		{
			unknownEntriesField = value;
		}
	}
}
