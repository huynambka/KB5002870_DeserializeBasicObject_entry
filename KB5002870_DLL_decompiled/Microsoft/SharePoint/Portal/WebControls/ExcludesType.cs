using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ExcludesType : SearchExpressionType
{
	private BasePathToElementType itemField;

	private ExcludesValueType bitmaskField;

	[XmlElement("AttachmentField", typeof(AttachmentFieldType))]
	[XmlElement("ExceptionFieldURI", typeof(PathToExceptionFieldType))]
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

	public ExcludesValueType Bitmask
	{
		get
		{
			return bitmaskField;
		}
		set
		{
			bitmaskField = value;
		}
	}
}
