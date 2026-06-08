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
[XmlInclude(typeof(AppendToFolderFieldType))]
[XmlInclude(typeof(AppendToItemFieldType))]
[XmlInclude(typeof(DeleteFolderFieldType))]
[XmlInclude(typeof(DeleteItemFieldType))]
[XmlInclude(typeof(FolderChangeDescriptionType))]
[XmlInclude(typeof(ItemChangeDescriptionType))]
[XmlInclude(typeof(SetFolderFieldType))]
[XmlInclude(typeof(SetItemFieldType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class ChangeDescriptionType
{
	private BasePathToElementType itemField;

	[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType))]
	[XmlElement("FieldURI", typeof(PathToUnindexedFieldType))]
	[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType))]
	public BasePathToElementType Item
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
