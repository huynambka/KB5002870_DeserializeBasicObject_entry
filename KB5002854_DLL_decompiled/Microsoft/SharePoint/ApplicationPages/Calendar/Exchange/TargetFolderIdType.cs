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
public class TargetFolderIdType
{
	private BaseFolderIdType itemField;

	[XmlElement("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Order = 0)]
	[XmlElement("FolderId", typeof(FolderIdType), Order = 0)]
	public BaseFolderIdType Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}
}
