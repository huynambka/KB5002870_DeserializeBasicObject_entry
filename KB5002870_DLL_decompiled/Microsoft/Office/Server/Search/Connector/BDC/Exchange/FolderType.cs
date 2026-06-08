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
[XmlInclude(typeof(SearchFolderType))]
[XmlInclude(typeof(TasksFolderType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class FolderType : BaseFolderType
{
	private PermissionSetType permissionSetField;

	private int unreadCountField;

	private bool unreadCountFieldSpecified;

	public PermissionSetType PermissionSet
	{
		get
		{
			return permissionSetField;
		}
		set
		{
			permissionSetField = value;
		}
	}

	public int UnreadCount
	{
		get
		{
			return unreadCountField;
		}
		set
		{
			unreadCountField = value;
		}
	}

	[XmlIgnore]
	public bool UnreadCountSpecified
	{
		get
		{
			return unreadCountFieldSpecified;
		}
		set
		{
			unreadCountFieldSpecified = value;
		}
	}
}
