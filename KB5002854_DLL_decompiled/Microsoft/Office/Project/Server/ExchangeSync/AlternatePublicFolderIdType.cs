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
[XmlInclude(typeof(AlternatePublicFolderItemIdType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class AlternatePublicFolderIdType : AlternateIdBaseType
{
	private string folderIdField;

	[XmlAttribute]
	public string FolderId
	{
		get
		{
			return folderIdField;
		}
		set
		{
			folderIdField = value;
		}
	}
}
