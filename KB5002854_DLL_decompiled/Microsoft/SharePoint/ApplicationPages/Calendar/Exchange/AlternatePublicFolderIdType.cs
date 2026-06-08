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
