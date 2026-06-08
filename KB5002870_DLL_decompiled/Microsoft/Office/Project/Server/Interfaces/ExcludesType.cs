using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.2152")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ExcludesType : SearchExpressionType
{
	private BasePathToElementType itemField;

	private ExcludesValueType bitmaskField;

	[XmlElement("ExceptionFieldURI", typeof(PathToExceptionFieldType), Order = 0)]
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
