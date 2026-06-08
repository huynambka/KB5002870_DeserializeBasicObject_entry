using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.2152")]
[Serializable]
[XmlInclude(typeof(SearchFolderType))]
[XmlInclude(typeof(TasksFolderType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class FolderType : BaseFolderType
{
	private int unreadCountField;

	private bool unreadCountFieldSpecified;

	[XmlElement(Order = 0)]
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
