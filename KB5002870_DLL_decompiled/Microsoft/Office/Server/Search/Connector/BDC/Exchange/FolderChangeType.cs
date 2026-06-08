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
public class FolderChangeType
{
	private BaseFolderIdType itemField;

	private FolderChangeDescriptionType[] updatesField;

	[XmlElement("DistinguishedFolderId", typeof(DistinguishedFolderIdType))]
	[XmlElement("FolderId", typeof(FolderIdType))]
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

	[XmlArrayItem("AppendToFolderField", typeof(AppendToFolderFieldType), IsNullable = false)]
	[XmlArrayItem("DeleteFolderField", typeof(DeleteFolderFieldType), IsNullable = false)]
	[XmlArrayItem("SetFolderField", typeof(SetFolderFieldType), IsNullable = false)]
	public FolderChangeDescriptionType[] Updates
	{
		get
		{
			return updatesField;
		}
		set
		{
			updatesField = value;
		}
	}
}
