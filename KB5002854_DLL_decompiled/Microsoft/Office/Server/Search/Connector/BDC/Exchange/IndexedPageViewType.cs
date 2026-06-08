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
public class IndexedPageViewType : BasePagingType
{
	private int offsetField;

	private IndexBasePointType basePointField;

	[XmlAttribute]
	public int Offset
	{
		get
		{
			return offsetField;
		}
		set
		{
			offsetField = value;
		}
	}

	[XmlAttribute]
	public IndexBasePointType BasePoint
	{
		get
		{
			return basePointField;
		}
		set
		{
			basePointField = value;
		}
	}
}
