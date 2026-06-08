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
[XmlInclude(typeof(IsEqualToType))]
[XmlInclude(typeof(IsGreaterThanOrEqualToType))]
[XmlInclude(typeof(IsGreaterThanType))]
[XmlInclude(typeof(IsLessThanOrEqualToType))]
[XmlInclude(typeof(IsLessThanType))]
[XmlInclude(typeof(IsNotEqualToType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class TwoOperandExpressionType : SearchExpressionType
{
	private BasePathToElementType itemField;

	private FieldURIOrConstantType fieldURIOrConstantField;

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

	public FieldURIOrConstantType FieldURIOrConstant
	{
		get
		{
			return fieldURIOrConstantField;
		}
		set
		{
			fieldURIOrConstantField = value;
		}
	}
}
