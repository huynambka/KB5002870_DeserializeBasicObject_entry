using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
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
