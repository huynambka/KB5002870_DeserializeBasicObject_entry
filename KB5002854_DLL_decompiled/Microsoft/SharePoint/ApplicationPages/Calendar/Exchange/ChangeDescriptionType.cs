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

	[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
	[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
	[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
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
