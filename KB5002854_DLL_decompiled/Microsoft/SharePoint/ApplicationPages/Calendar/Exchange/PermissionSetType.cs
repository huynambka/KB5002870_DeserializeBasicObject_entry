using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class PermissionSetType
{
	private PermissionType[] permissionsField;

	private string[] unknownEntriesField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("Permission", IsNullable = false)]
	public PermissionType[] Permissions
	{
		get
		{
			return permissionsField;
		}
		set
		{
			permissionsField = value;
		}
	}

	[XmlArray(Order = 1)]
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
