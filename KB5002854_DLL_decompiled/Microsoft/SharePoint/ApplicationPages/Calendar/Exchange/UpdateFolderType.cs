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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class UpdateFolderType : BaseRequestType
{
	private FolderChangeType[] folderChangesField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("FolderChange", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public FolderChangeType[] FolderChanges
	{
		get
		{
			return folderChangesField;
		}
		set
		{
			folderChangesField = value;
		}
	}
}
