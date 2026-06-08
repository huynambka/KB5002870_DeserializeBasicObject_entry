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

	[XmlElement(Order = 1)]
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
