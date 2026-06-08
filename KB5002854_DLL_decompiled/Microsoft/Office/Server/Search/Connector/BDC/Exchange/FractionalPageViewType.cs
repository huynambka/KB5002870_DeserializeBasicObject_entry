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
public class FractionalPageViewType : BasePagingType
{
	private int numeratorField;

	private int denominatorField;

	[XmlAttribute]
	public int Numerator
	{
		get
		{
			return numeratorField;
		}
		set
		{
			numeratorField = value;
		}
	}

	[XmlAttribute]
	public int Denominator
	{
		get
		{
			return denominatorField;
		}
		set
		{
			denominatorField = value;
		}
	}
}
