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
public class GroupByType : BaseGroupByType
{
	private BasePathToElementType itemField;

	private AggregateOnType aggregateOnField;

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

	public AggregateOnType AggregateOn
	{
		get
		{
			return aggregateOnField;
		}
		set
		{
			aggregateOnField = value;
		}
	}
}
