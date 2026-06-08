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
public class PermissionSetType
{
	private PermissionType[] permissionsField;

	private string[] unknownEntriesField;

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
