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
public class FolderResponseShapeType
{
	private DefaultShapeNamesType baseShapeField;

	private BasePathToElementType[] additionalPropertiesField;

	public DefaultShapeNamesType BaseShape
	{
		get
		{
			return baseShapeField;
		}
		set
		{
			baseShapeField = value;
		}
	}

	[XmlArrayItem("ExtendedFieldURI", typeof(PathToExtendedFieldType), IsNullable = false)]
	[XmlArrayItem("FieldURI", typeof(PathToUnindexedFieldType), IsNullable = false)]
	[XmlArrayItem("IndexedFieldURI", typeof(PathToIndexedFieldType), IsNullable = false)]
	[XmlArrayItem("Path", IsNullable = false)]
	public BasePathToElementType[] AdditionalProperties
	{
		get
		{
			return additionalPropertiesField;
		}
		set
		{
			additionalPropertiesField = value;
		}
	}
}
