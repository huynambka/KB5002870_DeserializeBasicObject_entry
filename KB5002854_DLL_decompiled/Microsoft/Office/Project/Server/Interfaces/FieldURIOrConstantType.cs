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
public class FieldURIOrConstantType
{
	private object itemField;

	[XmlElement("Constant", typeof(ConstantValueType), Order = 0)]
	[XmlElement("ExceptionFieldURI", typeof(PathToExceptionFieldType), Order = 0)]
	[XmlElement("ExtendedFieldURI", typeof(PathToExtendedFieldType), Order = 0)]
	[XmlElement("FieldURI", typeof(PathToUnindexedFieldType), Order = 0)]
	[XmlElement("IndexedFieldURI", typeof(PathToIndexedFieldType), Order = 0)]
	[XmlElement("Path", typeof(BasePathToElementType), Order = 0)]
	public object Item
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
